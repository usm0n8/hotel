using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistance.Data;

namespace Infrastructure.Repositories;

public class CategoryRepository(AppDbContext context) : ICategoryRepository
{
    public async Task CreateCategory(Category category)
    {
        context.Categories.Add(category);
        await context.SaveChangesAsync();
    }

    public async Task DeleteCategory(Category category)
    {
        context.Categories.Remove(category);
        await context.SaveChangesAsync();
    }

    public async Task<IQueryable<Category>> GetAllCategories()
    {
        return context.Categories.AsQueryable();
    }

    public async Task<Category?> GetCategoryById(int id)
    {
        return await context.Categories.FindAsync(id);
    }

    public async Task UpdateCategory(Category category)
    {
        context.Categories.Update(category);
        await context.SaveChangesAsync();
    }

}
