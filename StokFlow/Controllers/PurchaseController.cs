using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StokFlow.Services;
using StokFlow.ViewModels.Purchases;

namespace StokFlow.Controllers;

public class PurchaseController : Controller
{
    private readonly IPurchaseService _purchaseService;

    public PurchaseController(IPurchaseService purchaseService)
    {
        _purchaseService = purchaseService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public object GetPurchases(DataSourceLoadOptions loadOptions)
    {
        return DataSourceLoader.Load(_purchaseService.GetPurchases(), loadOptions);
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> CreatePurchase(string values)
    {
        var request = new CreatePurchaseRequest();
        JsonConvert.PopulateObject(values, request);

        var result = await _purchaseService.CreatePurchaseAsync(request);

        if (!result.Success)
            return BadRequest(result.Message);

        return Ok();
    }
}
