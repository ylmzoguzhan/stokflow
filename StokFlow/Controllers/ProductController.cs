using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StokFlow.Services;
using StokFlow.ViewModels.Products;

namespace StokFlow.Controllers;

public class ProductController : Controller
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public object GetProducts(DataSourceLoadOptions loadOptions)
    {
        return DataSourceLoader.Load(_productService.GetProducts(), loadOptions);
    }

    [HttpGet]
    public object GetProductLookup(DataSourceLoadOptions loadOptions)
    {
        return DataSourceLoader.Load(_productService.GetProductLookup(), loadOptions);
    }

    [HttpGet]
    public async Task<IActionResult> GetProductPrice(int id)
    {
        var price = await _productService.GetProductPriceAsync(id);
        return Json(price);
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> CreateProduct(string values)
    {
        var request = new CreateProductRequest();
        JsonConvert.PopulateObject(values, request);

        if (!TryValidateModel(request))
            return BadRequest(ModelState);

        var result = await _productService.CreateProductAsync(request);

        if (!result.Success)
            return BadRequest(result.Message);

        return Ok();
    }

    [HttpPut]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> UpdateProduct(int key, string values)
    {
        var result = await _productService.UpdateProductAsync(key, values);

        if (!result.Success)
            return BadRequest(result.Message);

        return Ok();
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> UploadImage(List<IFormFile> files)
    {
        var imageFile = files.FirstOrDefault();

        if (imageFile is null || imageFile.Length == 0)
            return BadRequest("Dosya bulunamadı.");

        var extension = Path.GetExtension(imageFile.FileName);
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

        if (!allowedExtensions.Contains(extension.ToLowerInvariant()))
            return BadRequest("Sadece jpg, png ve webp dosyaları yüklenebilir.");

        var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");
        Directory.CreateDirectory(folderPath);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(folderPath, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await imageFile.CopyToAsync(stream);

        return Content($"images/products/{fileName}");
    }
}
