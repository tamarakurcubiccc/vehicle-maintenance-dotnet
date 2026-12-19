using Application.ServiceRecords.Commands;
using Application.ServiceRecords.Queries;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RestWebApi.Controllers
{
    [Route("api/[controller]/v1")] // api/servicerecords/v1
    [ApiController]
    [Authorize]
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

        // GET api/servicerecords/v1/3?variant=n-plus-one
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id, [FromQuery] string? variant)
        {
            var serviceRecord = await sender.Send(new GetServiceRecordByIdQuery
            {
                Id = id,
                Variant = variant ?? ExperimentVariants.Default
            });
            return Ok(serviceRecord);
        }

        // POST api/servicerecords/v1
        [HttpPost]
        [Authorize(Roles = $"{Roles.Admin},{Roles.Mechanic}")]
        public async Task<IActionResult> Create([FromBody] CreateServiceRecordCommand command)
        {
            // a mechanic always creates service records in his own name
            if (User.IsInRole(Roles.Mechanic))
            {
                command.MechanicId = int.Parse(User.FindFirst(AppClaims.MechanicId)!.Value);
            }

            var id = await sender.Send(command);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        // DELETE api/servicerecords/v1/5
        [HttpDelete("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await sender.Send(new DeleteServiceRecordCommand { Id = id });
            return NoContent();
        }
    }
}