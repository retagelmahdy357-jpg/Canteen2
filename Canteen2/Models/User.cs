using System.ComponentModel.DataAnnotations;

namespace Canteen2.Models
{
    public class User
    {
        [key]
        public int UserId {  get; set; }
        [Required(ErrorMessage = "required")]
        public string UserName { get; set; }
        [Required (ErrorMessage ="required")]
        [EmailAddress (ErrorMessage ="Must Be Format")]
        public string UserEmail { get; set; }
       // [Range(8,int.MaxValue,ErrorMessage ="Must be 8 Num") ]
        public string Password { get; set; }
       // [StringLength(11 , ErrorMessage ="must Be 11 Num")]
        public int Phone {  get; set; }
        public string Role {  get; set; }
        public List<User> Users { get; set; }   
        public List<FoodItem> FoodItems { get; set; }
        public List<Order>orders { get; set; }
    }
}
