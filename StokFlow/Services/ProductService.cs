
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using StokFlow.Data;
using StokFlow.Models;
using StokFlow.ViewModels.Products;

namespace StokFlow.Services;


public class ProductService : IProductService
{
    private readonly TestContext _context;

    public ProductService(TestContext context)
    {
        _context = context;
    }

    public IQueryable<ProductGridViewModel> GetProducts()
    {
        return _context.Products
            .Select(product => new ProductGridViewModel
            {
                Id = product.Id,
                CategoryId = product.CategoryId,
                CategoryName = product.Category != null ? product.Category.Name : null,
                Name = product.Name,
                ImageSrc = product.ImageSrc,
                Salesprice = product.Salesprice
            });
    }

    public IQueryable<ProductLookupViewModel> GetProductLookup()
    {
        return _context.Products
            .Select(product => new ProductLookupViewModel
            {
                Id = product.Id,
                Name = product.Name
            });
    }

    public async Task<double?> GetProductPriceAsync(int id)
    {
        return await _context.Products
            .Where(product => product.Id == id)
            .Select(product => product.Salesprice)
            .FirstOrDefaultAsync();
    }

    public async Task<ServiceResult> CreateProductAsync(CreateProductRequest request)
    {
        var productName = request.Name?.Trim();
        if (string.IsNullOrWhiteSpace(productName))
            return ServiceResult.Fail("Ürün adı zorunludur.");

        var productExists = await _context.Products
            .AnyAsync(product => product.Name == productName);

        if (productExists)
            return ServiceResult.Fail("Aynı ürün adıyla tekrar kayıt oluşturulamaz.");

        var product = new Product
        {
            CategoryId = request.CategoryId,
            Name = productName,
            ImageSrc = request.ImageSrc,
            Salesprice = request.Salesprice
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateProductAsync(int id, string values)
    {
        var product = await _context.Products.FirstOrDefaultAsync(product => product.Id == id);

        if (product is null)
            return ServiceResult.Fail("Ürün bulunamadı.");

        JsonConvert.PopulateObject(values, product);

        product.Name = product.Name?.Trim();
        if (string.IsNullOrWhiteSpace(product.Name))
            return ServiceResult.Fail("Ürün adı zorunludur.");

        var productExists = await _context.Products
            .AnyAsync(otherProduct => otherProduct.Id != id && otherProduct.Name == product.Name);

        if (productExists)
            return ServiceResult.Fail("Aynı ürün adıyla tekrar kayıt oluşturulamaz.");

        await _context.SaveChangesAsync();

        return ServiceResult.Ok();
    }
}
