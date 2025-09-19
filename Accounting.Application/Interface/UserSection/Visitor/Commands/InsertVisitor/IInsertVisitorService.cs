using Accounting.Application.Services.UserSection.Visitor.Commands.InsertVisitor;
using Accounting.Application.Services.UserSection.Visitor.Forms;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.UserSection.Visitor.Commands.InsertVisitor;

public interface IInsertVisitorService
{
    ResultWithValidationDto<ResultInsertVisitorDto> InsertVisitor(VisitorInsertFrm customerInsert, ResultGetTokenDto resultGetToken);
}