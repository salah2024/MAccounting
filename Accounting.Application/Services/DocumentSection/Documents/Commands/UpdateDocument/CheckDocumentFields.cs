using Accounting.Application.Interface.OtherSection.Context;

namespace Accounting.Application.Services.DocumentSection.Documents.Commands.UpdateDocument;

public class CheckDocumentFields
{
    private IDataBaseContext _context;

    public CheckDocumentFields(IDataBaseContext context)
    {
        _context = context;
    }


    public ResultCheckDocumentFieldsDto CheckIsNumberNotRepeat(DocumentFieldsDto fields)
    {
        var Check = _context.Documents.FirstOrDefault(x=>x.Number == fields.Number);
        if (Check!=null)
        {
            if (Check.ID == fields.DocumentId)
            {
                return new ResultCheckDocumentFieldsDto
                {
                    Status = true,
                    Message = ""
                };
            }
            else
            {
                return new ResultCheckDocumentFieldsDto
                {
                    Status = false,
                    Message = "The code entered is duplicate"//کد وارد شده تکراری میباشد
                };
            }
        }
        else
        {
            return new ResultCheckDocumentFieldsDto
            {
                Status = true,
                Message = ""
            };
        }
    }
}