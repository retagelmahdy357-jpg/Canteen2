using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen2.Models
{
    public class Order
    {
        [key]
        public int OrderId { get; set; }
       // [Range(typeof(DateTime),"1/1/2026","25/4/2026",ErrorMessage ="Must Be In The Past")]
        public DateTime OrderDate { get; set; }
        [Range(0, int.MaxValue,ErrorMessage ="Must be<0")]
        public int TotalPrice {  get; set; }
        [Required(ErrorMessage = "required")]
        public string Statue {  get; set; }

        public int UserId {  get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public int StaffId {  get; set; }
        [ForeignKey("StaffId")]
        public Staff  Staff { get; set; }
        public int FoodItemId { get; set; }
        [ForeignKey("FoodItemId")]
        public FoodItem FoodItem { get; set; }

    }
}
