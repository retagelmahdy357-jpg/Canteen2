using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen2.Models
{
    public class Staff
    {
        [key]
        public int StaffId { get; set; }
        [Required(ErrorMessage = "required")]
        public string StaffName { get; set; }
        [Required(ErrorMessage = "required")]
        public string JobTitle { get;set; }
        [StringLength(11, ErrorMessage = "must Be 11 Num")]
        public int Phone {  get; set; }
        public string Statue { get; set; }
        public int UserId {  get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
        public List<Order> Orders { get; set; }
    }
}
