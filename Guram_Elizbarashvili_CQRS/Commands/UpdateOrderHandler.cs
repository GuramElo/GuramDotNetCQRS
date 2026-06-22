using MediatR;
using OrderService.Repositories;

namespace OrderService.Commands;

public class UpdateOrderHandler : IRequestHandler<UpdateOrderCommand, bool>
{
    private readonly IOrderRepository _repository;

    public UpdateOrderHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _repository.GetByIdAsync(request.Id);

        if (order == null)
            return false;

        order.CustomerId = request.CustomerId;
        order.Product = request.Product;
        order.Quantity = request.Quantity;
        order.Price = request.Price;

        await _repository.UpdateAsync(order);
        await _repository.SaveChangesAsync();

        return true;
    }
}
