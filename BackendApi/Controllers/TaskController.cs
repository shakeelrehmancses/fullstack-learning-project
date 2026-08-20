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

    [HttpPost]
    public ActionResult<TaskItem> CreateTask([FromBody] TaskItem newTask)
    {
        // 1. Validate the input (make sure the title isn't empty)
        if (string.IsNullOrWhiteSpace(newTask.Title))
        {
            return BadRequest("Task title is required.");
        }

        // 2. Generate a new ID (find the highest existing ID and add 1)
        newTask.Id = _tasks.Any() ? _tasks.Max(t => t.Id) + 1 : 1;

        // 3. Add the new task to our shared static list
        _tasks.Add(newTask);

        // 4. Return a "201 Created" HTTP response with the new task
        return Created($"/api/tasks/{newTask.Id}", newTask);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteTask(int id)
    {
        // 1. Find the task with the matching ID using LINQ
        var task = _tasks.FirstOrDefault(t => t.Id == id);

        // 2. If it doesn't exist, return a 404 Not Found error
        if (task == null)
        {
            return NotFound($"Task with ID {id} not found.");
        }

        // 3. Remove the task from our shared static list
        _tasks.Remove(task);

        // 4. Return a "204 No Content" response (standard for successful DELETE)
        return NoContent();
    }
}