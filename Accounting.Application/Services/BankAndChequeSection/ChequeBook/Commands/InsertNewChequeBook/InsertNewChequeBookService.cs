using Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Commands.InsertNewChequeBook;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.BankAndChequeSection.ChequeBook.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.BankAndCheque;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.BankAndChequeSection.ChequeBook.Commands.InsertNewChequeBook;

public class InsertNewChequeBookService : IInsertNewChequeBookService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public InsertNewChequeBookService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultInsertNewChequeBookDto> InsertNewChequeBook(NewChequeBookFrm request)
    {
        var statusId = _context.BaseInfos.FirstOrDefault(b => b.Name.ToLower() == "notissued").ID;
        clsChequeBook chequeBook = new clsChequeBook()
        {
            ProductDate = request.ProductDate,
            StartSerial = request.StartSerial,
            PaperCount = request.PaperCount,
            Seri = request.Seri,
            ChequeTypeId = request.ChequeTypeId,
            BankAccountId = request.BankAccountId
        };
        _context.ChequeBooks.Add(chequeBook);
        var Serial = Int32.Parse(request.StartSerial);
        for (var i = 0; i < request.PaperCount; i++)
        {
            clsChequePaper chequePaper = new clsChequePaper()
            {
                ChequeBookId = chequeBook.ID,
                SerialNumber = (Serial).ToString(),
                StatusId = statusId,
                ShenaseSayadi = ""
            };
            Serial += 1;
            _context.ChequePapers.Add(chequePaper);
        }

        _context.SaveChanges();
        string strMessage = "insert was done correctly";
        return new ResultDto<ResultInsertNewChequeBookDto>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = new ResultInsertNewChequeBookDto()
            {
                ChequeBookId = chequeBook.ID
            }
        };
    }
}