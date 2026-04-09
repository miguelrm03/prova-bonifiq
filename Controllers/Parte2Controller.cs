using Microsoft.AspNetCore.Mvc;
using ProvaPub.Models;
using ProvaPub.Services;

namespace ProvaPub.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class Parte2Controller : ControllerBase
    {
        private readonly ProductService _productService;
        private readonly CustomerService _customerService;

        public Parte2Controller(
            ProductService productService,
            CustomerService customerService)
        {
            _productService = productService;
            _customerService = customerService;
        }

        [HttpGet("products")]
        public ProductList ListProducts(int page = 1)
        {
            if (page < 1) page = 1;

            return _productService.ListProducts(page);
        }

        [HttpGet("customers")]
        public CustomerList ListCustomers(int page = 1)
        {
            if (page < 1) page = 1;

            return _customerService.ListCustomers(page);
        }
    }
}