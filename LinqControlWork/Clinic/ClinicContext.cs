using Microsoft.EntityFrameworkCore;

namespace LinqControlWork.Clinic
{
    public class ClinicContext : DbContext
    {
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(
                Environment.GetEnvironmentVariable("CLINIC_DB_CONNECTION")
                ?? throw new InvalidOperationException(
                    "Connection string is missing"));
        }
    }
}