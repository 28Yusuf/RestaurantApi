namespace Application.Dtos.RestaurantTableDtos
{
    public class ResultTableDto
    {
        public int Id { get; set; }
        public int TableNumber { get; set; }
        public int Seats { get; set; }
        public bool IsAvailable { get; set; }
    }
}
