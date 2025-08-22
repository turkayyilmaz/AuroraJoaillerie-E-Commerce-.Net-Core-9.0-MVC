namespace AuroraJoaillerieWeb.Entities
{
    public class Cart
    {
        // Sepetteki ürünleri listede tutacağız ve onları aşağıdaki metodlarla manüple edeceğiz
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        // Sepete ürün ekleme
        public virtual void AddItem(Product product, int quantity)
        {
            var item = Items.Where(x => x.Product.ProductId == product.ProductId).FirstOrDefault();
            if(item is null) //sepette ekleyeceğimiz üründen yoksa sıfırdan ekliyoruz
            {
                Items.Add(new CartItem { Product = product, Quantity = quantity});
            }
            else //sepette aynı ürün varsa quantityi arttırıyoruz
            {
                item.Quantity += quantity;
            }
        }
        // Sepetten ürün silme
        public virtual void RemoveItem(Product product)
        {
            Items.RemoveAll(i => i.Product.ProductId == product.ProductId);
        }
        // Sepetteki ürünlerin fiyatlarını döndürme
        public decimal CalculateTotal()
        {
            return Items.Sum(x => x.Product.Price * x.Quantity);
        }
        // Sepetteki tüm ürünleri silme.
        public virtual void Clear()
        {
            Items.Clear();
        }
    }

    public class CartItem
    {
        public int CartItemId { get; set; }
        public Product Product { get; set; } = new Product();
        public int Quantity { get; set; }
    }
}
