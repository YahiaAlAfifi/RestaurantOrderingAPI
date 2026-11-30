using Microsoft.AspNetCore.Mvc;
using Orders.Core.Dtos;
using Orders.Infrastructure.Services.Sms;

namespace Orders.API.Controllers
{
    public class SmsController : BaseController
    {
        private readonly ISmsService _smsService;

        public SmsController(ISmsService smsService)
        {
            _smsService = smsService;
        }

        [HttpPost]
        public async Task<IActionResult> Send(
            [FromBody] SendSmsDto dto)
        {
            var result = await _smsService.Send(
                dto.Mobile,
                dto.Message);

            return Ok(await GetResponse(result));
        }
    }
}
