using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StokFlow.Services;
using StokFlow.ViewModels.Sales;

namespace StokFlow.Controllers;

public class SalesController : Controller
{
    private readonly ISalesService _salesService;

    public SalesController(ISalesService salesService)
    {
        _salesService = salesService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public object GetSales(DataSourceLoadOptions loadOptions)
    {
        return DataSourceLoader.Load(_salesService.GetSales(), loadOptions);
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> CreateSale(string values)
    {
        var request = new CreateSaleRequest();
        JsonConvert.PopulateObject(values, request);

        var result = await _salesService.CreateSaleAsync(request);

        if (!result.Success)
            return BadRequest(result.Message);

        return Ok();
    }
}
