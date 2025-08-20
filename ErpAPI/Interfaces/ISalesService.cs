using ErpAPI.Entities;

namespace ErpAPI.Interfaces
{
	public interface ISalesService
	{
		public Sales CreateSales(Sales sales);
		public List<Sales> GetSales();s
	}
}
