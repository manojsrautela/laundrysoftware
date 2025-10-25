namespace laundrymanagement.Dto
{
    public class BillDto
    {

        public int Orderid { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItemDetail> Items { get; set; }
        public class OrderItemDetail
        {
            public string Servicename { get; set; }
            public int Quanity { get; set; }
            public decimal Price { get; set; }
            public decimal SubTotal { get; set; }

        }
    }
}
