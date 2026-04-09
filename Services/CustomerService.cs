using Microsoft.EntityFrameworkCore;
using ProvaPub.Models;
using ProvaPub.Repository;
using ProvaPub.Services.Abstractions;

namespace ProvaPub.Services
{
    public class CustomerService
    {
        private readonly TestDbContext _ctx;
        private readonly IDateTimeProvider _dateTime;

        // 🔥 Construtor principal (usado pelo DI)
        public CustomerService(TestDbContext ctx, IDateTimeProvider dateTime)
        {
            _ctx = ctx;
            _dateTime = dateTime;
        }

        // 🔥 Construtor de compatibilidade (não quebra Parte2)
        public CustomerService(TestDbContext ctx)
            : this(ctx, new DateTimeProvider())
        {
        }

        public CustomerList ListCustomers(int page)
        {
            
            const int pageSize = 10;

            if (page < 1) page = 1;

            var totalCount = _ctx.Customers.Count();

            var customers = _ctx.Customers
                .OrderBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            bool hasNext = (page * pageSize) < totalCount;

            return new CustomerList()
            {
                Customers = customers,
                TotalCount = totalCount,
                HasNext = hasNext
            };
        }

        public async Task<bool> CanPurchase(int customerId, decimal purchaseValue)
        {
            if (customerId <= 0)
                throw new ArgumentOutOfRangeException(nameof(customerId));

            if (purchaseValue <= 0)
                throw new ArgumentOutOfRangeException(nameof(purchaseValue));

            var customer = await _ctx.Customers.FindAsync(customerId);
            if (customer == null)
                throw new InvalidOperationException($"Customer Id {customerId} does not exists");

            var now = _dateTime.UtcNow.ToLocalTime();

            // Regra 1: compra no último mês
            var baseDate = now.AddMonths(-1);
            var ordersInMonth = await _ctx.Orders
                .CountAsync(o => o.CustomerId == customerId && o.OrderDate >= baseDate);

            if (ordersInMonth > 0)
                return false;

            // Regra 2: primeira compra > 100
            var hasBoughtBefore = await _ctx.Customers
                .AnyAsync(c => c.Id == customerId && c.Orders.Any());

            if (!hasBoughtBefore && purchaseValue > 100)
                return false;

            // Regra 3: horário comercial
            if (now.Hour < 8 || now.Hour > 18 ||
                now.DayOfWeek == DayOfWeek.Saturday ||
                now.DayOfWeek == DayOfWeek.Sunday)
                return false;

            return true;
        }
    }
}