namespace StokFlow.ViewModels.Products;

public class UpdateProductRequest
{
    public int? CategoryId { get; set; }
    public string? Name { get; set; }
    public string? ImageSrc { get; set; }
    public double? Salesprice { get; set; }
}
