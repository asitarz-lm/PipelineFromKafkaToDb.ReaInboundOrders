using Avro.IO;
using Avro.Specific;

namespace MultipleTypesSerdes;

internal class TypeDeserializerWrapper<T> : ITypeDeserializerWrapper
{
    private readonly SpecificReader<T> _reader;

    public TypeDeserializerWrapper(Avro.Schema writerSchema, Avro.Schema readerSchema)
    {
        _reader = new SpecificReader<T>(writerSchema, readerSchema);
    }

    public object Deserialize(BinaryDecoder decoder) => _reader.Read(default, decoder);
}