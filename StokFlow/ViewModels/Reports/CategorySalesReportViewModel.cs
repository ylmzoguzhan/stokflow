namespace StokFlow.ViewModels.Reports;

public class CategorySalesReportViewModel
{
    public int CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public double TotalQuantity { get; set; }
    public double TotalAmount { get; set; }
    public double AverageDiscountRate { get; set; }
}
