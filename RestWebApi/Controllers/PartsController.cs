using Application.Parts.Commands;
using Application.Parts.Queries;
using Domain;                            
using MediatR;
using Microsoft.AspNetCore.Authorization;  
using Microsoft.AspNetCore.Mvc;

namespace RestWebApi.Controllers
{
    [Route("api/[controller]/v1")] // api/parts/v1
    [ApiController]
    [Authorize]                                       
    public class PartsController : ControllerBase
    {
        private readonly ISender sender;

        public PartsController(ISender sender)
        {
            this.sender = sender;
        }

        // GET api/parts/v1?name=filter&maxPrice=20   – Admin and Mechanic
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] SearchPartsQuery query)
        {
            var parts = await sender.Send(query);
            return Ok(parts);
        }

        // GET api/parts/v1/FLT-OIL   – Admin and Mechanic
        [HttpGet("{code}")]
        public async Task<IActionResult> GetByCode([FromRoute] string code)
        {
            var part = await sender.Send(new GetPartByCodeQuery { Code = code });
            return Ok(part);
        }

        // POST api/parts/v1   – Admin only
        [HttpPost]
        [Authorize(Roles = Roles.Admin)]              
        public async Task<IActionResult> Create([FromBody] CreatePartCommand command)
        {
            var code = await sender.Send(command);
            return CreatedAtAction(nameof(GetByCode), new { code }, new { code });
        }

        // PUT api/parts/v1/FLT-OIL   – Admin only
        [HttpPut("{code}")]
        [Authorize(Roles = Roles.Admin)]               
        public async Task<IActionResult> Update([FromRoute] string code, [FromBody] UpdatePartCommand command)
        {
            command.Code = code;
            await sender.Send(command);
            return NoContent();
        }

        // DELETE api/parts/v1/FLT-OIL   – Admin only
        [HttpDelete("{code}")]
        [Authorize(Roles = Roles.Admin)]              
        public async Task<IActionResult> Delete([FromRoute] string code)
        {
            await sender.Send(new DeletePartCommand { Code = code });
            return NoContent();
        }
    }
}