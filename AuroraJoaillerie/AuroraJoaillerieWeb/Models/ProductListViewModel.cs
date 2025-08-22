namespace AuroraJoaillerieWeb.Models
{
    public class ProductListViewModel
    {
        public List<ProductViewModel> Products { get; set; } = new List<ProductViewModel>();
        public PageInfo PageInfo { get; set; } = new(); //bunlara referans ver yani boş durmasınlar
        public string? CurrentCategory { get; set; }   // <-- EKLENDİ

    }
}
