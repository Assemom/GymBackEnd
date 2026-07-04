namespace GymBackEnd.DTOs;

public record AddCartItemRequest(int ProductId, int Quantity);
public record UpdateCartItemRequest(int Quantity);
public record CartItemResponse(int Id, int ProductId, string ProductName, string ProductImage, decimal Price, decimal? DiscountPrice, int Quantity);
public record CartResponse(int Id, List<CartItemResponse> Items, decimal Total);
