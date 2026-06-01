using System.Text.Json.Serialization;

namespace PharmaAPI.Models
{
    public class SaleRecord
    {
        public int Id { get; set; }
        public int MedicineId { get; set; }
        public int QuantitySold { get; set; }
        public DateTime SaleDate { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class DataStore
    {
        [JsonPropertyName("medicines")]
        public List<Medicine> Medicines { get; set; } = new();
        [JsonPropertyName("sales")]
        public List<SaleRecord> Sales { get; set; } = new();
    }
}
