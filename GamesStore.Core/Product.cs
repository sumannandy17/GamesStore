namespace GamesStore.Core
{
    public class Product : BaseEntity
    {
        public required string ProductName { get; set; }
        public required string Description { get; set; }
        public decimal Price { get; set; }
        public required string PictureUrl { get; set; }
        public required string Genre { get; set; }
        public required string Brand { get; set; }
        public int QuantityInStock { get; set; }
    }
}
