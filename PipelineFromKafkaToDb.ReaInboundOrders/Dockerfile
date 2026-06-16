#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["PipelineFromKafkaToDb.ReaInboundOrders/PipelineFromKafkaToDb.ReaInboundOrders.csproj", "PipelineFromKafkaToDb.ReaInboundOrders/"]
RUN dotnet restore "PipelineFromKafkaToDb.ReaInboundOrders/PipelineFromKafkaToDb.ReaInboundOrders.csproj"
COPY . .
WORKDIR "/src/PipelineFromKafkaToDb.ReaInboundOrders"
RUN dotnet build "PipelineFromKafkaToDb.ReaInboundOrders.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PipelineFromKafkaToDb.ReaInboundOrders.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PipelineFromKafkaToDb.ReaInboundOrders.dll"]