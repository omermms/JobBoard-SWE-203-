using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobBoard.Models
{
    // Başvuru tablosu
    public class JobApplication
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [Display(Name = "Ad Soyad")]
        public string ApplicantName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir E-posta adresi giriniz.")]
        [Display(Name = "E-posta")]
        public string ApplicantEmail { get; set; } = string.Empty;

        // Hangi ilana başvuruldu
        public int JobPostId { get; set; }

        [ForeignKey("JobPostId")]
        public JobPost? JobPost { get; set; }

        public string UserId { get; set; }
    }
}
