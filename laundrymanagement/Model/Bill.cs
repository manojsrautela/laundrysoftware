namespace laundrymanagement.Model
{
    public class Bill
    {

        public int BillId { get; set; }
        public int OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime BillDate { get; set; }
        public Order Order { get; set; }
        public bool Ispaid { get; set; }
    }
}
