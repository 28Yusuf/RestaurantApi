namespace Domain.Entities
{
    public class Order : BaseEntity
    {
        public int RestaurantTableId { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalPrice { get; set; }

        public RestaurantTable RestaurantTable { get; set; }
    }
}
