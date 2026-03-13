namespace TaskTrackerApi.Models;

public enum SeverityLevel
{
    Low,
    Medium,
    High,
    Critical
}

public class BugReportTask : BaseTask
{
    public SeverityLevel SeverityLevel { get; set; }
}
