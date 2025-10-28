using EVRental.Repositories.QuanNH.Models;
using EVRental.Services.QuanNH;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace EVRental.WebAPI.QuanNH.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReturnConditionController : ControllerBase
    {
        private readonly ReturnConditionService _service;
        public ReturnConditionController(ReturnConditionService service)
        {
            _service = service;
        }

        // GET: api/<ReturnConditionController>
        [HttpGet]
        public async Task<List<ReturnCondition>> Get()
        {
            return await _service.GetAllAsync();
        }

        // GET api/<ReturnConditionController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ReturnConditionController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<ReturnConditionController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ReturnConditionController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
