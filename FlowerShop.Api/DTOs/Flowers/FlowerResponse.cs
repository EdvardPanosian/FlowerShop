namespace FlowerShop.Api.DTOs.Flowers
{
    public class FlowerResponse
    {
        public int Id { get; set; }
        public required string Name {  get; init; }
        public required string Type { get; init; }
        public decimal Price { get; init; }
        public string? Description { get; init; }
    }
}
