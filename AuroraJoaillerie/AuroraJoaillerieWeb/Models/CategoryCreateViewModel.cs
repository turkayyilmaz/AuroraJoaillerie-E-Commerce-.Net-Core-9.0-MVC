using System.ComponentModel.DataAnnotations;

namespace AuroraJoaillerieWeb.Models
{
    public class CategoryCreateViewModel
    {
        public int CategoryId { get; set; }
        [Required(ErrorMessage = "Kategori alanı boş bırakılamaz.")]
        [MaxLength(100, ErrorMessage = "Kategori ismi 100 harf adedini geçemez.")]
        public string CategoryName { get; set; }
        public bool IsActive { get; set; }
    }
}
