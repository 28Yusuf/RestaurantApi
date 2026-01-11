using Application.Dtos.RestaurantTableDtos;
using Application.Services.Abstracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TableController : ControllerBase
    {
        private readonly IRestaurantTableService _restaurantTableService;
        public TableController(IRestaurantTableService restaurantTableService)
        {
            _restaurantTableService = restaurantTableService;
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            return Ok(_restaurantTableService.GetAllTables());
        }

        [HttpGet("GetAllAvailable")]
        public IActionResult GetActives()
        {
            return Ok(_restaurantTableService.GetAllActiveTables());
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _restaurantTableService.GetTableById(id);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpGet("GetByNumber/{tableNumber}")]
        public IActionResult GetByNumber(int tableNumber)
        {
            var result = _restaurantTableService.GetTableByNumber(tableNumber);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateTableDto dto)
        {
            var result = await _restaurantTableService.AddTable(dto);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] UpdateTableDto dto)
        {
            var result = await _restaurantTableService.UpdateTable(dto);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _restaurantTableService.RemoveTable(id);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }
    }
}
