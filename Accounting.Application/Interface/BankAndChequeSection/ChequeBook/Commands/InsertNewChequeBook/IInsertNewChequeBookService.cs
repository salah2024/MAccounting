using Accounting.Application.Services.BankAndChequeSection.ChequeBook.Commands.InsertNewChequeBook;
using Accounting.Application.Services.BankAndChequeSection.ChequeBook.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BankAndChequeSection.ChequeBook.Commands.InsertNewChequeBook;

public interface IInsertNewChequeBookService
{
    ResultDto<ResultInsertNewChequeBookDto> InsertNewChequeBook(NewChequeBookFrm request);
}