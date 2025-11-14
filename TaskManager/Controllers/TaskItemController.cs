using Microsoft.AspNetCore.Mvc;
using TaskManager.Entities;
using TaskManager.Services;

namespace TaskManager.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaskItemController : ControllerBase
{
    private readonly ITaskItemService _taskItemService;

    public TaskItemController(ITaskItemService taskItemService)
    {
        _taskItemService = taskItemService;
    }

    // POST: api/taskitem
    [HttpPost]
    public IActionResult AddTaskItem(TaskItem taskItem)
    {
        _taskItemService.AddTaskItem(taskItem);
        return Ok("TaskItem added successfully!");
    }

    // PUT: api/taskitem
    [HttpPut]
    public IActionResult UpdateTaskItem(TaskItem taskItem)
    {
        _taskItemService.UpdateTaskItem(taskItem);
        return Ok("TaskItem updated successfully!");
    }

    // DELETE: api/taskitem/5
    [HttpDelete("{id}")]
    public IActionResult DeleteTaskItem(int id)
    {
        _taskItemService.DeleteTaskItem(id);
        return Ok("TaskItem deleted successfully!");
    }

    // GET: api/taskitem/5
    [HttpGet("{id}")]
    public IActionResult GetTaskItemById(int id)
    {
        var taskItem = _taskItemService.GetTaskItemById(id);
        return Ok(taskItem);
    }

    // GET: api/taskitem
    [HttpGet]
    public IActionResult GetTaskItems()
    {
        var items = _taskItemService.GetTaskItems();
        return Ok(items);
    }
}