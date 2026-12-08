using System.ComponentModel.DataAnnotations.Schema;

namespace LinqControlWork.Clinic
{
    [Table("doctors")]
    public class Doctor
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = "";

        [Column("specialty")]
        public string Specialty { get; set; } = "";
    }
}