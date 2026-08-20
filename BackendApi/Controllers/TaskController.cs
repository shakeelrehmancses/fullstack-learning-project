using Microsoft.AspNetCore.Mvc;
using BackendApi.Models;

namespace BackendApi.Controllers;

[ApiController]
[Route("api/[controller]")] // This makes the URL start with /api/tasks
public class TasksController : ControllerBase
{
    // We use a static list for now to keep things simple (no database yet)
    private static readonly List<TaskItem> _tasks = new()
    {
        new TaskItem { Id = 1, Title = "Learn C# Basics", IsCompleted = true },
        new TaskItem { Id = 2, Title = "Build the API", IsCompleted = false },
        new TaskItem { Id = 3, Title = "Learn React", IsCompleted = false }
    };

    // This handles HTTP GET requests to /api/tasks
    [HttpGet]
    public ActionResult<IEnumerable<TaskItem>> GetTasks()
    {
        return Ok(_tasks);
    }
}