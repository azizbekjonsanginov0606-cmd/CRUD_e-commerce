using Domain.Models;

namespace Infrastructure.Interfaces;

public interface ICategory
{
    void AddCategory(Category Category);
    List<Category> GetAllCategorys();
    Category? GetCategoryById(int id);
    void UpdateCategory(Category Category);
    void DeleteCategory(int id);
}
