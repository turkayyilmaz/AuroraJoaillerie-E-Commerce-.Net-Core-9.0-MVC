namespace AuroraJoaillerieWeb.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public string ShortDescription { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public string ImageUrl { get; set; }
        public string SKU { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; }
        public bool IsFeatured { get; set; } //featured önce çıkan demek, site ön yüzdeki ürünler olacak
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public double Weight { get; set; }
        public string Tags { get; set; } //bunun taglarını virgül ile ver toplu olarak ayır sonra

        // Foreign Key
        public int CategoryId { get; set; }

        // Navigation Properties
        public virtual Category Category { get; set; }
    }
}
