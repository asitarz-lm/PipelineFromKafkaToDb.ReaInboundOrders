using Avro.Specific;
using Confluent.SchemaRegistry;
using Confluent.SchemaRegistry.Serdes;
using Schema = Avro.Schema;

namespace MultipleTypesSerdes;

public abstract class TypeAvroPair
{        
    public TypeAvroPair(Type messageType, Schema readerSchema)
    {
        MessageType = messageType ?? throw new ArgumentNullException(nameof(messageType));
        ReaderSchema = readerSchema ?? throw new ArgumentNullException(nameof(readerSchema));
    }

    public Type MessageType { get; }

    public Schema ReaderSchema { get; }

    public abstract ITypeDeserializerWrapper CreateDeserializerWrapper(Schema writerSchema);

    public abstract ITypeSerializerWrapper CreateSerializerWrapper(ISchemaRegistryClient schemaRegistryClient, AvroSerializerConfig serializerConfig);
}

public class TypeAvroPair<T> : TypeAvroPair
    where T : ISpecificRecord
{
    public TypeAvroPair(Type messageType, Schema readerSchema) : base(messageType, readerSchema) { }

    public override ITypeDeserializerWrapper CreateDeserializerWrapper(Schema writerSchema)
    {
        return new TypeDeserializerWrapper<T>(writerSchema, ReaderSchema);
    }

    public override ITypeSerializerWrapper CreateSerializerWrapper(ISchemaRegistryClient schemaRegistryClient, AvroSerializerConfig serializerConfig)
    {
        var serializer = new AvroSerializer<T>(schemaRegistryClient, serializerConfig);
        return new TypeSerializerWrapper<T>(serializer);
    }
}