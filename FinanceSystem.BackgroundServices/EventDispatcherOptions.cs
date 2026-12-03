namespace FinanceSystem.BackgroundServices;

public class EventDispatcherOptions
{
    public const string SectionName = "EventDispatcherOptions";

    public int BatchSize { get; set; }
    public int LockDurationInMinutes { get; set; }
    public int PeriodicTimerInSeconds { get; set; }
}
