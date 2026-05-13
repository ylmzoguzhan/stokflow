using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StokFlow.Data;
using StokFlow.Models;
using StokFlow.ViewModels.Customers;

namespace StokFlow.Controllers;

public class CustomerController : Controller
{
    private readonly TestContext _context;

    public CustomerController(TestContext context)
    {
        _context = context;
    }

    [HttpGet]
    public object GetCustomers(DataSourceLoadOptions loadOptions)
    {
        var customers = _context.Customers
            .Select(customer => new
            {
                customer.Id,
                customer.Customertitle,
                customer.Customernumber
            });

        return DataSourceLoader.Load(customers, loadOptions);
    }

    [HttpGet]
    public object GetCustomerLookup(DataSourceLoadOptions loadOptions)
    {
        var customers = _context.Customers
            .Select(customer => new CustomerLookupViewModel
            {
                Id = customer.Id,
                DisplayName = customer.Customertitle + " - " + customer.Customernumber
            });

        return DataSourceLoader.Load(customers, loadOptions);
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> CreateCustomer(string values)
    {
        var customer = new Customer();
        JsonConvert.PopulateObject(values, customer);

        if (string.IsNullOrWhiteSpace(customer.Customertitle))
            return BadRequest("Müşteri adı zorunludur.");

        if (string.IsNullOrWhiteSpace(customer.Customernumber))
            return BadRequest("Müşteri numarası zorunludur.");

        customer.Customertitle = customer.Customertitle.Trim();
        customer.Customernumber = customer.Customernumber.Trim();

        var customerExists = _context.Customers
            .Any(existingCustomer => existingCustomer.Customertitle == customer.Customertitle);

        if (customerExists)
            return BadRequest("Aynı müşteri adıyla tekrar kayıt oluşturulamaz.");

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return Ok();
    }
}
