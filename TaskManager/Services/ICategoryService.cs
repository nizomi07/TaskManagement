using TaskManager.Entities;

namespace TaskManager.Services;

public interface ICategoryService
{
    public void AddCategory(Category category);
    public void UpdateCategory(Category category);
    public void DeleteCategory(int categoryId);
    public Category GetCategoryById(int categoryId);
    public List<Category> GetCategories();
}