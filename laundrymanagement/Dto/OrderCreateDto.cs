namespace laundrymanagement.Dto
{
    public class OrderCreateDto
    {
        public int CustomerId { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }
}
