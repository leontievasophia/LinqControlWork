using System.ComponentModel.DataAnnotations.Schema;

namespace LinqControlWork.Clinic
{
    [Table("patients")]
    public class Patient
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = "";

        [Column("birth_year")]
        public short BirthYear { get; set; }
    }
}