using Serilog.Configuration;

namespace Serilog.Enrichers;

public static class TypeTagLoggerConfigurationExtensions
{
    public static LoggerConfiguration RemoveTypeTag(this LoggerEnrichmentConfiguration enrichmentConfiguration)
    {
        if (enrichmentConfiguration == null)
            throw new ArgumentNullException(nameof(enrichmentConfiguration));
        return enrichmentConfiguration.With(new RemoveTypeTagEnricher());
    }
}
