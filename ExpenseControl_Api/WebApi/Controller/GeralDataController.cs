using ExpenseControl_Api.Application.Interface.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseControl_Api.WebApi.Controller
{
    [Route("GeralData")]
    [ApiController]
    public class GeralDataController:ControllerBase
    {
        private readonly IGeralDataService _service;

        public GeralDataController(IGeralDataService service)
        {
            _service = service;
        }


        [HttpGet("GetAllData")]

         public async Task<IActionResult> GetAllData()
        {
            try
            {
                var allData = await  _service.GetAllAsync();
                return Ok(allData);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
