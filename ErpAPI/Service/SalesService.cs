uusing ErpAPI.Entities;
using ErpAPI.Interfaces;

namespace ErpAPI.Service
{
    public class SaleService : ISaleService
    {
        private ISaleRepository _saleRepository;
        public SaleService(ISaleRepository SaleRepository)
        {
            _saleRepository = SaleRepository;
        }

        public Sale CreateSale(Sale Sale)
        {
            Sale newSale = _saleRepository.CreateSale(Sale);
            return newSale;
        }

        public List<Sale> GetSales()
        {
            return _saleRepository.GetSales();
        }
    }
}