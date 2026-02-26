using System.ComponentModel.DataAnnotations;

namespace JobBoard.Models
{
    // Kategori tablosu
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [Display(Name = "Kategori Adı")]
        public string Name { get; set; } = string.Empty;

        // Bir kategoride birden fazla ilan olabilir
        public ICollection<JobPost>? JobPosts { get; set; }
    }
}
