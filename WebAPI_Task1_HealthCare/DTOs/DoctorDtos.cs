using System.ComponentModel.DataAnnotations;

namespace WebAPI_Task1_HealthCare.DTOs
{
    public class CreateDoctorRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Specialization { get; set; }
    }

    public class UpdateDoctorRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Specialization { get; set; }
    }

    public class DoctorResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }
    }
}
