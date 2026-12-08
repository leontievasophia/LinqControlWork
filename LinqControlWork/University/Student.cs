using System.ComponentModel.DataAnnotations.Schema;

namespace LinqControlWork.University
{
    [Table("students")]
    public class Student
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = "";

        [Column("group_name")]
        public string GroupName { get; set; } = "";
    }
}