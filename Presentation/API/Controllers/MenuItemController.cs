using Application.Dtos.MenuItemDtos;
using Application.Services.Abstracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class MenuItemController : ControllerBase
    {
        private readonly IMenuItemService _menuItemService;
        public MenuItemController(IMenuItemService menuItemService)
        {
            _menuItemService = menuItemService;
        }

        [HttpGet]
        public ActionResult GetAll()
        {
            return Ok(_menuItemService.GetAllMenuItems());
        }

        [HttpGet("id")]
        public async Task<ActionResult> GetMenuItem(int id)
        {
            var result = await _menuItemService.GetMenuItemById(id);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MenuItemCreateDto dto)
        {
            var result = await _menuItemService.AddMenuItem(dto);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] MenuItemUpdateDto dto)
        {
            var result = await _menuItemService.UpdateMenuItem(dto);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteMenuItem(int id)
        {
            var result = await _menuItemService.RemoveMenuItem(id);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }
    }
}
