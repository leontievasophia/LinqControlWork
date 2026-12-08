using System.ComponentModel.DataAnnotations.Schema;

namespace LinqControlWork.Shop
{
    [Table("products")]
    public class Product
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = "";

        [Column("category")]
        public string Category { get; set; } = "";

        [Column("price")]
        public decimal Price { get; set; }
    }
}