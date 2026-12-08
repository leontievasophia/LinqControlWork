using System.ComponentModel.DataAnnotations.Schema;

namespace LinqControlWork.Library
{
    [Table("authors")]
    public class Author
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = "";

        [Column("country")]
        public string Country { get; set; } = "";
    }
}