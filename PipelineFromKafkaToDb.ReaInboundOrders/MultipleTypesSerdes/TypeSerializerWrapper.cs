using Confluent.Kafka;
using Confluent.SchemaRegistry.Serdes;

namespace MultipleTypesSerdes;

internal class TypeSerializerWrapper<T> : ITypeSerializerWrapper
{
    private AvroSerializer<T> _serializer;

    public TypeSerializerWrapper(AvroSerializer<T> serializer)
    {
        _serializer = serializer;
    }

    public async Task<byte[]> SerializeAsync(object data, SerializationContext context)
    {
        return await _serializer.SerializeAsync((T)data, context).ConfigureAwait(false);
    }
}