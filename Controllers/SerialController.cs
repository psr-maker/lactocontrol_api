using LactoSurControl_web.Services;
using Microsoft.AspNetCore.Mvc;
using System.IO.Ports;

namespace LactoSurControl_web.Controllers
{
    [Route("api/serialcom")]
    [ApiController]
    public class SerialController : ControllerBase
    {
        private readonly SerialPortService _serialService;


        public SerialController(
            SerialPortService serialService)
        {
            _serialService = serialService;
        }

        [HttpGet("ports")]
        public IActionResult GetPorts()
        {
            var ports = SerialPort.GetPortNames();

            return Ok(ports);
        }

        [HttpPost("connect")]
        public IActionResult Connect(
          [FromBody] ConnectRequest request)
        {

            var result = _serialService.Connect(
                request.PortName,
                request.BaudRate
            );


            if (result)
            {
                return Ok(new
                {
                    message = "Connected",
                    port = request.PortName
                });
            }


            return BadRequest(new
            {
                message = "Connection failed"
            });
        }



        [HttpPost("disconnect")]
        public IActionResult Disconnect()
        {

            var result = _serialService.Disconnect();


            return Ok(new
            {
                disconnected = result
            });

        }



        [HttpGet("status")]
        public IActionResult Status()
        {
            return Ok(new
            {
                connected = _serialService.IsConnected
            });
        }
    }



    public class ConnectRequest
    {
        public string PortName { get; set; } = "";

        public int BaudRate { get; set; }
    }
}

