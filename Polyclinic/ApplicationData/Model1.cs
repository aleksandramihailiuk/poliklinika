using System.Data.Entity;

namespace Polyclinic.ApplicationData
{
    public class Model1 : DbContext
    {
        public Model1() : base("name=PolyclinicConnection") { }

        public virtual DbSet<User> User { get; set; }
        public virtual DbSet<Role> Role { get; set; }
        public virtual DbSet<Patient> Patient { get; set; }
        public virtual DbSet<Doctor> Doctor { get; set; }
        public virtual DbSet<Diagnosis> Diagnosis { get; set; }
        public virtual DbSet<SocialStatus> SocialStatus { get; set; }
        public virtual DbSet<PatientStatus> PatientStatus { get; set; }
        public virtual DbSet<Specialization> Specialization { get; set; }
        public virtual DbSet<Qualification> Qualification { get; set; }

        private static Model1 _context;
        public static Model1 GetContext()
        {
            if (_context == null)
                _context = new Model1();
            return _context;
        }
    }
}