using AuroraJoaillerieWeb.Entities;
using AuroraJoaillerieWeb.Models;
using AuroraJoaillerieWeb.Repositories.Abstract;
using Iyzipay;
using Iyzipay.Model;
using Iyzipay.Request;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Threading.Tasks;

namespace AuroraJoaillerieWeb.Controllers
{
    public class OrderController : Controller
    {
        //sessionları alabilmek için cartı DI ediyoruz
        private Cart cart;
        private readonly IOrderRepository _repositroy;
        public OrderController(Cart cartService, IOrderRepository repositroy)
        {
            cart = cartService;
            _repositroy = repositroy;
        }
        public IActionResult CheckOut()
        {
            return View(new OrderViewModel()
            {
                Cart = cart
            });
        }
        [HttpPost]
        public async Task<IActionResult> CheckOut(OrderViewModel model)
        {
            if (cart.Items.Count == 0)
            {
                ModelState.AddModelError("", "Sepetinizde herhangi bir ürün bulunmamaktadır.");
            }
            if (ModelState.IsValid)
            {
                var order = new Order
                {
                    Name = model.Name,
                    City = model.City,
                    Email = model.Email,
                    Phone = model.Phone,
                    AdressLine = model.AdressLine,
                    OrderDate = DateTime.Now,
                    OrderItems = cart.Items.Select(x => new AuroraJoaillerieWeb.Entities.OrderItem
                    {
                        ProductId = x.Product.ProductId,
                        Price = x.Product.Price,
                        Quantity = x.Quantity
                    }).ToList()
                };
                //bind never etmiş olduğumuz için tekrardan atıyoruz
                model.Cart = cart;
                var payment = await ProcessPayment(model);
                if (payment.Status == "success")
                {
                    _repositroy.SaveOrder(order);
                    cart.Clear();
                    return RedirectToPage("/Completed", new { OrderId = order.OrderId });
                }
                if (payment.Status != "success")
                {
                    ModelState.AddModelError(string.Empty,
               $"Ödeme başarısız: {payment.ErrorMessage ?? payment.ErrorCode ?? "Bilinmeyen hata"}");
                    model.Cart = cart;
                    return View(model);
                }
                // Completed page'ına giderken OrderId'yi de gönderiyoruz ve onu SupportGet ile yakalayıp sayfada yazdırcaz
            }
            model.Cart = cart;
            return View(model);
        }
        private async Task<Payment> ProcessPayment(OrderViewModel model)
        {
            Options options = new Options();
            options.ApiKey = "sandbox-csqihC1lzNRLVGgD1occXfb6osYQR2SS";
            options.SecretKey = "sandbox-xab8MTiWZ7vLhO4ESaW09ORSSmQBaCvf";
            options.BaseUrl = "https://sandbox-api.iyzipay.com";

            CreatePaymentRequest request = new CreatePaymentRequest();
            request.Locale = Locale.TR.ToString();
            request.ConversationId = new Random().Next(111111111, 999999999).ToString();
            request.Price = model?.Cart?.CalculateTotal().ToString("0.00", CultureInfo.InvariantCulture);
            request.PaidPrice = model?.Cart?.CalculateTotal().ToString("0.00", CultureInfo.InvariantCulture);
            request.Currency = Currency.TRY.ToString();
            request.Installment = 1;
            request.BasketId = "B67832";
            request.PaymentChannel = PaymentChannel.WEB.ToString();
            request.PaymentGroup = PaymentGroup.PRODUCT.ToString();

            PaymentCard paymentCard = new PaymentCard();
            paymentCard.CardHolderName = model?.CartName;
            paymentCard.CardNumber = model?.CartNumber;
            paymentCard.ExpireMonth = model?.ExpirationMonth;
            paymentCard.ExpireYear = model?.ExpirationYear;
            paymentCard.Cvc = model?.Cvc;
            paymentCard.RegisterCard = 0;
            request.PaymentCard = paymentCard;

            Buyer buyer = new Buyer();
            buyer.Id = "BY789";
            buyer.Name = "Türkay";
            buyer.Surname = "Doe";
            buyer.GsmNumber = "+905350000000";
            buyer.Email = "email@email.com";
            buyer.IdentityNumber = "74300864791";
            buyer.LastLoginDate = "2015-10-05 12:43:35";
            buyer.RegistrationDate = "2013-04-21 15:12:09";
            buyer.RegistrationAddress = "Nidakule Göztepe, Merdivenköy Mah. Bora Sok. No:1";
            buyer.Ip = "85.34.78.112";
            buyer.City = "Istanbul";
            buyer.Country = "Turkey";
            buyer.ZipCode = "34732";
            request.Buyer = buyer;

            Address shippingAddress = new Address();
            shippingAddress.ContactName = "Jane Doe";
            shippingAddress.City = "Istanbul";
            shippingAddress.Country = "Turkey";
            shippingAddress.Description = "Nidakule Göztepe, Merdivenköy Mah. Bora Sok. No:1";
            shippingAddress.ZipCode = "34742";
            request.ShippingAddress = shippingAddress;

            Address billingAddress = new Address();
            billingAddress.ContactName = "Jane Doe";
            billingAddress.City = "Istanbul";
            billingAddress.Country = "Turkey";
            billingAddress.Description = "Nidakule Göztepe, Merdivenköy Mah. Bora Sok. No:1";
            billingAddress.ZipCode = "34742";
            request.BillingAddress = billingAddress;

            List<BasketItem> basketItems = new List<BasketItem>();
            foreach (var item in model?.Cart?.Items ?? Enumerable.Empty<CartItem>())
            {
                BasketItem firstBasketItem = new BasketItem();
                firstBasketItem.Id = item.Product.ProductId.ToString();
                firstBasketItem.Name = item.Product.ProductName;
                firstBasketItem.Category1 = "Kategori";
                firstBasketItem.ItemType = BasketItemType.PHYSICAL.ToString();
                firstBasketItem.Price = item.Product.Price.ToString("0.00", CultureInfo.InvariantCulture);
                Console.WriteLine(firstBasketItem.Price);
                basketItems.Add(firstBasketItem);
            }

            request.BasketItems = basketItems;

            Payment payment = await Payment.Create(request, options);
            return payment;
        }
    }
}
