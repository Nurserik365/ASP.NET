using Microsoft.AspNetCore.Mvc;
using TaskTrackerApi.Models;
using TaskTrackerApi.Repositories;
using TaskTrackerApi.Services;

namespace TaskTrackerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FilterController : ControllerBase
{
    private readonly ITaskRepository _repository;

    public FilterController(ITaskRepository repository)
    {
        _repository = repository;
    }

    [HttpGet("high-severity-bugs")]
    public ActionResult GetFilteredTasks()
    {
        var tasks = _repository.GetAll();
        var (highSeverityBugs, totalEstimatedHours) = TaskFilterService.FilterTasks(tasks);

        return Ok(new
        {
            HighSeverityBugs = highSeverityBugs,
            TotalEstimatedHours = totalEstimatedHours
        });
    }
}
