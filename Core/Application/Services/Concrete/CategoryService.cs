using Application.Dtos.CategoryDtos;
using Application.Extensions;
using Application.Interfaces;
using Application.Results.Abstracts;
using Application.Results.Concrete;
using Application.Services.Abstracts;
using Application.Validations;
using Application.Validations.ModelValidators;
using AutoMapper;
using Domain.Entities;

namespace Application.Services.Concrete
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<IResult> AddCategory(CategoryCreateDto dto)
        {
            var entity = _mapper.Map<Category>(dto);

            var validationResult = ValidationTool.Validate(
                      new CategoryValidation(),
                      entity,
                      out List<ValidationErrorModel> errors);

            if (!validationResult)
                return new ErrorResult(errors.ValidationErrorMessagesWithNewLine());

            _unitOfWork.GetRepository<Category>().Add(entity);
            await _unitOfWork.SaveAsync();
            return new SuccessResult("Category added successfully");
        }

        public IDataResult<List<CategoryResultDto>> GetAllCategories()
        {
            var categories = _unitOfWork.GetRepository<Category>().GetAll();
            var result = _mapper.Map<List<CategoryResultDto>>(categories);

            if(result == null) return new SuccessDataResult<List<CategoryResultDto>>(new List<CategoryResultDto>()," No Data");

            return new SuccessDataResult<List<CategoryResultDto>>(result);
        }

        public async Task<IDataResult<CategoryResultDto>> GetCategoryById(int id)
        {
            var category = await _unitOfWork.GetRepository<Category>().GetById(id);
            var result = _mapper.Map<CategoryResultDto>(category);

            if(result == null) return new ErrorDataResult<CategoryResultDto>(null," No Data");

            return new SuccessDataResult<CategoryResultDto>(result);
        }

        public async Task<IResult> RemoveCategory(int id)
        {
            bool deleted = await _unitOfWork.GetRepository<Category>().DeleteByIdAsync(id);
            int result = deleted ? await _unitOfWork.SaveAsync() : 0;
            return new SuccessDataResult<IResult>(result > 0 ? new SuccessResult("Category removed successfully") : new ErrorResult("Category not found"));
        }

        public async Task<IResult> UpdateCategory(CategoryUpdateDto dto)
        {
            var entity = _mapper.Map<Category>(dto);

            var validationResult = ValidationTool.Validate(
                      new CategoryValidation(),
                      entity,
                      out List<ValidationErrorModel> errors);
            if (!validationResult)
                return new ErrorResult(errors.ValidationErrorMessagesWithNewLine());

            _unitOfWork.GetRepository<Category>().Update(entity);
            await _unitOfWork.SaveAsync();
            return new SuccessResult("Category updated successfully");
        }
    }
}
