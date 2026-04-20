using Microsoft.AspNetCore.Mvc;
using SupplierApp.Web.Models;
using System.Text;
using System.Text.Json;

namespace SupplierApp.Web.Controllers;

public class SupplierController : Controller
{
    private readonly HttpClient _http;

    public SupplierController(IHttpClientFactory factory)
    {
        _http = factory.CreateClient("SupplierAPI");
    }

    [HttpGet]
    public IActionResult Add() => View(new AddSupplierViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(AddSupplierViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var payload = JsonSerializer.Serialize(new
        {
            code        = model.Code,
            name        = model.Name,
            telephoneNo = model.TelephoneNo
        });

        var response = await _http.PostAsync(
            "api/suppliers",
            new StringContent(payload, Encoding.UTF8, "application/json"));

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = $"Supplier \"{model.Name}\" added successfully.";
            return RedirectToAction(nameof(Add));
        }

        ModelState.AddModelError(string.Empty, "Failed to save supplier. Please try again.");
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? searchTerm)
    {
        var vm = new SearchViewModel { SearchTerm = searchTerm };

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            vm.HasSearched = true;
            var response = await _http.GetAsync($"api/suppliers/search?name={Uri.EscapeDataString(searchTerm)}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var suppliers = JsonSerializer.Deserialize<List<SupplierViewModel>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                vm.Results = suppliers ?? Enumerable.Empty<SupplierViewModel>();
            }
        }

        return View(vm);
    }


    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var response = await _http.GetAsync("api/suppliers");
        if (!response.IsSuccessStatusCode) return View(Enumerable.Empty<SupplierViewModel>());

        var json = await response.Content.ReadAsStringAsync();
        var suppliers = JsonSerializer.Deserialize<List<SupplierViewModel>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return View(suppliers ?? Enumerable.Empty<SupplierViewModel>());
    }
}
