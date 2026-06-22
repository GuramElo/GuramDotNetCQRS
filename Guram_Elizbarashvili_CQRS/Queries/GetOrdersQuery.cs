using MediatR;
using OrderService.Dtos;

namespace OrderService.Queries;

public class GetOrdersQuery : IRequest<List<OrderDto>> { }
