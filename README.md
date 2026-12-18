# Mini Shop

A small product catalogue built with **ASP.NET Core MVC** (.NET 8) for the
GDG on Campus CIC Backend Track, Session 6.

The app shows a list of products, a details page for each one, a search box and
a category filter. Products live in memory (no database yet), so the shop always
starts with the same items.

## What it does

- **Product list** (`/Products`): every product as a card with its category,
  name, a short description and its price.
- **Product details** (`/Products/Details/{id}`): the full description of one
  product, reached by clicking its card.
- **Search**: the search box on the list page filters products by name or
  description. Searching does not remove anything: `/Products` on its own still
  shows every product.
- **Category filter**: clicking a category shows only the products in that
  category. "All" goes back to the full list.
- **No results**: when a search or a filter matches nothing, the page says
  "No products found".

## How to run it

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
git clone https://github.com/ziadmedhat-dev/mini-shop.git
cd mini-shop
dotnet run
```

Then open the URL that the console prints (for example
`http://localhost:5000`) and go to `/Products`.

To build without running:

```bash
dotnet build
```

## Project structure

```
mini-shop.csproj                 the project file (.NET 8 web app)
Program.cs                       app start-up: MVC, static files, default route
Models/Product.cs                a product: id, name, category, price, description
Models/ProductRepository.cs      the in-memory product list
Models/ProductListViewModel.cs   what the list page needs (products, filters, categories)
Controllers/ProductsController.cs  Index (list + search + filter) and Details
Views/Products/Index.cshtml      the product list page
Views/Products/Details.cshtml    the product details page
Views/Shared/_Layout.cshtml      the shared page layout
wwwroot/css/site.css             the styles
```

## How search and filtering work

`ProductsController.Index` takes two optional parameters, `search` and
`category`, both read from the query string:

```
/Products?search=laptop
/Products?category=Audio
/Products?search=laptop&category=Laptops
```

Each one narrows the list with a LINQ `Where` over `ProductRepository.All`. The
repository itself is never modified, which is why clearing the search brings
every product back.
