using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Microsoft.AspNetCore.Mvc;
using StokFlow.Services;

namespace StokFlow.Controllers;

public class ReportController : Controller
{
    private readonly IReportService _reportService;

    public ReportController(IReportService reportService)
    {
        _reportService = reportService;
    }

    public IActionResult CategorySalesReport()
    {
        return View();
    }

    public IActionResult StockStatusReport()
    {
        return View();
    }

    public IActionResult StockMovementReport()
    {
        return View();
    }

    [HttpGet]
    public object GetCategorySalesReport(DateTime? startDate, DateTime? endDate, DataSourceLoadOptions loadOptions)
    {
        return DataSourceLoader.Load(_reportService.GetCategorySalesReport(startDate, endDate), loadOptions);
    }

    [HttpGet]
    public object GetStockStatusReport(DataSourceLoadOptions loadOptions)
    {
        return DataSourceLoader.Load(_reportService.GetStockStatusReport(), loadOptions);
    }

    [HttpGet]
    public object GetStockMovementReport(DataSourceLoadOptions loadOptions)
    {
        return DataSourceLoader.Load(_reportService.GetStockMovementReport(), loadOptions);
    }
}
