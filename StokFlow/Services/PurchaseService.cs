using System.Data;
using Microsoft.EntityFrameworkCore;
using StokFlow.Data;
using StokFlow.Models;
using StokFlow.ViewModels.Purchases;

namespace StokFlow.Services;

public class PurchaseService : IPurchaseService
{
    private readonly TestContext _context;

    public PurchaseService(TestContext context)
    {
        _context = context;
    }

    public IQueryable<PurchaseGridViewModel> GetPurchases()
    {
        return _context.Purchases
            .Select(purchase => new PurchaseGridViewModel
            {
                Id = purchase.Id,
                ProductId = purchase.ProductId,
                ProductName = purchase.Product != null ? purchase.Product.Name : null,
                CustomerId = purchase.CustomerId,
                CustomerName = purchase.Customer != null
                    ? purchase.Customer.Customertitle + " - " + purchase.Customer.Customernumber
                    : null,
                Quantity = purchase.Quantity,
                Price = purchase.Price,
                Amount = purchase.Amount,
                Date = purchase.Date
            });
    }

    public async Task<ServiceResult> CreatePurchaseAsync(CreatePurchaseRequest request)
    {
        if (request.ProductId is null)
            return ServiceResult.Fail("Ürün seçimi zorunludur.");

        if (request.CustomerId is null)
            return ServiceResult.Fail("Müşteri seçimi zorunludur.");

        if (request.Quantity is null or <= 0)
            return ServiceResult.Fail("Alım adedi 0'dan büyük olmalıdır.");

        if (request.Price is null or < 0)
            return ServiceResult.Fail("Alış fiyatı 0'dan küçük olamaz.");

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var productExists = await _context.Products
            .AnyAsync(product => product.Id == request.ProductId.Value);

        if (!productExists)
            return ServiceResult.Fail("Seçilen ürün bulunamadı.");

        var customerExists = await _context.Customers
            .AnyAsync(customer => customer.Id == request.CustomerId.Value);

        if (!customerExists)
            return ServiceResult.Fail("Seçilen müşteri bulunamadı.");

        var purchaseDate = request.Date ?? DateTime.Now;
        var amount = Math.Round(request.Quantity.Value * request.Price.Value, 2);

        var purchase = new Purchase
        {
            ProductId = request.ProductId.Value,
            CustomerId = request.CustomerId.Value,
            Quantity = request.Quantity.Value,
            Price = request.Price.Value,
            Amount = amount,
            Date = purchaseDate
        };

        _context.Purchases.Add(purchase);
        _context.Stocks.Add(new Stock
        {
            ProductId = request.ProductId.Value,
            Quantity = request.Quantity.Value,
            Date = purchaseDate
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return ServiceResult.Ok();
    }
}
