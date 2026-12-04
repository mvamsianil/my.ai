using System.Diagnostics;

namespace AIEW.BuildingBlocks.Telemetry;

public static class AiewActivitySource
{
    public const string Name = "AIEW.BuildingBlocks";

    public static readonly ActivitySource Instance = new(Name);
}
