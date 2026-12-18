namespace MiniShop.Models;

/// <summary>
/// In-memory product list for the lab. No database yet: the shop
/// starts with the same products every time the app runs.
/// </summary>
public static class ProductRepository
{
    private static readonly List<Product> Products = new()
    {
        new Product
        {
            Id = 1,
            Name = "Laptop Pro 14",
            Category = "Laptops",
            Price = 1299.00m,
            Description = "A 14-inch laptop with a fast processor, 16 GB of RAM and a 512 GB SSD. Light enough to carry to lectures all day."
        },
        new Product
        {
            Id = 2,
            Name = "Laptop Air 13",
            Category = "Laptops",
            Price = 999.00m,
            Description = "Thin and quiet laptop for writing code, browsing and taking notes. Around 14 hours of battery."
        },
        new Product
        {
            Id = 3,
            Name = "Gaming Laptop 16",
            Category = "Laptops",
            Price = 1799.00m,
            Description = "16-inch gaming laptop with a dedicated graphics card and a 165 Hz screen, built for games and 3D work."
        },
        new Product
        {
            Id = 4,
            Name = "Wireless Mouse",
            Category = "Accessories",
            Price = 29.50m,
            Description = "Silent wireless mouse that connects over Bluetooth or a USB receiver. Runs for months on one battery."
        },
        new Product
        {
            Id = 5,
            Name = "Mechanical Keyboard",
            Category = "Accessories",
            Price = 89.00m,
            Description = "Tenkeyless mechanical keyboard with blue switches and a detachable USB-C cable."
        },
        new Product
        {
            Id = 6,
            Name = "USB-C Hub 7-in-1",
            Category = "Accessories",
            Price = 45.00m,
            Description = "Adds HDMI, two USB-A ports, SD and microSD readers and pass-through charging to any USB-C laptop."
        },
        new Product
        {
            Id = 7,
            Name = "27-inch Monitor",
            Category = "Monitors",
            Price = 279.00m,
            Description = "27-inch 1440p monitor with an IPS panel, slim bezels and a height-adjustable stand. Good for coding with two windows side by side."
        },
        new Product
        {
            Id = 8,
            Name = "24-inch Monitor",
            Category = "Monitors",
            Price = 149.00m,
            Description = "24-inch 1080p monitor for a second screen at home. HDMI and DisplayPort inputs."
        },
        new Product
        {
            Id = 9,
            Name = "Noise-Cancelling Headphones",
            Category = "Audio",
            Price = 199.00m,
            Description = "Over-ear headphones with active noise cancelling, 30 hours of battery and a microphone for calls."
        },
        new Product
        {
            Id = 10,
            Name = "Desk Speaker",
            Category = "Audio",
            Price = 59.00m,
            Description = "Small Bluetooth speaker for a desk or a shelf. USB-C charging and a 3.5 mm input."
        }
    };

    public static IReadOnlyList<Product> All => Products;

    public static List<string> Categories =>
        Products.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();

    public static Product? Find(int id) => Products.FirstOrDefault(p => p.Id == id);
}
