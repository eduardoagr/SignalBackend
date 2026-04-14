using Microsoft.AspNetCore.Mvc;

namespace SignalBackend.Controllers {

    [ApiController]
    [Route("api/[controller]")]
    public class DevicesController : Controller {

        [HttpGet]
        public IActionResult GetDevices() {

            var devices = new[] {

                new { Id = "dev-1", Name = "Signal Generator A" },
                new { Id = "dev-2", Name = "Signal Generator B" },
                new { Id = "dev-3", Name = "Signal Generator C" },
                new { Id = "dev-4", Name = "Signal Generator D" },

            };

            return Ok(devices);
        }

        [HttpGet("{id}")]
        public IActionResult GetDevice(string id) {

            return Ok(new { Id = id, Name = $"device {id}", SampleRate = 100 });
        }
    }
}
