namespace PipelineFromKafkaToDb.ReaInboundOrders;

public static class Extensions
{
    public static DateTime FromEpochToDatetime(this long epoch) =>
        DateTimeOffset.FromUnixTimeSeconds(epoch).DateTime;
}
