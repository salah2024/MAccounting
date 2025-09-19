using Accounting.Application.Interface.Application.Setting.Commands.GetStatusServer;
using Accounting.Common.Dto;
using Accounting.Application.Interface.OtherSection.Context;
using System.Net.NetworkInformation;

namespace Accounting.Application.Services.Application.Setting.Commands.GetStatusServer;

public class GetStatusServerService: IGetStatusServerService
{
    private readonly IDataBaseContext _context;

    public GetStatusServerService(IDataBaseContext context)
    {
            _context = context;
        }
    public ResultDto<ResultGetStatusServerDto> GetStatusServer()
    {
            var result = new ResultDto<ResultGetStatusServerDto>();
            string ipAddress = "62.60.211.114";

            using (Ping ping = new Ping())
            {
                try
                {
                    PingReply reply = ping.Send(ipAddress);

                    if (reply.Status == IPStatus.Success)
                    {
                        result.Data = new ResultGetStatusServerDto()
                        {
                            RoundtripTime = reply.RoundtripTime,
                            StatusCode = 200
                            
                        };
                        result.IsSuccess = true;
                        result.Message = "success";
                    }
                    else
                    {
                        result.Data = new ResultGetStatusServerDto()
                        {
                            RoundtripTime = 0
                        };
                        result.Message = "error";
                    }
                }
                catch (Exception ex)
                {
                    result.Data = new ResultGetStatusServerDto();
                    result.Message = "error catch";
                }
            }
            return result;
        }
}