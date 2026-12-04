using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AIEW.BuildingBlocks.Logging;

public static class LoggingExtensions
{
    public static ILoggingBuilder AddAiewLogging(
        this ILoggingBuilder logging)
    {
        logging.ClearProviders();

        logging.AddConsole();

        return logging;
    }
}
