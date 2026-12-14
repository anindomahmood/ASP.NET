using System.ComponentModel.DataAnnotations;

namespace MarketToMVC.Models
{
    public class Product
    {
        public int? id { get; set; }

        public required string name { get; set; }

        public required int price { get; set;}

    }
}
