using System.Diagnostics;
using AIEW.BuildingBlocks.Telemetry;

namespace AIEW.BuildingBlocks.Tests.Telemetry;

public class AiewActivitySourceTests
{
    [Fact]
    public void Name_ShouldReturnExpectedSourceName()
    {
        Assert.Equal(
            "AIEW.BuildingBlocks",
            AiewActivitySource.Name);
    }

    [Fact]
    public void Instance_ShouldCreateActivityWhenListenerIsRegistered()
    {
        // Arrange
        using var listener = new ActivityListener
        {
            ShouldListenTo = source =>
                source.Name == AiewActivitySource.Name,

            Sample = (
                ref ActivityCreationOptions<ActivityContext> options) =>
                    ActivitySamplingResult.AllData
        };

        ActivitySource.AddActivityListener(listener);

        // Act
        using var activity =
            AiewActivitySource.Instance.StartActivity("TestOperation");

        // Assert
        Assert.NotNull(activity);
        Assert.Equal("TestOperation", activity.OperationName);
        Assert.NotEqual(default, activity.TraceId);
    }
}
