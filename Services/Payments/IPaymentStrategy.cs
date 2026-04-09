using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProvaPub.Services.Payments
{
    public interface IPaymentStrategy
    {
        Task<bool> Pay(decimal amount);
    }
}
