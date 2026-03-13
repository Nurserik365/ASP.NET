using TaskTrackerApi.Models;

namespace TaskTrackerApi.Services;

public static class TaskFilterService
{
    public static (List<BugReportTask> highSeverityBugs, int totalEstimatedHours) FilterTasks(IEnumerable<BaseTask> tasks)
    {
        var highSeverityBugs = tasks
            .OfType<BugReportTask>()
            .Where(t => !t.IsCompleted && t.SeverityLevel == SeverityLevel.High)
            .OrderByDescending(t => t.CreatedAt)
            .ToList();

        var totalEstimatedHours = tasks
            .OfType<FeatureRequestTask>()
            .Where(t => !t.IsCompleted)
            .Sum(t => t.EstimatedHours);

        return (highSeverityBugs, totalEstimatedHours);
    }
}
