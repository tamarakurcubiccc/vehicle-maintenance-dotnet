using Application.ServiceRecords.Commands;
using Application.ServiceRecords.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RestWebApi.Controllers
{
    [Route("api/[controller]/v1")]
    [ApiController]
    public class ServiceRecordsController : ControllerBase
    {
        private readonly ISender sender;

        public ServiceRecordsController(ISender sender)
        {
            this.sender = sender;
        }

        // GET api/servicerecords/v1?licensePlate=BG123AB&from=2026-01-01&to=2026-12-31
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] SearchServiceRecordsQuery query)
        {
            var serviceRecords = await sender.Send(query);
            return Ok(serviceRecords);
        }

        // POST api/servicerecords/v1
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateServiceRecordCommand command)
        {
            var id = await sender.Send(command);
            return Created($"/api/servicerecords/v1/{id}", new { id });
        }

        // DELETE api/servicerecords/v1/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await sender.Send(new DeleteServiceRecordCommand { Id = id });
            return NoContent();
        }
    }
}
