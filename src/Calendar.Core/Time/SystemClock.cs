namespace Calendar.Core.Time;

/// <summary>Real clock that reads the system time.</summary>
public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
