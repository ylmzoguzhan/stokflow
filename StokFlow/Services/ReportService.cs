using StokFlow.Data;
using StokFlow.ViewModels.Reports;

namespace StokFlow.Services;

public class ReportService : IReportService
{
    private readonly TestContext _context;

    public ReportService(TestContext context)
    {
        _context = context;
    }

    public IQueryable<CategorySalesReportViewModel> GetCategorySalesReport(DateTime? startDate, DateTime? endDate)
    {
        var sales = _context.Sales.AsQueryable();

        if (startDate.HasValue)
        {
            sales = sales.Where(sale => sale.Date >= startDate.Value.Date);
        }

        if (endDate.HasValue)
        {
            var exclusiveEndDate = endDate.Value.Date.AddDays(1);
            sales = sales.Where(sale => sale.Date < exclusiveEndDate);
        }

        return sales
            .GroupBy(sale => new
            {
                CategoryId = sale.Product != null && sale.Product.CategoryId.HasValue
                    ? sale.Product.CategoryId.Value
                    : 0,
                CategoryName = sale.Product != null && sale.Product.Category != null
                    ? sale.Product.Category.Name
                    : "Kategorisiz"
            })
            .Select(group => new CategorySalesReportViewModel
            {
                CategoryId = group.Key.CategoryId,
                CategoryName = group.Key.CategoryName,
                TotalQuantity = group.Sum(sale => sale.Quantity ?? 0),
                TotalAmount = group.Sum(sale => sale.Amount ?? 0),
                AverageDiscountRate = group.Average(sale => sale.Discountrate ?? 0)
            })
            .OrderByDescending(report => report.TotalQuantity);
    }

    public IQueryable<StockStatusReportViewModel> GetStockStatusReport()
    {
        return _context.Products
            .Select(product => new StockStatusReportViewModel
            {
                ProductId = product.Id,
                ProductName = product.Name,
                CategoryName = product.Category != null ? product.Category.Name : null,
                CurrentStock = product.Stocks.Sum(stock => stock.Quantity ?? 0)
            })
            .OrderBy(report => report.ProductName);
    }

    public IQueryable<StockMovementReportViewModel> GetStockMovementReport()
    {
        return _context.Stocks
            .Select(stock => new StockMovementReportViewModel
            {
                Id = stock.Id,
                ProductId = stock.ProductId,
                ProductName = stock.Product != null ? stock.Product.Name : null,
                Quantity = stock.Quantity,
                Date = stock.Date
            })
            .OrderByDescending(report => report.Date)
            .ThenByDescending(report => report.Id);
    }
}
