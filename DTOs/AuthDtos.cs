namespace GymBackEnd.DTOs;

public record RegisterRequest(string FullName, string Email, string Password);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, UserInfo User);
public record UserInfo(string Id, string Email, string FullName);

public record UpdateProfileRequest(string FullName);
