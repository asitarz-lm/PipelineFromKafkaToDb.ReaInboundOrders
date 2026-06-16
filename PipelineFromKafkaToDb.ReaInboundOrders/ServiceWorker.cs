using AutoMapper;
using com.adeo.supply.inboundOrder.inboundOrderHasBeenApproved.V2;
using com.adeo.supply.inboundOrder.inboundOrderHasBeenCancelled.V2;
using com.adeo.supply.inboundOrder.inboundOrderHasBeenClosed.V2;
using com.adeo.supply.inboundOrder.inboundOrderHasBeenReceived.V2;
using com.adeo.supply.inboundOrder.inboundOrderHasBeenUpdatedWithAmendedPurchaseOrder.V2;
using com.adeo.supply.inboundOrder.inboundOrderHasBeenUpdatedWithGoodsReceiving.V2;
using com.adeo.supply.inboundOrder.inboundOrderHasBeenUpdatedWithShipmentLoading.V2;
using com.adeo.supply.inboundOrder.inboundOrderHasBeenUpdatedWithStockReservation.V2;
using Confluent.Kafka;
using Confluent.Kafka.SyncOverAsync;
using Confluent.SchemaRegistry;
using Microsoft.EntityFrameworkCore;
using MultipleTypesSerdes;
using PipelineFromKafkaToDb.ReaInboundOrders.AutoMapping;
using PipelineFromKafkaToDb.ReaInboundOrders.Config;
using PipelineFromKafkaToDb.ReaInboundOrders.DbContexts;
using PipelineFromKafkaToDb.ReaInboundOrders.Models;
using Serilog;
using Serilog.Context;
using System.Diagnostics;

namespace PipelineFromKafkaToDb.ReaInboundOrders;

public class ServiceWorker : BackgroundService //, IHostLifecycleService // in .NET 8 provides hooks for Starting, Started, Stopping, Stopped (best for complex lifecycle handling (e.g., dependency checks))
{
    #region Fields

        private readonly IHostApplicationLifetime _hostApplicationLifetime;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly IDbContextFactory<StreamsDbContext> _sinkDbContextFactory;
        //private readonly IDbContextFactory<RepoDbContext> _repoDbContextFactory;
        private readonly ServiceConfiguration? _serviceConfiguration;
        private readonly ILogger<ServiceWorker> _logger;

        private Task? _pipelineTask;
        private System.Timers.Timer _timerRestoringMaxNumberOfPipelineRestarts = new System.Timers.Timer();
        private int _pipelineStatusCheckMs;
        private int _allowedNumberOfRestarts;

        private object _syncLocker = new object();
    
        //private static Mapper _mapper = new Mapper(
        //    new MapperConfiguration(cfg => cfg.AddProfile<AvroToDorDistributionOrderMappingProfile>()));
        private readonly IMapper _mapper;

        private static TypeAvroPairsWrapper _typeAvroPairsWrapper = new TypeAvroPairsWrapperBuilder()
            .AddType<InboundOrderApproved>(InboundOrderApproved._SCHEMA)
            .AddType<InboundOrderCancelled>(InboundOrderCancelled._SCHEMA)
            .AddType<InboundOrderClosed>(InboundOrderClosed._SCHEMA)
            .AddType<InboundOrderReceived>(InboundOrderReceived._SCHEMA)
            .AddType<InboundOrderUpdatedWithAmendedPurchaseOrder>(InboundOrderUpdatedWithAmendedPurchaseOrder._SCHEMA)
            .AddType<InboundOrderUpdatedWithGoodsReceiving>(InboundOrderUpdatedWithGoodsReceiving._SCHEMA)
            .AddType<InboundOrderUpdatedWithShipmentLoading>(InboundOrderUpdatedWithShipmentLoading._SCHEMA)
            .AddType<InboundOrderUpdatedWithStockReservation>(InboundOrderUpdatedWithStockReservation._SCHEMA)
            .Build();

    #endregion

    #region Constructors

