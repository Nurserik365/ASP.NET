using Microsoft.AspNetCore.Mvc;
using TaskTrackerApi.Models;
using TaskTrackerApi.Repositories;

namespace TaskTrackerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _repository;

    public TasksController(ITaskRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public ActionResult<IEnumerable<BaseTask>> GetAll()
    {
        return Ok(_repository.GetAll());
    }

    [HttpPost("bug")]
    public ActionResult<BugReportTask> CreateBug([FromBody] CreateBugRequest request)
    {
        var bug = new BugReportTask
        {
            Title = request.Title,
            SeverityLevel = request.SeverityLevel
        };

        _repository.Add(bug);
        return CreatedAtAction(nameof(GetAll), new { id = bug.Id }, bug);
    }

    [HttpPost("feature")]
    public ActionResult<FeatureRequestTask> CreateFeature([FromBody] CreateFeatureRequest request)
    {
        var feature = new FeatureRequestTask
        {
            Title = request.Title,
            EstimatedHours = request.EstimatedHours
        };

        _repository.Add(feature);
        return CreatedAtAction(nameof(GetAll), new { id = feature.Id }, feature);
    }

    [HttpPut("{id}/complete")]
    public ActionResult CompleteTask(Guid id)
    {
        var task = _repository.GetById(id);
        if (task == null)
            return NotFound();

        task.CompleteTask();
        return NoContent();
    }
}

public record CreateBugRequest(string Title, SeverityLevel SeverityLevel);
public record CreateFeatureRequest(string Title, int EstimatedHours);
