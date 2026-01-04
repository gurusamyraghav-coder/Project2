using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Project2.Pages
{
    public class PassportModel : PageModel
    {
        public string UserName { get; set; } = "Explorer Jane";
        public int TotalPoints { get; set; } = 450;
        public int TotalCheckins { get; set; } = 15;
        public int TotalBadges => EarnedBadges.Count;

        public List<BadgeItem> EarnedBadges { get; set; } = new();
        public List<BadgeItem> LockedBadges { get; set; } = new();
        public List<CheckInItem> RecentCheckins { get; set; } = new();

        public void OnGet()
        {
            // Mock Earned Badges
            EarnedBadges = new List<BadgeItem>
            {
                new BadgeItem { Name = "First Steps", Color = "#3B82F6", EarnedDate = "01/01/2026" },
                new BadgeItem { Name = "Foodie", Color = "#F59E0B", EarnedDate = "02/01/2026" },
                new BadgeItem { Name = "Local Hero", Color = "#10B981", EarnedDate = "03/01/2026" }
            };

            // Mock Locked Badges
            LockedBadges = new List<BadgeItem>
            {
                new BadgeItem { Name = "Trail Master", Description = "Visit 50 shops" },
                new BadgeItem { Name = "Early Bird", Description = "Check in before 9 AM" }
            };

            // Mock Recent Check-ins
            RecentCheckins = new List<CheckInItem>
            {
                new CheckInItem { ShopName = "Clementi Bakery", Date = "03/01/2026", Points = 15 },
                new CheckInItem { ShopName = "Artisan Goods", Date = "02/01/2026", Points = 10 }
            };
        }
    }

    public class BadgeItem
    {
        public string Name { get; set; } = "";
        public string Color { get; set; } = "#FF6B6B";
        public string EarnedDate { get; set; } = "";
        public string Description { get; set; } = "";
    }

    public class CheckInItem
    {
        public string ShopName { get; set; } = "";
        public string Date { get; set; } = "";
        public int Points { get; set; }
    }
}
