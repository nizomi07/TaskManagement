using Dapper;
using TaskManager.Data;
using TaskManager.Entities;

namespace TaskManager.Services;

public class TaskItemService : ITaskItemService
{
    private readonly DataContext _context;
    
    public TaskItemService()
    {
        _context = new DataContext();
    }

    public void AddTaskItem(TaskItem taskItem)
    {
        using var connection = _context.GetConnection();
        connection.Open();

        string insertQuery = @"INSERT INTO taskItem(title, description, isCompleted, createdAt, categoryId) 
                               VALUES(@Title, @Description, @IsCompleted, @CreatedAt, @CategoryId)";
                               
        connection.Execute(insertQuery, taskItem);

        Console.WriteLine("Added TaskItem!");
    }

    public void UpdateTaskItem(TaskItem taskItem)
    {
        using var connection = _context.GetConnection();
        connection.Open();

        string updateQuery = @"UPDATE taskItem 
                               SET title = @Title, 
                                   description = @Description, 
                                   isCompleted = @IsCompleted, 
                                   categoryId = @CategoryId
                               WHERE id = @Id;";

        connection.Execute(updateQuery, taskItem);
        
        Console.WriteLine("Updated TaskItem!");
    }

    public void DeleteTaskItem(int taskItemId)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string deleteQuery = "DELETE FROM taskItem WHERE id = @Id;";
        connection.Execute(deleteQuery, new { Id = taskItemId });
        
        Console.WriteLine("Deleted TaskItem!");
    }

    public TaskItem GetTaskItemById(int taskItemId)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string selectQuery = "SELECT * FROM taskItem WHERE id = @Id;";
        return connection.QueryFirstOrDefault<TaskItem>(selectQuery, new { Id = taskItemId });
    }

    public List<TaskItem> GetTaskItems()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string selectAllQuery = "SELECT * FROM taskItem";
        return connection.Query<TaskItem>(selectAllQuery).ToList();
    }
}
