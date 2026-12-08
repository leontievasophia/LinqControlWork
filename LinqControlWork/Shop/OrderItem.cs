using System.ComponentModel.DataAnnotations.Schema;

namespace LinqControlWork.Shop
{
    [Table("order_items")]
    public class OrderItem
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("order_id")]
        public int OrderId { get; set; }

        [Column("product_id")]
        public int ProductId { get; set; }

        [Column("qty")]
        public int Qty { get; set; }
    }
}