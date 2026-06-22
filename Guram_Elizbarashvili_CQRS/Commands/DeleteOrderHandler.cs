using MediatR;
using OrderService.Repositories;

namespace OrderService.Commands;

public class DeleteOrderHandler : IRequestHandler<DeleteOrderCommand, bool>
{
    private readonly IOrderRepository _repository;

    public DeleteOrderHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _repository.GetByIdAsync(request.Id);

        if (order == null)
            return false;

        await _repository.DeleteAsync(order);
        await _repository.SaveChangesAsync();

        return true;
    }
}
