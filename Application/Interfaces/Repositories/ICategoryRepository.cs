using Application.DTOs.Category;
using Application.Results;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface ICategoryRepository
{
    Task CreateCategory(Category category);
    Task<IQueryable<Category>> GetAllCategories();
    Task<Category?> GetCategoryById(int id);
    Task UpdateCategory(Category category);
    Task DeleteCategory(Category category);
}
