using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;

namespace Acme.OrdersWeb.Models
{
    [Table("orders")]
    public class Order
    {
        [Key]
        public int Id { get; set; }
        public string Status { get; set; }
        public decimal Total { get; set; }
    }

    public class OrdersContext : DbContext
    {
        public DbSet<Order> Orders { get; set; }
    }
}
