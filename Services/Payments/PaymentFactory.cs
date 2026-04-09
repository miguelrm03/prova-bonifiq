using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ProvaPub.Services.Payments
{
    public static class PaymentFactory
    {
        public static IPaymentStrategy Create(string paymentMethod)
        {
            return paymentMethod.ToLower() switch
            {
                "pix" => new PixPayment(),
                "creditcard" => new CreditCardPayment(),
                "paypal" => new PaypalPayment(),
                _ => throw new Exception("Método de pagamento inválido")
            };
        }
    }
}
