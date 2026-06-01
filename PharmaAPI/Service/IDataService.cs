using PharmaAPI.Models;

namespace PharmaAPI.Service
{
    public interface IDataService
    {

        DataStore GetData();
        List<Medicine> GetMedicines();
        void AddMedicine(Medicine medicine);

        void AddSale(SaleRecord sale);
    }
}
