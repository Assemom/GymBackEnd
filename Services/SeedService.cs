using GymBackEnd.Data;
using GymBackEnd.Models;
using Microsoft.EntityFrameworkCore;

namespace GymBackEnd.Services;

public static class SeedService
{
    public static async Task Seed(AppDbContext db)
    {
        if (await db.Categories.AnyAsync()) return;

        var equipment = new Category { Name = "Equipment", Slug = "equipment" };
        var supplements = new Category { Name = "Supplements", Slug = "supplements" };

        var dumbbells = new SubCategory { Name = "Dumbbells", Category = equipment };
        var barbells = new SubCategory { Name = "Barbells & Plates", Category = equipment };
        var machines = new SubCategory { Name = "Machines", Category = equipment };
        var protein = new SubCategory { Name = "Protein Powders", Category = supplements };
        var vitamins = new SubCategory { Name = "Vitamins & Minerals", Category = supplements };
        var preworkout = new SubCategory { Name = "Pre-Workout", Category = supplements };

        var products = new List<Product>
        {
            new() { Name = "Pro Hex Dumbbell Set 5-25kg", Description = "Premium hexagonal rubber dumbbell set with ergonomic handles. Perfect for home and commercial gyms. Set includes pairs from 5kg to 25kg.", Brand = "GymFit Pro", Price = 599.99m, DiscountPrice = 499.99m, StockQuantity = 15, AverageRating = 4.8m, Category = equipment, SubCategory = dumbbells, IsActive = true },
            new() { Name = "Olympic Barbell 20kg", Description = "Professional 20kg Olympic barbell with 210,000 PSI tensile strength. Knurled grip with center knurl for squats. 2-inch sleeve diameter.", Brand = "GymFit Pro", Price = 249.99m, StockQuantity = 20, AverageRating = 4.7m, Category = equipment, SubCategory = barbells, IsActive = true },
            new() { Name = "Bumper Plate Set 100kg", Description = "Complete 100kg bumper plate set in 10kg, 15kg, 20kg, and 25kg pairs. Virgin rubber, low bounce, color-coded.", Brand = "IronCore", Price = 449.99m, DiscountPrice = 399.99m, StockQuantity = 10, AverageRating = 4.6m, Category = equipment, SubCategory = barbells, IsActive = true },
            new() { Name = "Power Rack Pro X500", Description = "Heavy-duty power rack with 1000kg load capacity. Includes pull-up bar, J-hooks, safeties, and plate storage. 2x3 11-gauge steel.", Brand = "GymFit Pro", Price = 1299.99m, StockQuantity = 5, AverageRating = 4.9m, Category = equipment, SubCategory = machines, IsActive = true },
            new() { Name = "Adjustable Bench 9000", Description = "Fully adjustable weight bench from -15° decline to 90° upright. 600kg capacity, thick padding, foldable for storage.", Brand = "IronCore", Price = 349.99m, DiscountPrice = 299.99m, StockQuantity = 12, AverageRating = 4.5m, Category = equipment, SubCategory = machines, IsActive = true },
            new() { Name = "Whey Isolate 2.27kg", Description = "Premium whey protein isolate with 27g protein per serving. Zero sugar, lactose-free, mixable in 3 seconds. Chocolate flavor.", Brand = "FuelPro", Price = 79.99m, DiscountPrice = 64.99m, StockQuantity = 50, AverageRating = 4.7m, Category = supplements, SubCategory = protein, IsActive = true },
            new() { Name = "Mass Gainer 5kg", Description = "High-calorie mass gainer with 1250 calories and 60g protein per serving. Perfect for hard gainers and bulking phases.", Brand = "MassFuel", Price = 89.99m, StockQuantity = 30, AverageRating = 4.3m, Category = supplements, SubCategory = protein, IsActive = true },
            new() { Name = "Omega-3 Fish Oil 120 Caps", Description = "Triple-strength fish oil with 1000mg EPA and 500mg DHA per serving. Molecularly distilled, mercury-free.", Brand = "FuelPro", Price = 29.99m, StockQuantity = 100, AverageRating = 4.4m, Category = supplements, SubCategory = vitamins, IsActive = true },
            new() { Name = "Magnesium Citrate 90 Tabs", Description = "Highly absorbable magnesium citrate for muscle recovery and sleep support. 200mg per tablet, vegan friendly.", Brand = "NutriPure", Price = 19.99m, DiscountPrice = 14.99m, StockQuantity = 80, AverageRating = 4.2m, Category = supplements, SubCategory = vitamins, IsActive = true },
            new() { Name = "Pre-Workout Inferno 300g", Description = "Explosive pre-workout with 300mg caffeine, beta-alanine, citrulline malate, and L-theanine for focus without jitters. Green apple flavor.", Brand = "FuelPro", Price = 44.99m, StockQuantity = 40, AverageRating = 4.6m, Category = supplements, SubCategory = preworkout, IsActive = true },
            new() { Name = "Kettlebells Cast Iron Set", Description = "Set of 4 cast iron kettlebells (8, 12, 16, 20kg) with flat base and wide handle. Powder-coated finish for durability.", Brand = "IronCore", Price = 199.99m, DiscountPrice = 169.99m, StockQuantity = 18, AverageRating = 4.5m, Category = equipment, SubCategory = dumbbells, IsActive = true },
            new() { Name = "Lat Pulldown Machine", Description = "Plate-loaded lat pulldown with adjustable thigh pads, ergonomic handle grips, and smooth linear bearing movement.", Brand = "GymFit Pro", Price = 899.99m, StockQuantity = 4, AverageRating = 4.8m, Category = equipment, SubCategory = machines, IsActive = true },
            new() { Name = "BCAA 2:1:1 400g", Description = "Branch chain amino acids in optimal 2:1:1 ratio. 10g per serving, mixable, zero sugar. Promotes muscle recovery.", Brand = "NutriPure", Price = 34.99m, StockQuantity = 60, AverageRating = 4.1m, Category = supplements, SubCategory = protein, IsActive = true },
            new() { Name = "Vitamin D3 5000 IU", Description = "High-potency vitamin D3 for immune support and bone health. 5000 IU per softgel, 120 capsules per bottle.", Brand = "NutriPure", Price = 16.99m, StockQuantity = 120, AverageRating = 4.3m, Category = supplements, SubCategory = vitamins, IsActive = true },
            new() { Name = "Creatine Monohydrate 500g", Description = "Pure micronized creatine monohydrate. 5g per serving, unflavored, dissolves instantly. German manufactured.", Brand = "FuelPro", Price = 29.99m, DiscountPrice = 24.99m, StockQuantity = 70, AverageRating = 4.9m, Category = supplements, SubCategory = preworkout, IsActive = true },
        };

        var images = new List<ProductImage>();
        var rng = new Random();
        foreach (var product in products)
        {
            images.Add(new ProductImage { Product = product, Url = $"https://placehold.co/600x600/151816/D6FF3F?text={Uri.EscapeDataString(product.Name.Split(' ')[0])}", IsPrimary = true });
            images.Add(new ProductImage { Product = product, Url = $"https://placehold.co/600x600/0B0D0C/F4F5F0?text={Uri.EscapeDataString(product.Name.Split(' ')[0])}+View+2", IsPrimary = false });
        }

        db.Categories.AddRange(equipment, supplements);
        db.SubCategories.AddRange(dumbbells, barbells, machines, protein, vitamins, preworkout);
        db.Products.AddRange(products);
        db.ProductImages.AddRange(images);

        await db.SaveChangesAsync();
    }
}
