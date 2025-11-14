using Dapper;
using TaskManager.Data;
using TaskManager.Entities;

namespace TaskManager.Services;

public class CategoryService : ICategoryService
{
    private readonly DataContext _context;
    
    public CategoryService()
    {
        _context = new DataContext();
    }
    
    public void AddCategory(Category category)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string insertQuery = "INSERT INTO category (name) VALUES (@name)";
        connection.Execute(insertQuery, new { name = category.Name });

        Console.WriteLine($"Category {category.Name} added to database");
    }

    public void UpdateCategory(Category category)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string updateQuery = "UPDATE category SET name=@name WHERE id=@id";
        connection.Execute(updateQuery, new { id = category.Id, name = category.Name });
        
        Console.WriteLine($"Category {category.Name} updated to database");
    }

    public void DeleteCategory(int categoryId)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string deleteQuery = "DELETE FROM category WHERE id=@id";
        connection.Execute(deleteQuery, new { id = categoryId });
        
        Console.WriteLine($"Category {categoryId} deleted from database");
    }

    public Category GetCategoryById(int categoryId)
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string selectQuery = "SELECT * FROM category WHERE id=@id";
        
        return connection.QueryFirstOrDefault<Category>(selectQuery, new { id = categoryId });
    }

    public List<Category> GetCategories()
    {
        using var connection = _context.GetConnection();
        connection.Open();
        
        string selectQuery = "SELECT * FROM category";
        return connection.Query<Category>(selectQuery).ToList();
    }
}