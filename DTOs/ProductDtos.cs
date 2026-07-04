namespace GymBackEnd.DTOs;

public record ProductResponse(
    int Id, string Name, string Description, string Brand,
    decimal Price, decimal? DiscountPrice, int StockQuantity,
    decimal AverageRating, int CategoryId, string CategoryName,
    int SubCategoryId, string SubCategoryName,
    string PrimaryImageUrl, List<string> Images,
    List<string> Videos, DateTime CreatedAt
);

public record ProductListResponse(
    List<ProductResponse> Items,
    int Page, int PageSize, int TotalItems, int TotalPages
);

public record CategoryResponse(int Id, string Name, string Slug, List<SubCategoryResponse> SubCategories);
public record SubCategoryResponse(int Id, string Name);
