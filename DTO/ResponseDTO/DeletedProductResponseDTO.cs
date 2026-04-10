using OnlineMarketplace.Models;

public class DeletedProductResponseDTO
{
    public string Message { get; set; } = string.Empty;
    public Product DeletedProduct { get; set; }
}
