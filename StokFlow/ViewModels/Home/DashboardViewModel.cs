namespace StokFlow.ViewModels.Home;

public class DashboardViewModel
{
    public int ProductCount { get; set; }
    public int CustomerCount { get; set; }
    public double TodaySalesAmount { get; set; }
    public double TotalStockQuantity { get; set; }
    public int OutOfStockProductCount { get; set; }
    public List<DashboardTransactionViewModel> LastSales { get; set; } = new();
    public List<DashboardTransactionViewModel> LastPurchases { get; set; } = new();
}
