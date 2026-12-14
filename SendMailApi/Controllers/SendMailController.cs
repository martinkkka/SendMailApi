using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SendMailApi.Models.DTOs;
using SendMailApi.Services.Interfaces;

namespace SendMailApi.Controllers
{
    [Route("mail")]
    [ApiController]
    public class SendMailController : ControllerBase
    {
        private readonly ISend send;

        public SendMailController(ISend send)
        {
            this.send = send;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMail(SendMailDto sendMailDto)
        {
            if (string.IsNullOrWhiteSpace(sendMailDto.To) ||
                string.IsNullOrWhiteSpace(sendMailDto.Subject) ||
                string.IsNullOrWhiteSpace(sendMailDto.Body) ||
                sendMailDto.To.Length > 40 ||
                sendMailDto.Subject.Length > 50)
            {
                return BadRequest(new { message = "Hibás adatok" });
            }

            try
            {
                send.SendMail(sendMailDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Sikertelen küldés",
                    error = ex.Message
                });
            }

            try
            {
                await send.SaveEmail(sendMailDto);

                return StatusCode(201, new
                {
                    message = "Sikeres küldés és mentés"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "A levél elküldve, de a mentés sikertelen",
                });
            }
        }
    }
}