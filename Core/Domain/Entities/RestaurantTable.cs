namespace Domain.Entities
{
    public class RestaurantTable
        : BaseEntity
    {
        public int TableNumber { get; set; }
        public int Seats { get; set; }
        public bool IsAvailable { get; set; }
    }
}
