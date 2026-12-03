namespace Catalog.API.Errors
{
    public static class ProductErrors
    {
        public static Error ProductNotFound = new Error("Product.NotFound", "Couldn't find product");
    }
}
