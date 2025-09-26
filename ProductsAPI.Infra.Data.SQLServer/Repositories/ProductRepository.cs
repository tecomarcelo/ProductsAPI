using ProductsAPI.Domain.Interfaces.Repositories;
using ProductsAPI.Domain.Model;
using ProductsAPI.Infra.Data.SQLServer.Contexts;

namespace ProductsAPI.Infra.Data.SQLServer.Repositories
{
    public class ProductRepository : BaseRepository<Product, Guid>, IProductRepository
    {
        private readonly DataContext? _dataContext;

        public ProductRepository(DataContext? dataContext) : base(dataContext)
        {
            _dataContext = dataContext;
        }
    }
}
