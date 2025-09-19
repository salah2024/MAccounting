using Accounting.Application.Interface.SalarySection.Personnel.Commands.InsertPersonnel;
using Accounting.Application.Services.SalarySection.Personnel.Commands.InsertPersonnel.ResDto;
using Accounting.Application.Services.SalarySection.Personnel.Forms;
using Accounting.Common.Dto;
using Accounting.Application.Interface.OtherSection.Context;
using AutoMapper;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.UserManager;
namespace Accounting.Application.Services.SalarySection.Personnel.Commands.InsertPersonnel;
public class InsertPersonnelService: IInsertPersonnelService
{
    #region Property

    private readonly IDataBaseContext _context;
    private readonly IMapper _mapper;


    #endregion

    #region Costructor

    public InsertPersonnelService(IDataBaseContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    #endregion

    #region GeneratePersonnelCode

    public int? GeneratePersonnelCode()
    {
        var getAllPersonnelCode = _context.UserMoreInfos.Select(u => new ResultGetAllPersonnelCode()
        {
            PersonnelCode = u.PersonnelCode
        }).ToList();
        if (getAllPersonnelCode.Count == 0)
        {
            return 1;
        }
        else
        {
            //در این قسمت اگر از قبل کد پرسنلی وجود داشت آخرین آن را گرفته و +1 میکنیم و بر میگردانیم 
            var getLastPersonnelCode = getAllPersonnelCode.MaxBy(c => c.PersonnelCode);
            return (getLastPersonnelCode.PersonnelCode) + 1;
        }   
    }

    #endregion

    #region InsertPersonnel

    public ResultDto<ResultInsertPersonnelDto> InsertPersonnel(InsertPersonnelFrm insertPersonnelRequest)
    {
        try
        {
            var newPersonnelCode = GeneratePersonnelCode();
            insertPersonnelRequest.Id = Guid.NewGuid();
            clsUserInfo userInfo = _mapper.Map<clsUserInfo>(insertPersonnelRequest);
            insertPersonnelRequest.UserInfoId = userInfo.Id;
            insertPersonnelRequest.PersonnelCode = newPersonnelCode;
            clsUserMoreInfo userMoreInfo = _mapper.Map<clsUserMoreInfo>(insertPersonnelRequest);
            _context.Users.Add(userInfo);
            _context.UserMoreInfos.Add(userMoreInfo);
            _context.SaveChanges();
            return new ResultDto<ResultInsertPersonnelDto>()
            {
                IsSuccess = true,
                Message = "",
                Data = new ResultInsertPersonnelDto()
                {
                    UserPersonnelId = userInfo.Id
                }
            };
        }
        catch (Exception ex)
        {

            return new ResultDto<ResultInsertPersonnelDto>()
            {
                IsSuccess = true,
                Message = ex.Message,
                Data = new ResultInsertPersonnelDto()
               
            };
        }

    }

    #endregion

}