        public ServiceWorker(IHostApplicationLifetime hostApplicationLifetime,
                             IServiceScopeFactory serviceScopeFactory,
                             IDbContextFactory<StreamsDbContext> sinkDbContextFactory,
                             //IDbContextFactory<RepoDbContext> repoDbContextFactory,
                             ILogger<ServiceWorker> logger,
                             IMapper mapper)
        {
            _hostApplicationLifetime = hostApplicationLifetime;
            _serviceScopeFactory = serviceScopeFactory;
            using IServiceScope scope = _serviceScopeFactory.CreateScope();
            _serviceConfiguration = scope.ServiceProvider.GetRequiredService<ServiceConfiguration>();
            _sinkDbContextFactory = sinkDbContextFactory;
            //_repoDbContextFactory = repoDbContextFactory;
            _logger = logger;
            _mapper = mapper;
            _hostApplicationLifetime.ApplicationStopping.Register(() =>
            {
                using (LogContext.PushProperty("Method", nameof(ServiceWorker)))
                    _logger.LogWarning("Starting graceful termination of the application");
            });
            _hostApplicationLifetime.ApplicationStopped.Register(() =>
            {
                using (LogContext.PushProperty("Method", nameof(ServiceWorker)))
                    _logger.LogWarning("The application is terminated");
            });
            _allowedNumberOfRestarts = _serviceConfiguration?.KafkaConsumerConfiguration?.MaxNumberOfRestartsOnFailure ?? 0;
            _pipelineStatusCheckMs = _serviceConfiguration?.KafkaConsumerConfiguration?.PipelineStatusCheckMs ?? 0;
            _timerRestoringMaxNumberOfPipelineRestarts.Interval = _serviceConfiguration?.KafkaConsumerConfiguration?.SecondsToRestoreNumberOfRestarts * 1000 ?? 0;
            _timerRestoringMaxNumberOfPipelineRestarts.AutoReset = false;
            _timerRestoringMaxNumberOfPipelineRestarts.Enabled = false;
            _timerRestoringMaxNumberOfPipelineRestarts.Elapsed += (s, e) =>
            {
                string logText = "";
                lock (_syncLocker)
                {
                    _allowedNumberOfRestarts = _serviceConfiguration!.KafkaConsumerConfiguration!.MaxNumberOfRestartsOnFailure;
                    logText = $"Allowed number of restarts has been restored to {_allowedNumberOfRestarts}";
                }
                _logger.LogWarning(logText);
            };
        }

