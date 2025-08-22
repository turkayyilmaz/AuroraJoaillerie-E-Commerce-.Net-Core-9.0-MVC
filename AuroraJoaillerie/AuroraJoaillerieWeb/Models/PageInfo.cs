using System;

namespace AuroraJoaillerieWeb.Models
{
    public class PageInfo
    {
        public int TotalItems { get; set; }
        public int ItemsPerPage { get; set; }
        public int TotalPages => (int)Math.Ceiling((decimal)TotalItems / ItemsPerPage);
        //gemininin ekledikleri
        public int CurrentPage { get; set; }

        // Önceki sayfa var mı?
        public bool HasPreviousPage => CurrentPage > 1;

        // Sonraki sayfa var mı?
        public bool HasNextPage => CurrentPage < TotalPages;
            
    }
}
