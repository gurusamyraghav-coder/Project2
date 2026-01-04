using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

namespace Project2.Pages
{
    public class CommunityModel : PageModel
    {
        public string SelectedTab { get; set; } = "feed";

        // Mock Leaderboard Data with "Random People"
        public List<LeaderboardEntry> Leaderboard { get; set; } = new();
        public List<CommunityPost> Posts { get; set; } = new();

        public void OnGet(string tab = "feed")
        {
            SelectedTab = tab;

            // Populate Leaderboard
            Leaderboard = new List<LeaderboardEntry>
            {
                new LeaderboardEntry { Name = "ZhiHao_SG", Points = 1250, Checkins = 42, Emoji = "🏆" },
                new LeaderboardEntry { Name = "NasiLemakLover", Points = 1100, Checkins = 38, Emoji = "🥈" },
                new LeaderboardEntry { Name = "TravelWithBen", Points = 950, Checkins = 31, Emoji = "🥉" },
                new LeaderboardEntry { Name = "Sarah_K", Points = 820, Checkins = 25 },
                new LeaderboardEntry { Name = "HeartlandHero", Points = 750, Checkins = 22 },
                new LeaderboardEntry { Name = "UncleTan_88", Points = 600, Checkins = 18 },
                new LeaderboardEntry { Name = "CoffeeExplorer", Points = 450, Checkins = 15 },
                new LeaderboardEntry { Name = "Jasmine_Wong", Points = 320, Checkins = 10 }
            };

            // Mock Community Posts
            Posts = new List<CommunityPost>
            {
                new CommunityPost {
                    UserName = "NasiLemakLover",
                    Content = "Just found the best Teh C at the corner of Blk 122! Super nostalgic vibes.",
                    ShopName = "Old School Cafe",
                    Likes = 24,
                    Rating = 5,
                    TimeAgo = "2 hours ago"
                },
                new CommunityPost {
                    UserName = "TravelWithBen",
                    Content = "The queue for the carrot cake is long, but totally worth it.",
                    ShopName = "Ghim Moh Market",
                    Likes = 12,
                    Rating = 4,
                    TimeAgo = "5 hours ago"
                }
            };
        }
    }

    public class LeaderboardEntry
    {
        public string Name { get; set; }
        public int Points { get; set; }
        public int Checkins { get; set; }
        public string Emoji { get; set; } = "";
    }

    public class CommunityPost
    {
        public string UserName { get; set; }
        public string Content { get; set; }
        public string ShopName { get; set; }
        public int Likes { get; set; }
        public int Rating { get; set; }
        public string TimeAgo { get; set; }
    }
}