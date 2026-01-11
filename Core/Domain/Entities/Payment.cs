namespace Domain.Entities
{
    public class Payment : BaseEntity
    {
        public PaymentType PaymentType { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public int OrderId { get; set; }
        public virtual Order Order { get; set; }
    }
}
