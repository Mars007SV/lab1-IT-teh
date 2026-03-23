using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace lab1
{
    [JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter))] // для сериализации/десериализации enum в виде строк
    public enum BankType // тип банку
    {
        державний,
        комерційний,
        акціонерний,
        кооперативний,
        приватний
    }

    public class Bank
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        [Required] 
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("type")]
        [Required]
        public BankType Type { get; set; }

        [JsonPropertyName("founded_year")]
        [Required]
        [Range(1000, 9999)] 
        public int FoundedYear { get; set; }

        [JsonPropertyName("capital")]
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Capital { get; set; }

        [JsonPropertyName("phone")]
        [Required]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        [JsonPropertyName("website")]
        [Required]
        [Url]
        public string Website { get; set; } = string.Empty;


    }
}
