using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.SubPropertyTranslate;
using Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Commands.DeleteSubPropertyTranslate;
using Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Commands.InsertSubPropertyTranslate;
using Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Commands.UpdateSubPropertyTranslate;
using Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Queries.GetAllLanguageForSubPropertyTranslate;
using Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Queries.GetAllSubPropertyTranslate;
using Accounting.Application.Interface.ProductSection.SubPropertyTranslate.Queries.GetSubPropertyTranslateWithId;
using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Commands.DeleteSubPropertyTranslate;
using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Commands.InsertSubPropertyTranslate;
using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Commands.UpdateSubPropertyTranslate;
using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Queries.GetAllLanguageForSubPropertyTranslate;
using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Queries.GetAllSubPropertyTranslate;
using Accounting.Application.Services.ProductSection.SubPropertyTranslate.Queries.GetSubPropertyTranslateWithId;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Product.SubPropertyTranslate;

public class SubPropertyTranslateFacad : ISubPropertyTranslateFacad
{
    private readonly IDataBaseContext _context;
    public SubPropertyTranslateFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IGetAllSubPropertyTranslateService _getAllSubPropertyTranslateService;
    public IGetAllSubPropertyTranslateService getAllSubPropertyTranslateService
    {
        get
        {
            return _getAllSubPropertyTranslateService = _getAllSubPropertyTranslateService ?? new GetAllSubPropertyTranslateService(_context);
        }
    }

    private IInsertSubPropertyTranslateService _insertSubPropertyTranslateService;
    public IInsertSubPropertyTranslateService insertSubPropertyTranslateService
    {
        get
        {
            return _insertSubPropertyTranslateService = _insertSubPropertyTranslateService ?? new InsertSubPropertyTranslateService(_context);
        }
    }

    private IGetSubPropertyTranslateWithIdService _getSubPropertyTranslateWithIdService;
    public IGetSubPropertyTranslateWithIdService getSubPropertyTranslateWithIdService
    {
        get
        {
            return _getSubPropertyTranslateWithIdService = _getSubPropertyTranslateWithIdService ?? new GetSubPropertyTranslateWithIdService(_context);
        }
    }

    private IUpdateSubPropertyTranslateService _updateSubPropertyTranslateService;
    public IUpdateSubPropertyTranslateService updateSubPropertyTranslateService
    {
        get
        {
            return _updateSubPropertyTranslateService = _updateSubPropertyTranslateService ?? new UpdateSubPropertyTranslateService(_context);
        }
    }

    private IDeleteSubPropertyTranslateService _deleteSubPropertyTranslateService;
    public IDeleteSubPropertyTranslateService deleteSubPropertyTranslateService
    {
        get
        {
            return _deleteSubPropertyTranslateService = _deleteSubPropertyTranslateService ?? new DeleteSubPropertyTranslateService(_context);
        }
    }

    private IGetAllLanguageForSubPropertyTranslateService _getAllLanguageForSubPropertyTranslateService;
    public IGetAllLanguageForSubPropertyTranslateService getAllLanguageForSubPropertyTranslateService
    {
        get
        {
            return _getAllLanguageForSubPropertyTranslateService = _getAllLanguageForSubPropertyTranslateService ?? new GetAllLanguageForSubPropertyTranslateService(_context);
        }
    }
}