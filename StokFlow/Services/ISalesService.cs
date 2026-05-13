using StokFlow.ViewModels.Sales;

namespace StokFlow.Services;

public interface ISalesService
{
    IQueryable<SaleGridViewModel> GetSales();
    Task<ServiceResult> CreateSaleAsync(CreateSaleRequest request);
}
