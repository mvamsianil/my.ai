namespace AIEW.BuildingBlocks.Abstractions;

public interface IApplicationException
{
    string ErrorCode { get; }

    int StatusCode { get; }
}
