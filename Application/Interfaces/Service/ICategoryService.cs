using Application.DTOs.Category;
using Application.Results;

namespace Application.Interfaces.Service;

public interface ICategoryService
{
    Task<Result<CreateCategoryResponceDto>> CreateCategory(CreateCategoryDto dto);
    Task<Result<GetAllCategoryDto>> GetAllCategories();
    Task<Result<GetCategotyByIdDto>> GetCategoryById(int id);
    Task<Result<UpdateCategoryResponceDto>> UpdateCategory(int id, UpdateCategoryDto dto);
    Task<Result<DeleteCategoryDto>> DeleteCategory(int id);
}
