using Avro;

namespace MultipleTypesSerdes;

/// <summary>
/// Configuration used by MultipleTypeDeserializer to specify supported message value types
/// </summary>
public class TypeAvroPairsWrapper
{
    private readonly TypeAvroPair[] _typeAvroPairs;
    public IEnumerable<TypeAvroPair> TypeAvroPairs => _typeAvroPairs.AsEnumerable();

    internal TypeAvroPairsWrapper(TypeAvroPair[] typeAvroPairs)
    {
        _typeAvroPairs = typeAvroPairs;
    }
    
    public ITypeDeserializerWrapper CreateDeserializerWrapper(Schema writerSchema)
    {
        var typeAvroPair = _typeAvroPairs.SingleOrDefault(x => x.ReaderSchema.Fullname == writerSchema.Fullname);

        if (typeAvroPair == null)
            throw new KeyNotFoundException($"Kafka message type not found for AVRO schema '{writerSchema.Fullname}'");

        return typeAvroPair.CreateDeserializerWrapper(writerSchema);
    }
}