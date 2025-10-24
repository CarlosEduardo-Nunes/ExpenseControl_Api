namespace ExpenseControl_Api.Domain.Entities
{
    public class Expenses
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int UserId { get; set; }
        public DateTime CreationDate { get; set; }
        public decimal Value { get; set; }
    }
}
