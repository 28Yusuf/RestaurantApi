using Application.Dtos.CategoryDtos;
using Application.Results.Abstracts;

namespace Application.Services.Abstracts
{
    public interface ICategoryService
    {
        Task<IResult> AddCategory(CategoryCreateDto dto);
        Task<IResult> UpdateCategory(CategoryUpdateDto dto);
        Task<IResult> RemoveCategory(int id);
        IDataResult<List<CategoryResultDto>> GetAllCategories();
        Task<IDataResult<CategoryResultDto>> GetCategoryById(int id);
    }
}
