using EComPay.Domain.Aggregates;
using EComPay.Domain.Abstractions;
using EComPay.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EComPay.Infrastructure.DataAccess;

public  class OrderRepository : IOrderRepository
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<OrderRepository> _log;

    public OrderRepository(ApplicationDbContext db, ILogger<OrderRepository> log)
    {
        _db = db;
        _log = log;
    }

    public async Task<Order> CreateAsync(Order order, CancellationToken cancellationToken = default)
    {
        _log.LogInformation("Creating order {OrderId}", order.Id);

        await _db.Orders.AddAsync(order, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);

        return order;
    }

    public async Task<Order?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        _log.LogInformation("Loading order {OrderId}", id);

        return await _db.Orders
            .AsNoTracking()
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        _log.LogInformation("Updating order {OrderId}", order.Id);

        _db.Entry(order).State = EntityState.Modified;
        await _db.SaveChangesAsync(cancellationToken);
    }
}
