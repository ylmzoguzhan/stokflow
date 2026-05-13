namespace StokFlow.ViewModels.Purchases;

public class CreatePurchaseRequest
{
    public int? ProductId { get; set; }
    public int? CustomerId { get; set; }
    public double? Quantity { get; set; }
    public double? Price { get; set; }
    public DateTime? Date { get; set; }
}
