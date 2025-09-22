using TI_Net_2025_Rappel_MVC.Models.Enums;

namespace TI_Net_2025_Rappel_MVC.Models.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public UserRole Role { get; set; }
    }
}
