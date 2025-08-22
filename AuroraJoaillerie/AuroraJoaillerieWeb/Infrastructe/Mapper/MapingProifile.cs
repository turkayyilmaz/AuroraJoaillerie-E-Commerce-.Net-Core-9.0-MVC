using AuroraJoaillerieWeb.Entities;
using AuroraJoaillerieWeb.Models;
using AutoMapper;

namespace AuroraJoaillerieWeb.Infrastructe.Mapper
{
    public class MapingProifile : Profile
    {
        public MapingProifile()
        {
            // Product'tan ProductViewModel'e eşleştirme (bu zaten doğru çalışıyor olmalıydı)
            CreateMap<Product, ProductViewModel>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName));

            // ProductViewModel'den Product'a eşleştirme (Hata veren kısım burasıydı)
            CreateMap<ProductViewModel, Product>()
                // ForPath kullanarak Category nesnesinin içindeki CategoryName özelliğine eşleştirme yapıyoruz
                .ForPath(dest => dest.Category.CategoryName, opt => opt.MapFrom(src => src.CategoryName));
            // NOT: Eğer Category nesnesi yoksa, AutoMapper varsayılan olarak Category'yi oluşturmaya çalışır.
            // Eğer Category nesnesini manuel olarak yönetmek isterseniz, bu kısımda daha fazla detaya ihtiyacınız olabilir.
            // Örneğin:
            // .ForMember(dest => dest.Category, opt => opt.Ignore()) // Category'i AutoMapper'ın yönetmemesini söyle
            // Ve sonra AfterMap ile Category'yi manuel olarak atayabilirsiniz.
            // Ancak, genellikle ForPath yeterli olur.
            CreateMap<ProductCreateViewModel, Product>();
            CreateMap<Product, ProductUpdateViewModel>();
            CreateMap<ProductUpdateViewModel, Product>();
            CreateMap<Category, CategoryViewModels>();
            CreateMap<CategoryViewModels, Category>();
        }
    }
}
