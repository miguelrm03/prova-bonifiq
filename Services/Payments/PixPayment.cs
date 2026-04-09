using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProvaPub.Services.Payments
{
    public class PixPayment : IPaymentStrategy
    {
        public Task<bool> Pay(decimal amount)
        {
            // simulação
            return Task.FromResult(true);
        }
    }
}
