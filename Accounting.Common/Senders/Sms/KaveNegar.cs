using Kavenegar;
using Kavenegar.Core.Models;

namespace Accounting.Common.Senders.Sms;

public static class KaveNegar
{
    private const string KaveNegarApi =
        "336769616D4D6C734936506F5A4935394977685071524D41566D522F58585948302F49615438462F5235413D";
    public static async Task<SendResult> SendSmsAsync(string To, string Template, string Token)
    {
        KavenegarApi api = new KavenegarApi(KaveNegarApi);
        var to = To;
        var template = Template;
        var token = Token;
        return await api.VerifyLookup(to, token, template);
    }

    public static async Task<SendResult> SendFactorSms(string To, string Template, string factorNumber, string price)
    {
        KavenegarApi api = new KavenegarApi(KaveNegarApi);
        var to = To;
        var template = Template; ;
        return await api.VerifyLookup(to, factorNumber, price, "", template);
    }

    public static async Task<SendResult> SendUserDebtSms(string to, string template, string fullName, string price, string date)
    {
        KavenegarApi api = new KavenegarApi(KaveNegarApi);
        fullName = fullName.Replace(" ", "\u200c");
        price = price.Replace(" ", "\u200c");
        return await api.VerifyLookup(to, fullName, price, date, template);
    }

    public static async Task<List<SendResult>> SendKardaniAccountInfo(string to)
    {
        KavenegarApi api = new KavenegarApi(KaveNegarApi);
        var receptor = new List<string>
        {
            to
        };
        var shabaNumber = "IR600190000000112120045005";
        var cardNumber = "6037697498195491";
        var info = "بانک صادرات - عدنان کاردانی";
        var message = $"شماره شبا : {shabaNumber}<br/>شماره کارت : {cardNumber}<br/>{info}";
        var result = await api.Send("10009990008800", receptor, message);
        return result;
    }

    public static async Task<SendResult> SendUserNameAndPassword(string To, string Template, string userName, string password)
    {
        KavenegarApi api = new KavenegarApi("336769616D4D6C734936506F5A4935394977685071524D41566D522F58585948302F49615438462F5235413D");
        var to = To;
        var template = Template; ;
        return await api.VerifyLookup(to, userName, password, "", template);

    }

    public static Task<SendResult> SendSms2Token(string To, string Template, string Token1, string Token2, string Token3)
    {
        KavenegarApi api = new KavenegarApi(KaveNegarApi);
        var to = To;
        var template = Template;
        var token1 = Token1;
        var token2 = Token2;
        var token3 = Token3;
        return api.VerifyLookup(to,token1, token2, token3, template);
    }

    public static async Task<SendResult> SendSms(string to,string msg)
    {
        var shabaNumber = "IR600190000000112120045005";
        var cardNumber = "6037697498195491";
        var info = "بانک صادرات - عدنان کاردانی";
        var message = $"شماره شبا : {shabaNumber}<br/>شماره کارت : {cardNumber}<br/>  {info}";
        KavenegarApi api = new KavenegarApi("336769616D4D6C734936506F5A4935394977685071524D41566D522F58585948302F49615438462F5235413D");
       return await api.Send("10009990008800", to, message);
    }
    public static async Task<SendResult> SendSmsLoginVisitor(string deviceId, string deviceName, string UserName, string Pasword)
    {
       
        var message = $"ID  : {deviceId}<br/>Name : {deviceName}<br/>  {UserName} <br/> {Pasword}";
        KavenegarApi api = new KavenegarApi("336769616D4D6C734936506F5A4935394977685071524D41566D522F58585948302F49615438462F5235413D");
        return await api.Send("10009990008800", "09120280634", message);
    }
}