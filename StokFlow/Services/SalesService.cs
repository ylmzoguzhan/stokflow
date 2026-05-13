using System.Data;
using Microsoft.EntityFrameworkCore;
using StokFlow.Data;
using StokFlow.Models;
using StokFlow.ViewModels.Sales;

namespace StokFlow.Services;

public class SalesService : ISalesService
{
    private readonly TestContext _context;

    public SalesService(TestContext context)
    {
        _context = context;
    }

    public IQueryable<SaleGridViewModel> GetSales()
    {
        return _context.Sales
            .Select(sale => new SaleGridViewModel
            {
                Id = sale.Id,
                ProductId = sale.ProductId,
                ProductName = sale.Product != null ? sale.Product.Name : null,
                CustomerId = sale.CustomerId,
                CustomerName = sale.Customer != null
                    ? sale.Customer.Customertitle + " - " + sale.Customer.Customernumber
                    : null,
                Quantity = sale.Quantity,
                Listprice = sale.Listprice,
                Salesprice = sale.Salesprice,
                Discountrate = sale.Discountrate,
                Amount = sale.Amount,
                Date = sale.Date
            });
    }

    public async Task<ServiceResult> CreateSaleAsync(CreateSaleRequest request)
    {
        if (request.ProductId is null)
            return ServiceResult.Fail("Ürün seçimi zorunludur.");

        if (request.CustomerId is null)
            return ServiceResult.Fail("Müşteri seçimi zorunludur.");

        if (request.Quantity is null or <= 0)
            return ServiceResult.Fail("Satış adedi 0'dan büyük olmalıdır.");

        if (request.Salesprice is null or < 0)
            return ServiceResult.Fail("Satış fiyatı 0'dan küçük olamaz.");

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var product = await _context.Products
            .FirstOrDefaultAsync(product => product.Id == request.ProductId.Value);

        if (product is null)
            return ServiceResult.Fail("Seçilen ürün bulunamadı.");

        var customerExists = await _context.Customers
            .AnyAsync(customer => customer.Id == request.CustomerId.Value);

        if (!customerExists)
            return ServiceResult.Fail("Seçilen müşteri bulunamadı.");

        var currentStock = await _context.Stocks
            .Where(stock => stock.ProductId == request.ProductId.Value)
            .SumAsync(stock => stock.Quantity ?? 0);

        if (currentStock < request.Quantity.Value)
            return ServiceResult.Fail($"Yetersiz stok. Mevcut stok: {currentStock}");

        var listPrice = product.Salesprice ?? 0;
        var salesPrice = request.Salesprice.Value;
        var discountRate = listPrice > 0
            ? Math.Round(((listPrice - salesPrice) / listPrice) * 100, 2)
            : 0;
        var saleDate = request.Date ?? DateTime.Now;

        var sale = new Sale
        {
            ProductId = request.ProductId.Value,
            CustomerId = request.CustomerId.Value,
            Quantity = request.Quantity.Value,
            Listprice = listPrice,
            Salesprice = salesPrice,
            Discountrate = discountRate,
            Amount = Math.Round(request.Quantity.Value * salesPrice, 2),
            Date = saleDate
        };

        _context.Sales.Add(sale);
        _context.Stocks.Add(new Stock
        {
            ProductId = request.ProductId.Value,
            Quantity = -request.Quantity.Value,
            Date = saleDate
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return ServiceResult.Ok();
    }
}
