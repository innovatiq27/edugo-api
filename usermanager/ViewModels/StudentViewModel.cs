using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace usermanager.ViewModels
{
    public class StudentViewModel
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("country")]
        public string Country { get; set; } = string.Empty;

        [JsonPropertyName("alpha_two_code")]
        public string CountryCode { get; set; } = string.Empty;

        [JsonPropertyName("mobileNo")]
        public List<string> MobileNumbers { get; set; } = new();

        [JsonPropertyName("Password")]
        public List<string> Passwords { get; set; } = new();
    }
}
