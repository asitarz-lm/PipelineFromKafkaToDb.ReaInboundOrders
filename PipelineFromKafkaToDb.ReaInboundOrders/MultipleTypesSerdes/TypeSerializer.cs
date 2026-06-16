using Avro.Specific;
using Confluent.Kafka;
using Confluent.SchemaRegistry;
using Confluent.SchemaRegistry.Serdes;

namespace MultipleTypesSerdes;

/// <summary>
///     (async) Avro serializer. Use this serializer with GenericRecord,
///     types generated using the avrogen.exe tool.
/// </summary>
public class TypeSerializer : IAsyncSerializer<object>
{
    private readonly TypeAvroPairsWrapper _typeAvroPairsWrapper;
    private readonly ISchemaRegistryClient _schemaRegistryClient;
    private readonly AvroSerializerConfig _serializerConfig;
    private readonly Dictionary<string, ITypeSerializerWrapper> _serializerWrappers = new Dictionary<string, ITypeSerializerWrapper>();

    public TypeSerializer(TypeAvroPairsWrapper typeAvroPairsWrapper, ISchemaRegistryClient schemaRegistryClient, AvroSerializerConfig serializerConfig)
    {
        _typeAvroPairsWrapper = typeAvroPairsWrapper;
        _schemaRegistryClient = schemaRegistryClient;
        _serializerConfig = serializerConfig;
        InitialiseSerializers();
    }

    private void InitialiseSerializers()
    {
        foreach (var typeAvroPair in _typeAvroPairsWrapper.TypeAvroPairs)
        {
            var serializerWrapper = typeAvroPair.CreateSerializerWrapper(_schemaRegistryClient, _serializerConfig);
            _serializerWrappers[typeAvroPair.ReaderSchema.Fullname] = serializerWrapper;
        }
    }
    
    public async Task<byte[]> SerializeAsync(object data, SerializationContext context)
    {
        var record = data as ISpecificRecord;
        if (record is null)
        {
            throw new ArgumentException($"Object being serialized is not an instance of {nameof(ISpecificRecord)}. This serializer only serializes types generated using the avrogen.exe tool.", nameof(data));
        }
        string fullName = record.Schema.Fullname;
        if (!_serializerWrappers.TryGetValue(fullName, out var serializer))
        {
            throw new ArgumentException($"Unexpected type {fullName}. All types to be serialized should be registered in the {nameof(TypeAvroPairsWrapper)} that is supplied to {nameof(TypeSerializer)}", nameof(data));
        }
        return await serializer.SerializeAsync(data, context);
    }
}