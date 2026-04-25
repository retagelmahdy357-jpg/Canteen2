using System.ComponentModel.DataAnnotations;
using Canteen2.Models;

namespace Canteen2.VeiwModel
{
    public class FoodItemVM
    {
        public int FoodItemId { get; set; }
        
        public string Name { get; set; }
        
        public int Price { get; set; }
        
        public string Category { get; set; }
        public int UserId { get; set; }
        public List<User>users { get; set; }
    }
}
