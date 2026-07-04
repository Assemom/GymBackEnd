namespace GymBackEnd.Models;

public class ProductVideo
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string YouTubeUrlOrId { get; set; } = string.Empty;
    public Product Product { get; set; } = null!;
}
