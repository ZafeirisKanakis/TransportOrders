namespace TransportOrders.Api.Models;

public static class OrderTransitions
{
    private static readonly Dictionary<OrderStatus, OrderStatus[]> Allowed = new()
    {
        [OrderStatus.Created]    = new[] { OrderStatus.Assigned, OrderStatus.Cancelled },
        [OrderStatus.Assigned]   = new[] { OrderStatus.InProgress, OrderStatus.Cancelled },
        [OrderStatus.InProgress] = new[] { OrderStatus.Done },
        [OrderStatus.Done]       = Array.Empty<OrderStatus>(),
        [OrderStatus.Cancelled]  = Array.Empty<OrderStatus>(),
    };

    public static bool CanMove(OrderStatus from, OrderStatus to) => Allowed[from].Contains(to);
}

public record AssignRequest(string RobotId);