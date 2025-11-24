
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace BlazingPizza;

public class EfRepository : IRepository
{
	private readonly PizzaStoreContext _Context;
	private readonly IHttpContextAccessor _httpContextAccessor;

	public EfRepository(PizzaStoreContext context, IHttpContextAccessor httpContextAccessor)
	{
		_Context = context;
		_httpContextAccessor = httpContextAccessor;
	}

	public async Task<List<OrderWithStatus>> GetOrdersAsync()
	{
		var orders = await _Context.Orders
						.Include(o => o.DeliveryLocation)
						.Include(o => o.Pizzas).ThenInclude(p => p.Special)
						.Include(o => o.Pizzas).ThenInclude(p => p.Toppings).ThenInclude(t => t.Topping)
						.OrderByDescending(o => o.CreatedTime)
						.ToListAsync();

		return orders.Select(o => OrderWithStatus.FromOrder(o)).ToList();
	}

	public async Task<List<OrderWithStatus>> GetOrdersAsync(string userId)
	{
		
		var orders = await _Context.Orders
						.Where(o => o.UserId == userId)
						.Include(o => o.DeliveryLocation)
						.Include(o => o.Pizzas).ThenInclude(p => p.Special)
						.Include(o => o.Pizzas).ThenInclude(p => p.Toppings).ThenInclude(t => t.Topping)
						.OrderByDescending(o => o.CreatedTime)
						.ToListAsync();

		return orders.Select(o => OrderWithStatus.FromOrder(o)).ToList();

	}

	public async Task<OrderWithStatus> GetOrderWithStatus(int orderId)
	{

		//await Task.Delay(5000);

		var order = await _Context.Orders
						.Where(o => o.OrderId == orderId)
						.Include(o => o.DeliveryLocation)
						.Include(o => o.Pizzas).ThenInclude(p => p.Special)
						.Include(o => o.Pizzas).ThenInclude(p => p.Toppings).ThenInclude(t => t.Topping)
						.SingleOrDefaultAsync();

		if (order is null) throw new ArgumentNullException(nameof(order));

		return OrderWithStatus.FromOrder(order);

	}

	public async Task<OrderWithStatus> GetOrderWithStatus(int orderId, string userId)
	{
		var order = await _Context.Orders
						.Where(o => o.OrderId == orderId && o.UserId == userId)
						.Include(o => o.DeliveryLocation)
						.Include(o => o.Pizzas).ThenInclude(p => p.Special)
						.Include(o => o.Pizzas).ThenInclude(p => p.Toppings).ThenInclude(t => t.Topping)
						.SingleOrDefaultAsync();

		if (order is null) throw new ArgumentNullException(nameof(order));

		return OrderWithStatus.FromOrder(order);
	}

	public async Task<List<PizzaSpecial>> GetSpecials()
	{
		return await _Context.Specials.ToListAsync();
	}

	public async Task<List<Topping>> GetToppings()
	{
		return await _Context.Toppings.OrderBy(t => t.Name).ToListAsync();
	}

	public async Task<int> PlaceOrder(Order order)
	{
		order.CreatedTime = DateTime.Now;
		order.DeliveryLocation ??= new LatLong(51.5001, -0.1239);
		order.UserId = GetUserId();

		// Normalize references
		foreach (var pizza in order.Pizzas)
		{
			pizza.SpecialId = pizza.Special?.Id ?? 0;
			pizza.Special = null;

			foreach (var topping in pizza.Toppings)
			{
				topping.ToppingId = topping.Topping?.Id ?? 0;
				topping.Topping = null;
			}
		}

		_Context.Orders.Attach(order);
		await _Context.SaveChangesAsync();

		return order.OrderId;
	}

	public async Task SubscribeToNotifications(NotificationSubscription subscription)
	{
		var userId = GetUserId();
		if (userId is null)
		{
			return;
		}

		// Only keep one subscription per user
		var oldSubscriptions = _Context.NotificationSubscriptions.Where(e => e.UserId == userId);
		_Context.NotificationSubscriptions.RemoveRange(oldSubscriptions);

		subscription.UserId = userId;
		_Context.NotificationSubscriptions.Attach(subscription);

		await _Context.SaveChangesAsync();
	}

	private string? GetUserId() => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
}
