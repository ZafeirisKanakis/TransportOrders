using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransportOrders.Api.Data;
using TransportOrders.Api.Models;

namespace TransportOrders.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;

    public OrdersController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<TransportOrder>>> GetAll() =>
        await _db.TransportOrders.OrderBy(o => o.Id).ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TransportOrder>> Get(int id)
    {
        var order = await _db.TransportOrders.FindAsync(id);
        return order is null ? NotFound() : order;
    }

    [HttpPost]
    public async Task<ActionResult<TransportOrder>> Create(CreateOrderRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.LoadId) ||
            string.IsNullOrWhiteSpace(req.FromLocation) ||
            string.IsNullOrWhiteSpace(req.ToLocation))
            return BadRequest("LoadId, FromLocation and ToLocation are required.");

        if (req.FromLocation == req.ToLocation)
            return BadRequest("FromLocation and ToLocation must be different.");

        var order = new TransportOrder
        {
            LoadId = req.LoadId,
            FromLocation = req.FromLocation,
            ToLocation = req.ToLocation
        };

        _db.TransportOrders.Add(order);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
    }
    [HttpPost("{id:int}/assign")]
    public async Task<ActionResult<TransportOrder>> Assign(int id, AssignRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.RobotId))
            return BadRequest("RobotId is required.");

        return await ChangeStatus(id, OrderStatus.Assigned, o => o.RobotId = req.RobotId);
    }

    [HttpPost("{id:int}/start")]
    public Task<ActionResult<TransportOrder>> Start(int id) =>
        ChangeStatus(id, OrderStatus.InProgress);

    [HttpPost("{id:int}/complete")]
    public Task<ActionResult<TransportOrder>> Complete(int id) =>
        ChangeStatus(id, OrderStatus.Done);

    [HttpPost("{id:int}/cancel")]
    public Task<ActionResult<TransportOrder>> Cancel(int id) =>
        ChangeStatus(id, OrderStatus.Cancelled);

    // One place for the logic shared by all transitions
    private async Task<ActionResult<TransportOrder>> ChangeStatus(
        int id, OrderStatus to, Action<TransportOrder>? apply = null)
    {
        var order = await _db.TransportOrders.FindAsync(id);
        if (order is null) return NotFound();

        

        if (!OrderTransitions.CanMove(order.Status, to))
            return Conflict($"Cannot move order {id} from {order.Status} to {to}.");

        apply?.Invoke(order);
        order.Status = to;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict($"Order {id} was changed by another request. Reload and try again.");
        }

        return order;
    }
}