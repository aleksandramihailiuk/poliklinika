using System.ComponentModel.DataAnnotations;

namespace Polyclinic.ApplicationData
{
    public partial class User
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public int IDRole { get; set; }
        public virtual Role Role { get; set; }
    }

    public partial class Role
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }

    public partial class Patient
    {
        public int ID { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public System.DateTime BirthDate { get; set; }
        public int IDSocialStatus { get; set; }
        public int IDPatientStatus { get; set; }

        public string FullName => $"{LastName} {FirstName} {MiddleName}";
        public virtual SocialStatus SocialStatus { get; set; }
        public virtual PatientStatus PatientStatus { get; set; }
    }

    public partial class Doctor
    {
        public int ID { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public int IDSpecialization { get; set; }
        public int IDQualification { get; set; }
        public int? IDUser { get; set; }

        public string FullName => $"{LastName} {FirstName} {MiddleName}";
        public virtual Specialization Specialization { get; set; }
        public virtual Qualification Qualification { get; set; }
        public virtual User User { get; set; }
    }

    public partial class Diagnosis
    {
        public int ID { get; set; }
        public int IDPatient { get; set; }
        public int IDDoctor { get; set; }
        public string DiseaseName { get; set; }
        public bool IsAmbulatoryTreatment { get; set; }
        public int? DisabilityPeriod { get; set; }
        public bool IsDispensaryObservation { get; set; }
        public System.DateTime TreatmentStartDate { get; set; }
        public System.DateTime? TreatmentEndDate { get; set; }

        public virtual Patient Patient { get; set; }
        public virtual Doctor Doctor { get; set; }
    }

    public partial class SocialStatus
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }

    public partial class PatientStatus
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }

    public partial class Specialization
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }

    public partial class Qualification
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }
}