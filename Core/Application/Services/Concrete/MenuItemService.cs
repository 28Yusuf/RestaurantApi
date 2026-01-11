using Application.Dtos.MenuItemDtos;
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
    public class MenuItemService : IMenuItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MenuItemService(
           IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IResult> AddMenuItem(MenuItemCreateDto dto)
        {
            var entity = _mapper.Map<MenuItem>(dto);

            var validationResult = ValidationTool.Validate(
                new MenuItemValidator(),
                entity,
                out List<ValidationErrorModel> errors);

            if (!validationResult)
                return new ErrorResult(errors.ValidationErrorMessagesWithNewLine());

            _unitOfWork.GetRepository<MenuItem>().Add(entity);
            await _unitOfWork.SaveAsync();
            return new SuccessResult("Menu item added successfully.");
        }

        public IDataResult<List<MenuItemResultDto>> GetAllMenuItems()
        {
            var menuItems = _unitOfWork.GetRepository<MenuItem>().GetAll();
            var result = _mapper.Map<List<MenuItemResultDto>>(menuItems);

            if(result==null) 
            {
                return new SuccessDataResult<List<MenuItemResultDto>>(
                result,
                "No menu items found.");
            }

            return new SuccessDataResult<List<MenuItemResultDto>>(
                result,
                "Menu items retrieved successfully.");
        }

        public async Task<IDataResult<MenuItemResultDto>> GetMenuItemById(int id)
        {
            var menuItem = await _unitOfWork.GetRepository<MenuItem>().GetById(id);

            var result = _mapper.Map<MenuItemResultDto>(menuItem);

            if (result == null)
            {
                return new ErrorDataResult<MenuItemResultDto>(
                result,
                "Menu item not found.");
            }

            return new SuccessDataResult<MenuItemResultDto>(
                result,
                "Menu item retrieved successfully.");
        }

        public async Task<IResult> RemoveMenuItem(int id)
        {
            bool deleted = await _unitOfWork.GetRepository<MenuItem>().DeleteByIdAsync(id);
            int result = deleted ? await _unitOfWork.SaveAsync() : 0;

            return result > 0
                ? new SuccessResult("Menu item removed successfully.")
                : new ErrorResult("Menu item not found.");
        }

        public async Task<IResult> UpdateMenuItem(MenuItemUpdateDto dto)
        {
            var entity = _mapper.Map<MenuItem>(dto);

            var validationResult = ValidationTool.Validate(
                new MenuItemValidator(),
                entity,
                out List<ValidationErrorModel> errors);

            if (!validationResult)
                return new ErrorResult(errors.ValidationErrorMessagesWithNewLine());

            _unitOfWork.GetRepository<MenuItem>().Update(entity);
            await _unitOfWork.SaveAsync();
            return new SuccessResult("Menu item updated successfully.");
        }
    }
}