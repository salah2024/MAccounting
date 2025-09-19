using Microsoft.AspNetCore.Mvc;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace EndPoint.Accounting.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        [HttpPost]
        [Route("sms")]
        public IActionResult sms(string mob)
        {
            var x = TwilioStatic.SendSms(mob);
            return Content(x);
        }

    }
}

public static class TwilioStatic
{
    public static string SendSms(string mobile)
    {
        string accountSid = "AC39b686ee6ee7b3b22c5ac7eb5133037b";
        string authToken = "616dd9f5aec4982303aa8d5f194cc0aa";

        TwilioClient.Init(accountSid, authToken);
        var message = MessageResource.Create(
            body: "سلام ارسال شده از twilio",
            from: new Twilio.Types.PhoneNumber("+12055649419"),
            to: new Twilio.Types.PhoneNumber(mobile)
        );
        return message.AccountSid;

    }
}