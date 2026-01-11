namespace Application.Dtos.RestaurantTableDtos
{
    public class CreateTableDto
    {
        public int TableNumber { get; set; }
        public int Seats { get; set; }
        public bool IsAvailable { get; set; }
    }
}
