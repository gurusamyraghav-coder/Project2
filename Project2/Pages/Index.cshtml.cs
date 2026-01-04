using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Project2.Models;

namespace Project2.Pages
{
    public class IndexModel : PageModel
    {
        // User Stats
        public string UserName { get; set; } = "Raghav";
        public int Points { get; set; } = 120;
        public int Badges { get; set; } = 3;
        public int Visits { get; set; } = 12;

        // The Property for the UI (Only define this ONCE)
        public List<ShopItem> FeaturedShops { get; set; } = new();
        public Quest ActiveQuest { get; set; }

        public class Quest
        {
            public string Title { get; set; }
            public int Progress { get; set; }
            public int Target { get; set; }
        }

        public void OnGet(bool reset = false)
        {
            if (reset)
            {
                // This is triggered when coming from the Onboarding trail selection
                ActiveQuest = new Quest
                {
                    Title = "New Themed Trail", // You can pass the actual trail name here too
                    Progress = 0,
                    Target = 5
                };
            }
            else
            {
                // Default data if just visiting the page normally
                ActiveQuest = new Quest
                {
                    Title = "Foodie Explorer",
                    Progress = 2,
                    Target = 5
                };
            }

            FeaturedShops = new List<ShopItem>
    {
        new ShopItem { Name = "Artisan Goods", Category = "Handmade", Rating = 4.9, Image = "/images/shop1.jpg" },
        new ShopItem { Name = "Green Grocery", Category = "Organic", Rating = 4.8, Image = "/images/shop2.jpg" },
        new ShopItem { Name = "Tech Haven", Category = "Electronics", Rating = 4.7, Image = "/images/shop3.jpg" }
    };
        }
    }

    // Keep this class definition outside or inside the namespace
    public class ShopItem
    {
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public double Rating { get; set; }
        public string Image { get; set; } = "";
    }
}