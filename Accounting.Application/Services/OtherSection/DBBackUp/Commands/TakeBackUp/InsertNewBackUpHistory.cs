using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.DataBaseBackUp;

namespace Accounting.Application.Services.OtherSection.DBBackUp.Commands.TakeBackUp;

public class InsertNewBackUpHistory
{
    private readonly IDataBaseContext _context;
    public InsertNewBackUpHistory(IDataBaseContext context)
    {
        _context=context;
    }
    public ResultDto insertNewBackUpHistory(RequestNewBackUpHistoryDto request)
    {
        try
        {
            clsBackUpHistory backUpHistory = new clsBackUpHistory
            {
                FileName = request.FileName,
                FilePath = request.FilePath,
                Description=request.Description
            };

            _context.BackUpHistories.Add(backUpHistory);
            _context.SaveChanges();
            return new ResultDto
            {
                IsSuccess = true,
                Message = "insert was done correctly"
            };
        }
        catch (Exception)
        {
            return new ResultDto
            {
                IsSuccess = false,
                Message = "An error occurred while inserting"
            };
        }
    }
}