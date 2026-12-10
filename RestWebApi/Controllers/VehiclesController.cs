using Application.Vehicles.Commands;
using Application.Vehicles.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace RestWebApi.Controllers
{
    [Route("api/[controller]/v1")] // api/vehicles/v1
    [ApiController]
    public class VehiclesController : ControllerBase
    {
        private readonly ISender sender;

        public VehiclesController(ISender sender)
        {
            this.sender = sender;
        }

        // GET api/vehicles/v1?make=toyota&minYear=2019
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] SearchVehiclesQuery query)
        {
            var vehicles = await sender.Send(query);
            return Ok(vehicles);
        }

        // GET api/vehicles/v1/BG123AB
        [HttpGet("{licensePlate}")]
        public async Task<IActionResult> GetByLicensePlate([FromRoute] string licensePlate)
        {
            var vehicle = await sender.Send(new GetVehicleByLicensePlateQuery
            {
                LicensePlate = licensePlate
            });
            return Ok(vehicle);
        }

        // POST api/vehicles/v1
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateVehicleCommand command)
        {
            var licensePlate = await sender.Send(command);
            return CreatedAtAction(
                nameof(GetByLicensePlate),
                new { licensePlate },
                new { licensePlate });
        }

        // PUT api/vehicles/v1/BG123AB
        [HttpPut("{licensePlate}")]
        public async Task<IActionResult> Update([FromRoute] string licensePlate, [FromBody] UpdateVehicleCommand command)
        {
            command.LicensePlate = licensePlate;
            await sender.Send(command);
            return NoContent();
        }

        // DELETE api/vehicles/v1/BG123AB
        [HttpDelete("{licensePlate}")]
        public async Task<IActionResult> Delete([FromRoute] string licensePlate)
        {
            await sender.Send(new DeleteVehicleCommand { LicensePlate = licensePlate });
            return NoContent();
        }
    }
}