using ProvaPub.Models;
using ProvaPub.Repository;
using ProvaPub.Services.Payments;

namespace ProvaPub.Services
{
    public class OrderService
    {
        private readonly TestDbContext _ctx;

        public OrderService(TestDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<Order> PayOrder(string paymentMethod, decimal paymentValue, int customerId)
        {
            var paymentStrategy = PaymentFactory.Create(paymentMethod);

            var success = await paymentStrategy.Pay(paymentValue);

            if (!success)
                throw new Exception("Pagamento não aprovado");

            var order = new Order
            {
                CustomerId = customerId,
                Value = paymentValue,
                OrderDate = DateTime.UtcNow 
            };

            return await InsertOrder(order);
        }

        public async Task<Order> InsertOrder(Order order)
        {
            var entity = (await _ctx.Orders.AddAsync(order)).Entity;

            await _ctx.SaveChangesAsync(); 

            return entity;
        }
    }
}