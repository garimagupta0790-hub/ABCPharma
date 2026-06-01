using PharmaAPI.Models;
using System.Text.Json;

namespace PharmaAPI.Service
{
    public class DataService : IDataService
    {
        private readonly string _filePath = Path.Combine("Service", "Data.json");

        public DataStore GetData()
        {
            try
            {
                if (!File.Exists(_filePath))
                    return new DataStore();

                var json = File.ReadAllText(_filePath);
                var medicineData= JsonSerializer.Deserialize<DataStore>(json);
                return medicineData;
            }
            catch (Exception ex)
            {
                string exception = ex.Message;
                 return new DataStore();

            }
        }
        public void SaveData(DataStore data)
        {
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);

        }

        public List<Medicine> GetMedicines() 
        {
            return GetData().Medicines;
        }

        public void AddMedicine(Medicine medicine)
        {
            var data = GetData();
            medicine.Id = data.Medicines.Count + 1;
            data.Medicines.Add(medicine);
            SaveData(data);
        }

        public void AddSale(SaleRecord sale)
        {
            var data = GetData();
            sale.Id = data.Sales.Count + 1;
            data.Sales.Add(sale);

            var medicine = data.Medicines.FirstOrDefault(m => m.Id == sale.MedicineId);
            if (medicine != null) medicine.Quantity -= sale.QuantitySold;

            SaveData(data);
        }
    }

}
