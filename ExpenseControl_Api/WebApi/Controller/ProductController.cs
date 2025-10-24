using ExpenseControl_Api.Application.Interface.Services;
using ExpenseControl_Api.Application.Services;
using ExpenseControl_Api.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseControl_Api.WebApi.Controller
{
    [Route("Product")]
    [ApiController]
    public class ProductController:ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service    )
        {
            _service = service;
        }

        [HttpPost("CreateProduct")]
        public async Task<IActionResult> CreateProduct( Product product)
        {
            try
            {
                var createProduct = await _service.CreateAsync(product);
                return Ok(createProduct);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

    }
}
