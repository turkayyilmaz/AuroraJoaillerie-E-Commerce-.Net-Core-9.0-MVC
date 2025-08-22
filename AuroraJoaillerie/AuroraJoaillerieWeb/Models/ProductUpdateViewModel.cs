using System.ComponentModel.DataAnnotations;

namespace AuroraJoaillerieWeb.Models
{
    public class ProductUpdateViewModel
    {
        public int ProductId { get; set; }
        [Required(ErrorMessage = "Zorunlu Alan")]
        [MaxLength(128)]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Zorunlu Alan")]
        [MaxLength(2000)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Zorunlu Alan")]
        [MaxLength(200)]
        public string ShortDescription { get; set; }

        [Required(ErrorMessage = "Zorunlu Alan")]
        [DataType(DataType.Currency)]
        [Range(0, (double)decimal.MaxValue)]
        public decimal Price { get; set; }

        [DataType(DataType.Currency)]
        [Range(0, (double)decimal.MaxValue)]
        public decimal? DiscountPrice { get; set; }

        //iki alanı da zorunlu kılma özellikle ? ekle
        public IFormFile? ImageFile { get; set; }
        public string ImageUrl { get; set; } 

        [Required(ErrorMessage = "Zorunlu Alan")]
        [MaxLength(50)]
        public string SKU { get; set; }

        [Required(ErrorMessage = "Zorunlu Alan")]
        public int StockQuantity { get; set; }

        // varsayılan değerler veritabanı tarafında belirlenmeli; burada gösterimliktir
        public bool IsActive { get; set; } = true;

        public bool IsFeatured { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }

        [Required(ErrorMessage = "Zorunlu Alan")]
        public double Weight { get; set; }

        [MaxLength(1000)]
        public string Tags { get; set; }

        [Required(ErrorMessage = "Zorunlu Alan")]
        public int CategoryId { get; set; }
    }
}
