using ProductsAPI.Domain.Model;

namespace ProductsAPI.Domain.Interfaces.Repositories
{
    public interface IProductRepository : IBaseRepository<Product, Guid>
    {

    }
}
