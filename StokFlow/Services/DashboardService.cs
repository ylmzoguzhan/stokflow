using Microsoft.EntityFrameworkCore;
using StokFlow.Data;
using StokFlow.ViewModels.Home;

namespace StokFlow.Services;

public class DashboardService : IDashboardService
{
    private readonly TestContext _context;

    public DashboardService(TestContext context)
    {
        _context = context;
    }

    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);

        var stockByProduct = _context.Products
            .Select(product => new
            {
                product.Id,
                CurrentStock = product.Stocks.Sum(stock => stock.Quantity ?? 0)
            });

        return new DashboardViewModel
        {
            ProductCount = await _context.Products.CountAsync(),
            CustomerCount = await _context.Customers.CountAsync(),
            TodaySalesAmount = await _context.Sales
                .Where(sale => sale.Date >= today && sale.Date < tomorrow)
                .SumAsync(sale => sale.Amount ?? 0),
            TotalStockQuantity = await _context.Stocks.SumAsync(stock => stock.Quantity ?? 0),
            OutOfStockProductCount = await stockByProduct.CountAsync(stock => stock.CurrentStock <= 0),
            LastSales = await _context.Sales
                .OrderByDescending(sale => sale.Date)
                .ThenByDescending(sale => sale.Id)
                .Take(5)
                .Select(sale => new DashboardTransactionViewModel
                {
                    ProductName = sale.Product != null ? sale.Product.Name : null,
                    CustomerName = sale.Customer != null
                        ? sale.Customer.Customertitle + " - " + sale.Customer.Customernumber
                        : null,
                    Quantity = sale.Quantity,
                    Amount = sale.Amount,
                    Date = sale.Date
                })
                .ToListAsync(),
            LastPurchases = await _context.Purchases
                .OrderByDescending(purchase => purchase.Date)
                .ThenByDescending(purchase => purchase.Id)
                .Take(5)
                .Select(purchase => new DashboardTransactionViewModel
                {
                    ProductName = purchase.Product != null ? purchase.Product.Name : null,
                    CustomerName = purchase.Customer != null
                        ? purchase.Customer.Customertitle + " - " + purchase.Customer.Customernumber
                        : null,
                    Quantity = purchase.Quantity,
                    Amount = purchase.Amount,
                    Date = purchase.Date
                })
                .ToListAsync()
        };
    }
}
