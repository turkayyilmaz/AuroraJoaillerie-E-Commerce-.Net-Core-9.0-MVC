using AuroraJoaillerieWeb.Entities;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AuroraJoaillerieWeb.Models
{
    public class CategoryViewModels
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public bool IsActive { get; set; }
        public string Url
        {
            get
            {
                if (string.IsNullOrWhiteSpace(CategoryName))
                    return string.Empty;

                // Türkçe karakterleri dönüştür
                string normalized = CategoryName
                    .ToLower(new CultureInfo("tr-TR"))
                    .Replace("ç", "c")
                    .Replace("ğ", "g")
                    .Replace("ı", "i")
                    .Replace("ö", "o")
                    .Replace("ş", "s")
                    .Replace("ü", "u");

                // Boşlukları sil (- ile değiştirmek istersen Replace(" ", "-") kullan)
                string url = Regex.Replace(normalized, @"\s+", "-");

                return url;
            }
        }
        public List<Product> Products { get; set; }
    }
}
