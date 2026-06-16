using Avro.IO;

namespace MultipleTypesSerdes;

/// <summary>
/// Wraps generic Avro SpecificReader
/// </summary>
public interface ITypeDeserializerWrapper
{
    object Deserialize(BinaryDecoder decoder);
}