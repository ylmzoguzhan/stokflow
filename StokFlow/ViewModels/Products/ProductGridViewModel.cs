namespace StokFlow.ViewModels.Products;

public class ProductGridViewModel
{
    public int Id { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? Name { get; set; }
    public string? ImageSrc { get; set; }
    public double? Salesprice { get; set; }
}