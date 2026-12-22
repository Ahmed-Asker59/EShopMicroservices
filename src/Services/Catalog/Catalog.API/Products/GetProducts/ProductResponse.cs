namespace Catalog.API.Products.GetProducts
{
    public sealed class ProductResponse
    {
        public ProductResponse(Guid id, string name, List<string> category, string description, string imageFile, decimal price)
        {
            Id = id;
            Name = name;
            Category = category;
            Description = description;
            ImageFile = imageFile;
            Price = price;
        }

        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public List<string> Category { get; set; } = new();
        public string Description { get; set; } = default!;
        public string ImageFile { get; set; } = default!;
        public decimal Price { get; set; }
    }
}
