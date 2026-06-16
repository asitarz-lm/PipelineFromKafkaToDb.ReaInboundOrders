using Confluent.Kafka;

namespace MultipleTypesSerdes;

/// <summary>
/// Wraps generic AvroSerializer
/// </summary>
public interface ITypeSerializerWrapper
{
    Task<byte[]> SerializeAsync(object data, SerializationContext context);
}