using System.ComponentModel.DataAnnotations.Schema;

namespace LinqControlWork.Shop
{
    [Table("orders")]
    public class Order
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("customer_id")]
        public int CustomerId { get; set; }

        [Column("order_date", TypeName = "timestamp without time zone")]
        public DateTime OrderDate { get; set; }
    }
}