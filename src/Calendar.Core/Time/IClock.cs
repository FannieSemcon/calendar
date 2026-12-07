namespace Calendar.Core.Time;

/// <summary>
/// Abstraction of "now" so that logic can be tested with fixed points in time.
/// </summary>
public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
