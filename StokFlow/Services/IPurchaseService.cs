using StokFlow.ViewModels.Purchases;

namespace StokFlow.Services;

public interface IPurchaseService
{
    IQueryable<PurchaseGridViewModel> GetPurchases();
    Task<ServiceResult> CreatePurchaseAsync(CreatePurchaseRequest request);
}
