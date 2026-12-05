using Common.Application.Abstraction;
using Common.Application.DTOs;
using MediatR;
using Products.Application.Products.GetProductsInventoryInfo;
using Products.Application.Products.IncreaseStock;
using Products.Application.Products.ReduceStock;

namespace Products.Application.Services
{
    public sealed class InventoryService : IInventoryService
    {
        private readonly IMediator _mediator;
        public InventoryService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<List<ProductInventorySnapshotDto>> GetProductInventorySnapshotsAsync(List<int> productIds, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(new GetProductInventorySnapshotsQuery { ProductIds = productIds }, cancellationToken).ConfigureAwait(false);

            return response;
        }
        public async Task<bool> IncreaseStockAsync(int productId, short quantity, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(new IncreaseStockCommand { ProductId = productId, Quantity = quantity }, cancellationToken).ConfigureAwait(false);

            return response;
        }
        public async Task<bool> ReduceStockAsync(int productId, short quantity, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(new ReduceStockCommand { ProductId = productId, Quantity = quantity }, cancellationToken).ConfigureAwait(false);

            return response;
        }
    }
}
