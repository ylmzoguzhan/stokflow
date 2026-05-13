using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StokFlow.Data;
using StokFlow.Models;

namespace StokFlow.Controllers;

public class CategoryController : Controller
{
    private readonly TestContext _context;
    public CategoryController(TestContext context)
    {
        _context = context;
    }
    [HttpGet]
    public object GetCategories(DataSourceLoadOptions loadOptions)
    {
        var categories = _context.Categories
            .Select(category => new
            {
                category.Id,
                category.Name
            });

        return DataSourceLoader.Load(categories, loadOptions);
    }

    [HttpGet]
    public object GetCategoryLookup(DataSourceLoadOptions loadOptions)
    {
        var categories = _context.Categories
            .Select(category => new
            {
                category.Id,
                category.Name
            });

        return DataSourceLoader.Load(categories, loadOptions);
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> CreateCategory(string values)
    {
        var category = new Category();
        JsonConvert.PopulateObject(values, category);

        if (string.IsNullOrWhiteSpace(category.Name))
            return BadRequest("Kategori adı zorunludur.");

        category.Name = category.Name.Trim();

        var categoryExists = _context.Categories
            .Any(existingCategory => existingCategory.Name == category.Name);

        if (categoryExists)
            return BadRequest("Aynı kategori adıyla tekrar kayıt oluşturulamaz.");

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return Ok();
    }
}
