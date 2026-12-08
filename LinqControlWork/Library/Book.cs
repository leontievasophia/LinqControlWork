using System.ComponentModel.DataAnnotations.Schema;

namespace LinqControlWork.Library
{
    [Table("books")]
    public class Book
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("title")]
        public string Title { get; set; } = "";

        [Column("author_id")]
        public int AuthorId { get; set; }

        [Column("year")]
        public short Year { get; set; }

        [Column("price")]
        public decimal Price { get; set; }

        [Column("genre")]
        public string Genre { get; set; } = "";
    }
}