using System.ComponentModel.DataAnnotations.Schema;

namespace LinqControlWork.Shop
{
    [Table("customers")]
    public class Customer
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = "";

        [Column("city")]
        public string City { get; set; } = "";
    }
}