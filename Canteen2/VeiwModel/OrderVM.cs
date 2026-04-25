using Canteen2.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Canteen2.VeiwModel
{
    public class OrderVM
    {
        public int OrderId { get; set; }

        public DateTime OrderDate { get; set; }
        
        public int TotalPrice { get; set; }
       
        public string Statue { get; set; }

        public int UserId { get; set; }
      public List<User>users { get; set; }
        
        public int StaffId { get; set; }
      public List<Staff>staffs { get; set; }
        
        public int FoodItemId { get; set; }
        public List<FoodItem> foodItems { get; set; }
    }
}
