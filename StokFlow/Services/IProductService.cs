using StokFlow.ViewModels.Products;

namespace StokFlow.Services;

public interface IProductService
{
    IQueryable<ProductGridViewModel> GetProducts();
    IQueryable<ProductLookupViewModel> GetProductLookup();
    Task<double?> GetProductPriceAsync(int id);
    Task<ServiceResult> CreateProductAsync(CreateProductRequest request);
    Task<ServiceResult> UpdateProductAsync(int id, string values);
}
