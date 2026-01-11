using Application.Dtos.RestaurantTableDtos;
using Application.Results.Abstracts;

namespace Application.Services.Abstracts
{
    public interface IRestaurantTableService
    {
        Task<IResult> AddTable(CreateTableDto dto);
        Task<IResult> UpdateTable(UpdateTableDto dto);
        Task<IResult> RemoveTable(int id);
        IDataResult<List<ResultTableDto>> GetAllTables();
        IDataResult<List<ResultTableDto>> GetAllActiveTables();
        Task<IDataResult<ResultTableDto>> GetTableById(int id);
        IDataResult<ResultTableDto> GetTableByNumber(int tableNumber);
    }

}
