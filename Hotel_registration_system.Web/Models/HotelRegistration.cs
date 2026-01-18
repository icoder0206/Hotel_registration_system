using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Hotel_registration_system.Web.Models
{
    public class HotelRegistration
    {
        [Key]
        [DisplayName("UserId")]
        public int Id { get; set; }
        [Required]
        public string Username { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string RoomType { get; set; }
        [Required]
        public int PricePernight { get; set; }
        [Required]
        public string CheckInDate { get; set; }
        [Required]
        public string CheckOutDate { get; set; }

    }
}
