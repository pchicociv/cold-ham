namespace ColdHam.Core;

public sealed class BeepCountdown(TimeProvider clock)
{
    private long _start;
    private TimeSpan _interval;

    public void Start(int minutes)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minutes);
        _interval = TimeSpan.FromMinutes(minutes);
        _start = clock.GetTimestamp();
    }

    public void Stop() => _interval = TimeSpan.Zero;

    public (TimeSpan Remaining, bool SoundDue) Tick()
    {
        if (_interval == TimeSpan.Zero) return (TimeSpan.Zero, false);
        var now = clock.GetTimestamp();
        var remaining = _interval - clock.GetElapsedTime(_start, now);
        if (remaining > TimeSpan.Zero) return (remaining, false);

        // After a late tick (including sleep), play once and start a full interval.
        _start = now;
        return (_interval, true);
    }
}
