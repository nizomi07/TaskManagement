using TaskManager.Entities;

namespace TaskManager.Services;

public interface ITaskItemService
{
    public void AddTaskItem(TaskItem taskItem);
    public void UpdateTaskItem(TaskItem taskItem);
    public void DeleteTaskItem(int taskItemId);
    public TaskItem GetTaskItemById(int taskItemId);
    public List<TaskItem> GetTaskItems();
}