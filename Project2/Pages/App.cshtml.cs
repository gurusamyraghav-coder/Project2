using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Project2.Models;

namespace Project2.Pages // This groups your page logic together
{
    public class ShopsModel : PageModel
    {
        // Mock data to match your Base44 app
        public List<Shop> AllShops = new List<Shop>
    {
        new Shop { Id = 1, Name = "Clementi Gaming Hub", Category = "gaming", Description = "Best trading cards in town.", HasPromotion = true, ImageUrl = "/images/shop1.jpg" },
        new Shop { Id = 2, Name = "Heartland Bites", Category = "food", Description = "Authentic local snacks.", HasPromotion = false, ImageUrl = "/images/shop2.jpg" }
    };

        public List<Shop> FilteredShops { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SearchQuery { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SelectedCategory { get; set; } = "all";

        public void OnGet()
        {
            FilteredShops = AllShops.Where(s =>
                (string.IsNullOrEmpty(SearchQuery) || s.Name.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase)) &&
                (SelectedCategory == "all" || s.Category == SelectedCategory)
            ).ToList();
        }
    }
}