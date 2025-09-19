using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Visitor.Commands.ChangeStatusLoginApp;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Identity;

namespace Accounting.Application.Services.UserSection.Visitor.Commands.ChangeStatusLoginApp;

public class ChangeStatusLoginAppService : IChangeStatusLoginAppService
{
    private readonly IDataBaseContext _context;

    public ChangeStatusLoginAppService(IDataBaseContext context)
    {
            _context = context;
        }
    public ResultDto ChangeStatusLoginApp(RequestChangeStatusLoginAppDto request)
    {
            try
            {
                clsUserInfo VisitorInfo = _context.Users.Where(x => x.Id == request.VisitorId).FirstOrDefault();
                if (VisitorInfo != null)
                {
                    VisitorInfo.IsLoginApp = !VisitorInfo.IsLoginApp;
                    _context.SaveChanges();
                    return new ResultDto
                    {
                        IsSuccess = true,
                        Message = "update was done correctly",
                    };
                }
                else
                {
                    return new ResultDto
                    {
                        IsSuccess = true,
                        Message = "can not find Visitor",
                    };
                }
            }catch (Exception ex) 
            {
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = "error ex update status"
                };
            }
        }
}