using Application.Dtos.MenuItemDtos;
using Application.Results.Abstracts;

namespace Application.Services.Abstracts
{
    public interface IMenuItemService
    {
        Task<IResult> AddMenuItem(MenuItemCreateDto dto);
        Task<IResult> UpdateMenuItem(MenuItemUpdateDto dto);
        Task<IResult> RemoveMenuItem(int id);
        IDataResult<List<MenuItemResultDto>> GetAllMenuItems();
        Task<IDataResult<MenuItemResultDto>> GetMenuItemById(int id);
    }
}
