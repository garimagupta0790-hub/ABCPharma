using Microsoft.AspNetCore.Mvc;
using PharmaAPI.Models;
using PharmaAPI.Service;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PharmaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicinesController : ControllerBase
    {

        private readonly IDataService _dataService;

        public MedicinesController(IDataService dataService)
        {
            _dataService = dataService;
        }


        // GET: api/<ValuesController>
        [HttpGet]
        public IEnumerable<Medicine> Get()
        {
            return _dataService.GetMedicines();
             
        }

        
        [HttpPost]
        public IActionResult Post([FromBody]Medicine medicine)
        {
            _dataService.AddMedicine(medicine);
            return Ok(medicine);
        }

       
    }
}
