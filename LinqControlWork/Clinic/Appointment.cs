using System.ComponentModel.DataAnnotations.Schema;

namespace LinqControlWork.Clinic
{
    [Table("appointments")]
    public class Appointment
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("doctor_id")]
        public int DoctorId { get; set; }

        [Column("patient_id")]
        public int PatientId { get; set; }

        [Column("appointment_date", TypeName = "timestamp without time zone")]
        public DateTime AppointmentDate { get; set; }

        [Column("cost")]
        public decimal? Cost { get; set; }
    }
}