using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen2.Models
{
    public class FoodItem
    {
        [key]
        public int FoodItemId { get; set; }
        [Required(ErrorMessage = "required")]
        public string Name { get; set; }
        [Range(1,int.MaxValue,ErrorMessage ="Must be<Zero")]
        public int Price {  get; set; }
        [Required(ErrorMessage = "required")]
        public string Category {  get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public List<Order> Orders { get; set; }
    }
}
