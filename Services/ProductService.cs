using ProvaPub.Models;
using ProvaPub.Repository;

namespace ProvaPub.Services
{
    public class ProductService
    {
        TestDbContext _ctx;

        public ProductService(TestDbContext ctx)
        {
            _ctx = ctx;
        }

        public ProductList ListProducts(int page)
        {
            const int pageSize = 10;

            if (page < 1) page = 1;

            var totalCount = _ctx.Products.Count();

            var products = _ctx.Products
                .OrderBy(p => p.Id) 
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            bool hasNext = (page * pageSize) < totalCount;

            return new ProductList()
            {
                Products = products,
                TotalCount = totalCount,
                HasNext = hasNext
            };
        }
    }
}