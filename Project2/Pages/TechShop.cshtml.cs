using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Project2.Pages
{
    public class TechShopModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "You must enter your name")]
        public string Name { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "You must enter your address")]
        public string Address { get; set; }

        [BindProperty]
        public string Tech { get; set; }

        [BindProperty]
        public DateTime DeliveryDate { get; set; } = DateTime.Today;

        public string CustomerInfo { get; set; }

        private float TotalCost;
        public string TotalCostString { get; set; }
        [BindProperty]
        public int Quantity { get; set; }
        public string[] QuantityList = { "1", "2", "3", "4", "5", "6", "7" };

        [BindProperty]
        public List<string> AreChecked { get; set; }

        [BindProperty]
        public bool RAM { get; set; }
        [BindProperty]
        public bool SSD { get; set; }
        [BindProperty]
        public bool Power { get; set; }

        [BindProperty]
        public string Colour { get; set; }
        public string Message;

        public string TableHidden = "hidden";

        public string[] ColourList =
        {
            "Grey",
            "Silver",
            "Black",
            "White",
        };

        public void OnPost()
        {
            if (ModelState.IsValid)
            {
                CustomerInfo = $"{Name}, {Address}";

                if (DeliveryDate < System.DateTime.Now.AddDays(3))
                {
                    Message = "Delivery Date must at least be 3 days in advance";
                    CustomerInfo = string.Empty;
                    TotalCostString = string.Empty;
                    return;

                }

                if (Tech == "Laptop")
                {
                    TotalCost = 899.99f;
                }
                else if (Tech == "Smartphone")
                {
                    TotalCost = 599.99f;
                }
                else if (Tech == "Tablet")
                {
                    TotalCost = 499.99f;
                }
                if (RAM == true)
                {
                    TotalCost += 100.00f;
                }
                if (SSD == true) 
                {
                    TotalCost += 75.00f;
                }
                if (Power == true)
                {
                    TotalCost += 50.00f;
                }
                TotalCost *= Quantity;

                TableHidden = "";

                TotalCostString = $"${TotalCost:N2}";
            }
        }
    }
}