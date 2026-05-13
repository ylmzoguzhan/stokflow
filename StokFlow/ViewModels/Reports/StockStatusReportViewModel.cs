namespace StokFlow.ViewModels.Reports;

public class StockStatusReportViewModel
{
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? CategoryName { get; set; }
    public double CurrentStock { get; set; }
}
