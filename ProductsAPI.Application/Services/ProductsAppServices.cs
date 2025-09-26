using MediatR;
using ProductsAPI.Application.Interfaces.Services;
using ProductsAPI.Application.Interfaces.Stores;
using ProductsAPI.Application.Models.Commands;
using ProductsAPI.Application.Models.Queries;

namespace ProductsAPI.Application.Services
{
    /// <summary>
    /// Implementação dos serviços da aplicação
    /// </summary>
    public class ProductsAppServices : IProductsAppService
    {
        private readonly IMediator? _mediator;
        private readonly IProductStore? _productStore; //adicionado para fazer as consultas no Store

        public ProductsAppServices(IMediator? mediator, IProductStore? productStore)
        {
            _mediator = mediator;
            _productStore = productStore;
        }

        public async Task<ProductsDTO> Create(ProductsCreateCommand command)
        {
            return await _mediator.Send(command);
        }

        public async Task<ProductsDTO> Delete(ProductsDeleteCommand command)
        {
            return await _mediator.Send(command);
        }

        public async Task<ProductsDTO> Update(ProductsUpdateCommand command)
        {
            return await _mediator.Send(command);
        }

        List<ProductsDTO> IProductsAppService.GetAll()
        {
            return _productStore?.GetAll();
        }

        ProductsDTO IProductsAppService.GetById(Guid id)
        {
            return _productStore?.GetById(id);
        }
    }
}
