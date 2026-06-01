using Microsoft.AspNetCore.Mvc;
using PharmaAPI.Models;
using PharmaAPI.Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PharmaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly IDataService _service;
        public SalesController(IDataService service)
        {
            
                _service = service;
            
        }
        [HttpPost]
        public IActionResult Post([FromBody] SaleRecord value)
        {
            try
            {
                _service.AddSale(value);
                return Ok(value);
            }
            catch (Exception ex) {

                return  StatusCode(500,"error occured ");
            }
        }

    }
}
