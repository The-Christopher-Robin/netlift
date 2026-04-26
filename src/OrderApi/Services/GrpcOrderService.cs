using Grpc.Core;
using OrderApi.Protos;

namespace OrderApi.Services;

public class GrpcOrderService : OrderGrpc.OrderGrpcBase
{
    private readonly IOrderRepository _repository;

    public GrpcOrderService(IOrderRepository repository) => _repository = repository;

    public override Task<OrderReply> GetOrder(GetOrderRequest request, ServerCallContext context)
    {
        var order = _repository.GetById(request.Id);
        if (order is null)
            throw new RpcException(new Status(StatusCode.NotFound, $"Order {request.Id} not found"));

        return Task.FromResult(MapToReply(order));
    }

    public override Task<OrderListReply> ListOrders(ListOrdersRequest request, ServerCallContext context)
    {
        var orders = _repository.GetAll();
        if (!string.IsNullOrEmpty(request.CustomerId))
            orders = orders.Where(o => o.CustomerId == request.CustomerId);

        var reply = new OrderListReply();
        foreach (var o in orders)
            reply.Orders.Add(MapToReply(o));

        return Task.FromResult(reply);
    }

    private static OrderReply MapToReply(Models.Order order)
    {
        var reply = new OrderReply
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            TotalAmount = (double)order.TotalAmount,
            Status = order.Status,
            CreatedAt = order.CreatedAt.ToString("O")
        };
        foreach (var item in order.Items)
        {
            reply.Items.Add(new OrderItemReply
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = (double)item.UnitPrice
            });
        }
        return reply;
    }
}
