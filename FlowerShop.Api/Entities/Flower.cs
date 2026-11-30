namespace FlowerShop.Api.Entities
{
    public class Flower
    {
        public int Id {  get; set; }
        public required string Name { get; set; }
        public required string Type { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
    }
}
