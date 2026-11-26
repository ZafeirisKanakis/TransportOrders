namespace TransportOrders.Api.Models;

public enum OrderStatus { Created, Assigned, InProgress, Done, Cancelled }

public class TransportOrder
{
    public int Id { get; set; }
    public string LoadId { get; set; } = "";
    public string FromLocation { get; set; } = "";
    public string ToLocation { get; set; } = "";
    public OrderStatus Status { get; set; } = OrderStatus.Created;
    public string? RobotId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public uint Version { get; set; }   // concurrency token (PostgreSQL xmin)
}

public record CreateOrderRequest(string LoadId, string FromLocation, string ToLocation);