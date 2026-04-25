using System.ComponentModel.DataAnnotations;
using Canteen2.Models;

namespace Canteen2.VeiwModel
{
    public class StaffVM
    {
        public int StaffId { get; set; }
        
        public string StaffName { get; set; }
       
        public string JobTitle { get; set; }
       
        public int Phone { get; set; }
        public string Statue { get; set; }
        public int UserId { get; set; }
       public List<User>users { get; set; }
    }
}
