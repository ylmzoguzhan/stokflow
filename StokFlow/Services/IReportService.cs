using StokFlow.ViewModels.Reports;

namespace StokFlow.Services;

public interface IReportService
{
    IQueryable<CategorySalesReportViewModel> GetCategorySalesReport(DateTime? startDate, DateTime? endDate);
    IQueryable<StockStatusReportViewModel> GetStockStatusReport();
    IQueryable<StockMovementReportViewModel> GetStockMovementReport();
}
