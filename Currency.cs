using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace lab1
{
    public class Currency
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        [Required]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("sell_rate")]
        [Required]
        [Range(0.000001, double.MaxValue)]
        public decimal SellRate { get; set; }

        [JsonPropertyName("buy_rate")]
        [Required]
        [Range(0.000001, double.MaxValue)]
        public decimal BuyRate { get; set; }

        [JsonPropertyName("bank_id")]
        [Required]
        [Range(1, int.MaxValue)]
        public int BankId { get; set; }
    }
}
