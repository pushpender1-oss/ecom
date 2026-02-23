using System.Numerics;
using System.Xml.Linq;
using static System.Reflection.Metadata.BlobBuilder;

OrderBy ThenBy difer
    var products = new[]
{
    new { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1000 },
    new { Id = 2, Name = "Phone", Category = "Electronics", Price = 500 },
    new { Id = 3, Name = "Shoes", Category = "Fashion", Price = 100 },
    new { Id = 4, Name = "T-Shirt", Category = "Fashion", Price = 50 },
    new { Id = 5, Name = "Book", Category = "Books", Price = 20 }
};

var sorted = products
    .OrderBy(p => p.Category)   // Primary sort: Category
    .ThenBy(p => p.Price);      // Secondary sort: Price
Books - Book - 20
Electronics - Phone - 500
Electronics - Laptop - 1000
Fashion - T - Shirt - 50
Fashion - Shoes - 100
var reversed = products.Reverse();
foreach (var p in reversed) Console.WriteLine(p.Name);
Book
T-Shirt
Shoes
Phone
Laptop
First, FirstOrDefault, Single, ElementAt
var products = new[]
{
    new { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1000 },
    new { Id = 2, Name = "Phone", Category = "Electronics", Price = 500 },
    new { Id = 3, Name = "Shoes", Category = "Fashion", Price = 100 },
    new { Id = 4, Name = "T-Shirt", Category = "Fashion", Price = 50 },
    new { Id = 5, Name = "Book", Category = "Books", Price = 20 }
};
Console.WriteLine(products.First().Name);
Laptop
FirstOrDefault
var cheap = products.FirstOrDefault(p => p.Price < 30);
Console.WriteLine(cheap?.Name ?? "No product found");
Book
    Single
Console.WriteLine(products.Single(p => p.Id == 2).Name);
Phone

    ElementAt
    Console.WriteLine(products.ElementAt(3).Name);
T - Shirt
Distinct
    var categories = products.Select(p => p.Category).Distinct();
Console.WriteLine("Distinct Categories: " + string.Join(", ", categories));
Distinct Categories: Electronics, Fashion, Books
    Quantifiers (Any, All, Contains)
    var products = new[]
{ Quantifiers
    new { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1000 },
    new { Id = 2, Name = "Phone", Category = "Electronics", Price = 500 },
    new { Id = 3, Name = "Shoes", Category = "Fashion", Price = 100 },
    new { Id = 4, Name = "T-Shirt", Category = "Fashion", Price = 50 },
    new { Id = 5, Name = "Book", Category = "Books", Price = 20 }
};
Console.WriteLine(products.Any(p => p.Price > 900));   // True → At least one product > 900
Console.WriteLine(products.All(p => p.Price > 10));    // True → All products > 10
Console.WriteLine(products.Select(p => p.Name).Contains("Book")); // True → "Book" exists
Element Operators
    Console.WriteLine(products.First().Name);                     // Laptop (first element)
Console.WriteLine(products.FirstOrDefault(p => p.Price < 30)?.Name ?? "Not Found"); // Book
Console.WriteLine(products.Single(p => p.Id == 2).Name);      // Phone (only one with Id=2)
Console.WriteLine(products.ElementAt(3).Name);                // T-Shirt (index 3)

