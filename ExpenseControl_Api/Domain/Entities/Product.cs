using System.ComponentModel.DataAnnotations;

namespace ExpenseControl_Api.Domain.Entities
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        public int  UserId { get; set; }

        public string ProductName { get; set; } = string.Empty;
    }
}
