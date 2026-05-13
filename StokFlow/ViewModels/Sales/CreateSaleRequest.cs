namespace StokFlow.ViewModels.Sales;

public class CreateSaleRequest
{
    public int? ProductId { get; set; }
    public int? CustomerId { get; set; }
    public double? Quantity { get; set; }
    public double? Salesprice { get; set; }
    public DateTime? Date { get; set; }
}
