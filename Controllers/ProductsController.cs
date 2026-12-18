using Microsoft.AspNetCore.Mvc;
using MiniShop.Models;

namespace MiniShop.Controllers;

public class ProductsController : Controller
{
    // GET /Products?search=laptop&category=Laptops
    public IActionResult Index(string? search, string? category)
    {
        IEnumerable<Product> products = ProductRepository.All;

        // Search: only products whose name or description contains the text.
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            products = products.Where(p =>
                p.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.Description.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        // Category filter: only products in the clicked category.
        if (!string.IsNullOrWhiteSpace(category))
        {
            products = products.Where(p =>
                string.Equals(p.Category, category, StringComparison.OrdinalIgnoreCase));
        }

        var model = new ProductListViewModel
        {
            Products = products.ToList(),
            Categories = ProductRepository.Categories,
            Search = search,
            Category = category
        };

        return View(model);
    }

    // GET /Products/Details/3
    public IActionResult Details(int id)
    {
        var product = ProductRepository.Find(id);

        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }
}
