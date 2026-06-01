using System.Text.Json.Serialization;

namespace PharmaAPI.Models
{
    public class Medicine
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("fullName")]
        public string FullName { get; set; }
        [JsonPropertyName("notes")]
        public string Notes { get; set; }

        [JsonPropertyName("expiryDate")]
        public DateTime ExpiryDate { get; set; }
        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }
        [JsonPropertyName("price")] 
        public decimal Price { get; set; }
        [JsonPropertyName("brand")]
        public string Brand { get; set; }
    }
}
