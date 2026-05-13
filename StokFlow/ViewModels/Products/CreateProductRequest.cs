namespace StokFlow.ViewModels.Products;

public class CreateProductRequest
{
    public int? CategoryId { get; set; }
    public string? Name { get; set; }
    public string? ImageSrc { get; set; }
    public double? Salesprice { get; set; }
}