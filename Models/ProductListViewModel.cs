namespace MiniShop.Models;

/// <summary>
/// Everything the product list page needs: the products to show,
/// the current search / category and the list of categories.
/// </summary>
public class ProductListViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<string> Categories { get; set; } = new();
    public string? Search { get; set; }
    public string? Category { get; set; }

    public bool HasFilters => !string.IsNullOrWhiteSpace(Search) || !string.IsNullOrWhiteSpace(Category);
}
