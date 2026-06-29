using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Model
{
    public class Patients
    {
        [Key]
        public int PatientId { get; set; }
        [Required(ErrorMessage = "Patient Name should not be empty")]
        public string PatientName { get; set; }
        [Range(0,100)]
        public int Age { get; set; }
        [Required(ErrorMessage = " Gender should not be empty")]
        public string Gender { get; set; }
        [Required(ErrorMessage = "Address should not be empty")]
        public string Address { get; set; }
    }
}
