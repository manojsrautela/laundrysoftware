namespace laundrymanagement.Dto
{
    public class OrderDto
    {
        public int CustomerId { get; set; }
        public List<OrderItemDto>OrderItems { get; set; }
    }
}
