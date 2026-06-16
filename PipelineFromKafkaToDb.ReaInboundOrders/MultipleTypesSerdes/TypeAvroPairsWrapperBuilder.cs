using Avro;
using Avro.Specific;

namespace MultipleTypesSerdes;

/// <summary>
/// Creates MultipleTypes configuration object used by MultipleTypeDeserializer, which specifies
/// supported message value types
/// </summary>
public class TypeAvroPairsWrapperBuilder
{
    private readonly List<TypeAvroPair> _typeAvroPairs = new List<TypeAvroPair>();

    /// <summary>
    /// Adds details about a type of message that can be deserialized by MultipleTypeDeserializer.
    /// This must be a type generated using the avrogen.exe tool.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="readerSchema">The Avro schema used to read the object (available via the generated _SCHEMA field</param>
    /// <returns></returns>
    public TypeAvroPairsWrapperBuilder AddType<T>(Schema readerSchema)
        where T : ISpecificRecord
    {
        if (readerSchema is null)
        {
            throw new ArgumentNullException(nameof(readerSchema));
        }

        if (_typeAvroPairs.Any(x => x.ReaderSchema.Fullname == readerSchema.Fullname))
        {
            throw new ArgumentException($"A type based on schema '{readerSchema.Fullname}' has already been added");
        }
        var messageType = typeof(T);
        var typeAvroPair = new TypeAvroPair<T>(messageType, readerSchema);
        _typeAvroPairs.Add(typeAvroPair);
        return this;
    }

    public TypeAvroPairsWrapper Build()
    {
        return new TypeAvroPairsWrapper(_typeAvroPairs.ToArray());
    }
}