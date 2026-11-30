using System.Text.Json.Serialization;

namespace ColdHam.Core;

public sealed class BlockConfiguration
{
    public const int CurrentVersion = 4;

    public int Version { get; set; } = CurrentVersion;

    public string Language { get; set; } = "es";

    public int BeepIntervalMinutes { get; set; } = 1;

    public BeepSound BeepSound { get; set; } = BeepSound.DigitalWatch;

    public int BeepVolumePercent { get; set; } = 100;

    public List<string> Websites { get; set; } = [];

    public List<string> AllowedWebsites { get; set; } = [];

    public WebsiteBlockingMode WebsiteMode { get; set; }

    public List<string> Applications { get; set; } = [];

    public WeeklySchedule Schedule { get; set; } = new();

    /// <summary>The current manual session. Null means manual blocking is off.</summary>
    public ManualSession? ManualSession { get; set; }

    // Kept only to read version 1 settings. The store clears it before its next save.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ManualBlockEnabled { get; set; }
}

public enum BeepSound
{
    DigitalWatch = 0,
    SoftTone = 1,
    Bell = 2,
    RisingNotes = 3,
    Windows = 4
}

public enum WebsiteBlockingMode
{
    BlockListedSites,
    AllowListedSites
}

public sealed class ManualSession
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public DateTimeOffset StartedAtUtc { get; set; }

    /// <summary>Null represents an explicit unlimited manual session.</summary>
    public DateTimeOffset? EndsAtUtc { get; set; }
}

public sealed class WeeklySchedule
{
    public bool Enabled { get; set; }

    public List<DayOfWeek> Days { get; set; } =
    [
        DayOfWeek.Monday,
        DayOfWeek.Tuesday,
        DayOfWeek.Wednesday,
        DayOfWeek.Thursday,
        DayOfWeek.Friday
    ];

    public TimeOnly Start { get; set; } = new(9, 0);

    public TimeOnly End { get; set; } = new(17, 0);
}
