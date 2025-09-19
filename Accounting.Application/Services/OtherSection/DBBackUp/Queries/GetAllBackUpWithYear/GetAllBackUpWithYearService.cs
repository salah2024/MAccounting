using Accounting.Application.Interface.OtherSection.DBBackUp.Queries.GetAllBackUpWithYear;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.OtherSection.DBBackUp.Queries.GetAllBackUpWithYear;

public class GetAllBackUpWithYearService: IGetAllBackUpWithYearService
{
    private readonly IDataBaseContext _context;
    public GetAllBackUpWithYearService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultAllBackUpWithYearDro>> GetAllBackUpWithYear(RequestAllBackUpWithYearDto request)
    {
        try
        {
            List<ResultAllBackUpWithYearDro> lstAllBackUp = _context.BackUpHistories
                .Where(x => x.Year == request.Year).Select(x => new ResultAllBackUpWithYearDro
                {
                    Description = x.Description,
                    FileName = x.FileName,
                    FilePath = x.FilePath,
                }).ToList();
            return new ResultDto<List<ResultAllBackUpWithYearDro>>()
            {
                Data = lstAllBackUp,
                IsSuccess = true,
                Message = "The list was returned correctly",
            };

        }
        catch (Exception)
        {
            return new ResultDto<List<ResultAllBackUpWithYearDro>>()
            {
                Data = new List<ResultAllBackUpWithYearDro>(),
                IsSuccess = false,
                Message = "An error occurred while listing",
            };
        }
    }
}