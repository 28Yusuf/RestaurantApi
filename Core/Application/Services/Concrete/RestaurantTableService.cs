using Application.Dtos.RestaurantTableDtos;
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
    public class RestaurantTableService : IRestaurantTableService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RestaurantTableService(
           IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IResult> AddTable(CreateTableDto dto)
        {
            var entity = _mapper.Map<RestaurantTable>(dto);

            var validationResult = ValidationTool.Validate(
                new TableValidator(),
                entity,
                out List<ValidationErrorModel> errors);

            if (!validationResult)
                return new ErrorResult(errors.ValidationErrorMessagesWithNewLine());

            _unitOfWork.GetRepository<RestaurantTable>().Add(entity);
            await _unitOfWork.SaveAsync();
            return new SuccessResult("Table added successfully.");
        }

        public IDataResult<List<ResultTableDto>> GetAllActiveTables()
        {
            var tables = _unitOfWork.GetRepository<RestaurantTable>().GetWhere(x => x.IsAvailable);
            var result = _mapper.Map<List<ResultTableDto>>(tables);

            if (result == null) return new ErrorDataResult<List<ResultTableDto>>(new List<ResultTableDto>(), "No Active Table");

            return new SuccessDataResult<List<ResultTableDto>>(result);
        }

        public IDataResult<List<ResultTableDto>> GetAllTables()
        {
            var tables = _unitOfWork.GetRepository<RestaurantTable>().GetAll();
            var result = _mapper.Map<List<ResultTableDto>>(tables);

            if (result == null) return new SuccessDataResult<List<ResultTableDto>>(new List<ResultTableDto>(), "No Table");

            return new SuccessDataResult<List<ResultTableDto>>(result);
        }

        public async Task<IDataResult<ResultTableDto>> GetTableById(int id)
        {
            var table = await _unitOfWork.GetRepository<RestaurantTable>().GetById(id);

            var result = _mapper.Map<ResultTableDto>(table);

            if (result == null) return new ErrorDataResult<ResultTableDto>("Table not found");

            return new SuccessDataResult<ResultTableDto>(result);
        }

        public IDataResult<ResultTableDto> GetTableByNumber(int tableNumber)
        {
            var table = _unitOfWork.GetRepository<RestaurantTable>().GetAll().FirstOrDefault(t => t.TableNumber == tableNumber);
            var result = _mapper.Map<ResultTableDto>(table);

            if (result == null) return new ErrorDataResult<ResultTableDto>(null!, "Table not found");

            return new SuccessDataResult<ResultTableDto>(result);
        }

        public async Task<IResult> RemoveTable(int id)
        {
            bool deleted = await _unitOfWork.GetRepository<RestaurantTable>().DeleteByIdAsync(id);
            int result = deleted ? await _unitOfWork.SaveAsync() : 0;

            return result > 0
                ? new SuccessResult("Table removed successfully")
                : new ErrorResult("Table not found");
        }

        public async Task<IResult> UpdateTable(UpdateTableDto dto)
        {
            var entity = _mapper.Map<RestaurantTable>(dto);

            var validationResult = ValidationTool.Validate(
                new TableValidator(),
                entity,
                out List<ValidationErrorModel> errors);

            if (!validationResult)
                return new ErrorResult(errors.ValidationErrorMessagesWithNewLine());

            _unitOfWork.GetRepository<RestaurantTable>().Update(entity);
            await _unitOfWork.SaveAsync();
            return new SuccessResult("Table updated successfully");
        }
    }
}