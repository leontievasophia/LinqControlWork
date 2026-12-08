using System.ComponentModel.DataAnnotations.Schema;

namespace LinqControlWork.University
{
    [Table("courses")]
    public class Course
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("title")]
        public string Title { get; set; } = "";

        [Column("credits")]
        public short Credits { get; set; }

        [Column("teacher")]
        public string Teacher { get; set; } = "";
    }
}