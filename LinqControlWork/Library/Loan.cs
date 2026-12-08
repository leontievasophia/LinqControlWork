using System.ComponentModel.DataAnnotations.Schema;

namespace LinqControlWork.Library
{
    [Table("loans")]
    public class Loan
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("book_id")]
        public int BookId { get; set; }

        [Column("reader")]
        public string Reader { get; set; } = "";

        [Column("loan_date")]
        public DateOnly LoanDate { get; set; }

        [Column("return_date")]
        public DateOnly? ReturnDate { get; set; }
    }
}