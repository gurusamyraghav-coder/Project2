using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Project2.Pages;

public class MapModel : PageModel
{
    public List<ShopLocation> Shops { get; set; } = new();

    public class ShopLocation
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public double Lat { get; set; }
        public double Lng { get; set; }
        public string Category { get; set; } = "";
    }

    public void OnGet()
    {
        // Sample data: In a real app, you'd pull this from a database
        Shops = new List<ShopLocation>
        {
            new() { Id = 1, Name = "Clementi Gaming Hub", Description = "Best deals on gaming gear!", Lat = 1.3150, Lng = 103.7650, Category = "Gaming" },
            new() { Id = 2, Name = "Tech Haven", Description = "Gadgets and more.", Lat = 1.3162, Lng = 103.7645, Category = "Tech" },
            new() { Id = 3, Name = "Noodle Station", Description = "Authentic local flavors.", Lat = 1.3145, Lng = 103.7660, Category = "Food" }
        };
    }
}