    #endregion

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using (LogContext.PushProperty("Method", nameof(ExecuteAsync)))
        {
            _logger.LogInformation("Starting");

            try
            {
                if (_serviceConfiguration?.KafkaConsumerConfiguration?.CommitOffset ?? false)
                    CheckDbConnection();

                //while (!stoppingToken.IsCancellationRequested && _allowedNumberOfRestarts > 0)
                //    await RunPipelineAsync(stoppingToken);

                while (!stoppingToken.IsCancellationRequested)
                {
                    _logger.LogDebug("Checking whether the pipeline is running");

                    if (_pipelineTask == null || _pipelineTask.IsCompleted)
                    {
                        if (_pipelineTask != null)
                        {
                            string logText = "";
                            lock (_syncLocker)
                            {
                                if (_allowedNumberOfRestarts == 0)
                                    break;
                                _allowedNumberOfRestarts--;
                                logText = $"Allowed number of restarts has been reduced to {_allowedNumberOfRestarts}";
                            }
                            _logger.LogWarning(logText);
                            _timerRestoringMaxNumberOfPipelineRestarts.Enabled = false;
                            _timerRestoringMaxNumberOfPipelineRestarts.Enabled = true;
                        }

                        _pipelineTask = Task.Run(async () => await RunPipelineAsync(stoppingToken), stoppingToken);
                    }

                    await Task.Delay(_pipelineStatusCheckMs, stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Canceling further execution");
                _logger.LogWarning("Terminating the application");
                _hostApplicationLifetime.StopApplication();
            }
            catch (Exception ex)
            {
                _logger.LogError("{Error}: {ErrorMessage}", ex.GetType(), ex.Message);
                _logger.LogError("Terminating the process with exit code 1");
                Environment.Exit(1);
            }
            finally
            {
                _timerRestoringMaxNumberOfPipelineRestarts.Enabled = false;
            }
        }
    }

    protected async Task RunPipelineAsync(CancellationToken stoppingToken)
    {
        using (LogContext.PushProperty("Method", nameof(RunPipelineAsync)))
        {
            _logger.LogInformation("Starting with the process ID {ProcessId}", Process.GetCurrentProcess().Id);

            #region Configuring the consumer

                var consumerConfiguration = _serviceConfiguration?.KafkaConsumerConfiguration!;

                var clientConfiguration = consumerConfiguration!.ClientConfiguration;

                var clientConfig = new ClientConfig
                {
                    BootstrapServers = clientConfiguration!.BootstrapServers!.Trim(),
                    SecurityProtocol = clientConfiguration!.SecurityProtocol,
                    SaslMechanism = clientConfiguration!.SaslMechanism,
                    SaslUsername = clientConfiguration!.SaslUsername!.Trim(),
                    SaslPassword = clientConfiguration!.SaslPassword!.Trim()
                };

                var schemaRegistryConfiguration = consumerConfiguration!.SchemaRegistryConfiguration;

                var consumerConfig = new ConsumerConfig(clientConfig)
                {
                    AutoOffsetReset = AutoOffsetReset.Earliest,
                    EnableAutoCommit = false,
                    GroupId = consumerConfiguration!.GroupId
                };

                var topicName = consumerConfiguration!.TopicName?.Trim() ?? string.Empty;
                var commitOffset = consumerConfiguration!.CommitOffset ?? false;
                var maxNumberOfRestartsOnFailure = consumerConfiguration!.MaxNumberOfRestartsOnFailure;

                var schemaRegistryConfig = new SchemaRegistryConfig
                {
                    Url = schemaRegistryConfiguration!.Url?.Trim(),
                    BasicAuthCredentialsSource = schemaRegistryConfiguration!.BasicAuthCredentialsSource,
                    BasicAuthUserInfo = schemaRegistryConfiguration!.Username?.Trim() + ":" + schemaRegistryConfiguration!.Password?.Trim(),
                    RequestTimeoutMs = schemaRegistryConfiguration!.RequestTimeoutMs
                };

                var databaseConfiguration = _serviceConfiguration?.DatabaseConfiguration;

            #endregion

            #region Building the consumer

                using var schemaRegistry = new CachedSchemaRegistryClient(schemaRegistryConfig);
                using var consumer = new ConsumerBuilder<string, object>(consumerConfig)
                    //.SetKeyDeserializer(new AvroDeserializer<string>(schemaRegistry).AsSyncOverAsync())
                    .SetKeyDeserializer(Deserializers.Utf8)
                    .SetValueDeserializer(new TypeDeserializer(_typeAvroPairsWrapper, schemaRegistry).AsSyncOverAsync())
                    .SetLogHandler((_, msg) => _logger.LogWarning("Name:{KafkaWarningName} | Level:{KafkaWarningLevel} | Message:{KafkaWarningMessage} | Facility:{KafkaWarningFacility}", msg.Name, msg.Level, msg.Message, msg.Facility))
                    .SetErrorHandler((_, err) =>
                    {
                        _logger.LogError("{Error}: {ErrorMessage}", err.GetType(), $"IsFatal={err.IsFatal}; {err.Reason}");
                        //stoppingToken.ThrowIfCancellationRequested(); THIS IS NOT BEING CATCHED BY THE CALLER !!!
                    })
                    .SetPartitionsAssignedHandler((_, partitions) => _logger.LogInformation("Assigned partitions: [{Partitions}]", string.Join(", ", partitions)))
                    .Build();

            #endregion

            consumer.Subscribe(topicName);

            try
            {
                // Run until the terminal receives Ctrl+C. 
                while (true)
                {
                    var consumeResult = consumer.Consume(stoppingToken);
                    InboundOrder? order = null;

                    switch (consumeResult.Message.Value)
                    {
                        case InboundOrderApproved orderApproved:
                            order = _mapper.Map<InboundOrder>(orderApproved);
                            break;
                        case InboundOrderCancelled orderCancelled:
                            order = _mapper.Map<InboundOrder>(orderCancelled);
                            break;
                        case InboundOrderClosed orderClosed:
                            order = _mapper.Map<InboundOrder>(orderClosed);
                            break;
                        case InboundOrderReceived orderReceived:
                            order = _mapper.Map<InboundOrder>(orderReceived);
                            break;
                        case InboundOrderUpdatedWithAmendedPurchaseOrder orderUpdatedWithAmendedPurchaseOrder:
                            order = _mapper.Map<InboundOrder>(orderUpdatedWithAmendedPurchaseOrder);
                            break;
                        case InboundOrderUpdatedWithGoodsReceiving orderUpdatedWithGoodsReceiving:
                            order = _mapper.Map<InboundOrder>(orderUpdatedWithGoodsReceiving);
                            break;
                        case InboundOrderUpdatedWithShipmentLoading orderUpdatedWithShipmentLoading:
                            order = _mapper.Map<InboundOrder>(orderUpdatedWithShipmentLoading);
                            break;
                        case InboundOrderUpdatedWithStockReservation orderUpdatedWithStockReservation:
                            order = _mapper.Map<InboundOrder>(orderUpdatedWithStockReservation);
                            break;
                        default:
                            Log.Error("Unknown event type regarding inbound order in Kafka message value");
                            break;
                    }

                    if (order != null)
                    {
                        order.KM_Key       = consumeResult.Message.Key;
                        order.KM_Partition = consumeResult.Partition;
                        order.KM_Offset    = consumeResult.Offset;
                        order.KM_Timestamp = consumeResult.Message.Timestamp.UtcDateTime;
                        Log.ForContext("KafkaMessage", order, destructureObjects: true)
                            .Information("Consumed Kafka message:\n{@KafkaMessage}", order);
                        Console.WriteLine();
                        Console.WriteLine();

                        using (var dbContext = _sinkDbContextFactory.CreateDbContext())
                        using (var transaction = dbContext.Database.BeginTransaction())
                        {
                            try
                            {
                                dbContext.InboundOrders.Add(order);
                                await dbContext.SaveChangesAsync();
                                transaction.Commit();
                                Log.Information("Kafka message inserted into database with id {id}", order.id);
                            }
                            catch (Exception)
                            {
                                transaction.Rollback();
                                Console.WriteLine("Insertion rollbacked because of error.");
                                throw;
                            }
                            finally
                            {
                                dbContext.Entry(order).State = EntityState.Detached;

                                if (consumerConfiguration!.CommitOffset == true)
                                    consumer.Commit(consumeResult);
                            }
                        }
                    }

                    if (consumerConfiguration!.DiagnosticSleepMsAfterConsumedMessage > 0)
                        await Task.Delay(consumerConfiguration!.DiagnosticSleepMsAfterConsumedMessage);
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Canceling further execution");
                throw;
            }
            catch (Exception ex)
            {
                //string? affectedKafkaMessage = null;
                //if (consumeResult != null)
                //{
                //    var cr = consumeResult;
                //    var m = consumeResult.Message;
                //    try
                //    {
                //        affectedKafkaMessage = $" | The affected Kafka message comes from partition {cr.Partition} at offset {cr.Offset} and timestamp: {m.Timestamp.UtcDateTime:yyyy-MM-dd HH:mm:ss} ({m.Timestamp.Type}), is identified by key {m.Key} and has value: {JsonSerializer.Serialize(m.Value)}";
                //    }
                //    catch (Exception) { }
                //}
                //_logger.LogError("{Error}: {ErrorMessage}", ex.GetType(), ex.Message + affectedKafkaMessage);
                _logger.LogError("{Error}: {ErrorMessage}", ex.GetType(), ex.Message);
                throw;
            }
            finally
            {
                _logger.LogInformation($"Closing the Kafka consumer");
                _allowedNumberOfRestarts = _allowedNumberOfRestarts - 1;
                consumer.Close();
            }
        }
    }

    protected void CheckDbConnection()
    {
        using (LogContext.PushProperty("Method", nameof(CheckDbConnection)))
        {
            using IServiceScope scope = _serviceScopeFactory.CreateScope();
            try
            {
                var dbService = scope.ServiceProvider.GetRequiredService<StreamsDbContext>();
                if (!dbService.Database.CanConnect())
                    throw new ApplicationException("Unable to connect to the database");
            }
            catch (Exception ex)
            {
                _logger.LogError("{Error}: {ErrorMessage}. Hint: Validate parameters in the connection string: {ConnectionString}",
                    ex.GetType(), ex.Message, _serviceConfiguration!.DatabaseConfiguration!.StreamsConnectionString);
                throw;
            }
        }
    }
}