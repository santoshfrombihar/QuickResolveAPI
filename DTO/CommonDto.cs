using System.ComponentModel.DataAnnotations;

namespace QuickResolveAPI.DTO
{

    public class UpdateShopSettingsDto
    {
        [Required(ErrorMessage = "Shop name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Shop name must be between 2 and 100 characters")]
        public string ShopName { get; set; }
    }

    public class HealthStatusDto
    {
        public string Status { get; set; }
        public DateTime Timestamp { get; set; }
        public string Version { get; set; }
        public string Environment { get; set; }
    }
}