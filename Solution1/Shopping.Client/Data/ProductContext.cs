using Shopping.Client.Models;

namespace Shopping.Client.Data
{
    public static class ProductContext
    {
        public static readonly List<Product> products = new List<Product>()
        {
            new Product(){Id=Guid.NewGuid(),Name="IPhone X",Description="128Gb and 8GbRam",ImageFile="iphonex.jpg",Price=950.00M, Category="Smart Phone"},
            new Product(){Id=Guid.NewGuid(),Name="Apple Watch",Description="128Gb and 8GbRam",ImageFile="AppleWatch.jpg",Price=950.00M, Category="Smart Phone"},
            new Product(){Id=Guid.NewGuid(),Name="IPhone 16",Description="128Gb and 8GbRam",ImageFile="Iphone 16.jpg",Price=950.00M, Category="Smart Phone"},
            new Product(){Id=Guid.NewGuid(),Name="IPhone 17",Description="128Gb and 16GbRam",ImageFile="Iphone 17.jpg",Price=950.00M, Category="Smart Phone"},

        };
    }
}
