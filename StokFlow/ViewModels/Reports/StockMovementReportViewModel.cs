namespace StokFlow.ViewModels.Reports;

public class StockMovementReportViewModel
{
    public int Id { get; set; }
    public int? ProductId { get; set; }
    public string? ProductName { get; set; }
    public double? Quantity { get; set; }
    public DateTime? Date { get; set; }
}
