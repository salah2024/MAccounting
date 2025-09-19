using Accounting.Application.Interface.OtherSection.FacadPattern.Salary;
using Accounting.Application.Interface.SalarySection.Personnel.Commands.InsertPersonnel;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllCountryForPersonnelInsert;
using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllEducationForPersonnelInsert;
using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllEmployeeStatusForPersonnelInsert;
using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllJobForPersonnelInsert;
using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllLanguageForPersonnelInsert;
using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllOrganizationalPositionForPersonnelInsert;
using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllOrganizationLevelForPersonnelInsert;
using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllTypeOfContractForPersonnelInsert;
using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllTypeOfEmploymentsForPersonnelInsert;
using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllTypeOfInfoForPersonnelInsert;
using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllTypeOfInsuranceForPersonnelInsert;
using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllTypeOfTaxExemptionForPersonnelInsert;
using Accounting.Application.Interface.SalarySection.Personnel.Queries.GetAllWorkplaceStatusForPersonnelInsert;
using Accounting.Application.Services.SalarySection.Personnel.Commands.InsertPersonnel;
using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllCountryForPersonnelInsert;
using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllEducationForPersonnelInsert;
using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllEmployeeStatusForPersonnelInsert;
using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllJobForPersonnelInsert;
using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllLanguageForPersonnelInsert;
using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllOrganizationalPositionForPersonnelInsert;
using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllOrganizationLevelForPersonnelInsert;
using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllTypeOfContractForPersonnelInsert;
using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllTypeOfEmploymentsForPersonnelInsert;
using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllTypeOfInfoForPersonnelInsert;
using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllTypeOfInsuranceForPersonnelInsert;
using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllTypeOfTaxExemptionForPersonnelInsert;
using Accounting.Application.Services.SalarySection.Personnel.Queries.GetAllWorkplaceStatusForPersonnelInsert;
using AutoMapper;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Salary;
public class PesonnelFacad:IPesonnelFacad
{
    private IDataBaseContext _context;
    private readonly IMapper _mapper;

    public PesonnelFacad(IDataBaseContext context,IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    private IInsertPersonnelService _insertPersonnelService;

    public IInsertPersonnelService insertPersonnelService
    {
        get
        {
            return _insertPersonnelService = _insertPersonnelService ?? new InsertPersonnelService(_context,_mapper);
        }
    }

    private IGetAllCountryForPersonnelInsertService _getAllCountryForPersonnelInsertService;

    public IGetAllCountryForPersonnelInsertService getAllCountryForPersonnelInsertService
    {
        get
        {
            return _getAllCountryForPersonnelInsertService = _getAllCountryForPersonnelInsertService ??
                                                             new GetAllCountryForPersonnelInsertService(_context);
        }
    }

    private IGetAllLanguageForPersonnelInsertService _getAllLanguageForPersonnelInsertService;

    public IGetAllLanguageForPersonnelInsertService getAllLanguageForPersonnelInsertService
    {
        get
        {
            return _getAllLanguageForPersonnelInsertService = _getAllLanguageForPersonnelInsertService ??
                                                              new GetAllLanguageForPersonnelInsertService(_context);
        }
    }

    private IGetAllOrganizationalPositionForPersonnelInsertService
        _getAllOrganizationalPositionForPersonnelInsertService;
    public IGetAllOrganizationalPositionForPersonnelInsertService getAllOrganizationalPositionForPersonnelInsertService
    {
        get
        {
            return _getAllOrganizationalPositionForPersonnelInsertService =
                _getAllOrganizationalPositionForPersonnelInsertService ??
                new GetAllOrganizationalPositionForPersonnelInsertService(_context);
        }
    }

    private IGetAllOrganizationLevelForPersonnelInsertService _getAllOrganizationLevelForPersonnelInsertService;

    public IGetAllOrganizationLevelForPersonnelInsertService getAllOrganizationLevelForPersonnelInsertService
    {
        get
        {
            return _getAllOrganizationLevelForPersonnelInsertService =
                _getAllOrganizationLevelForPersonnelInsertService ??
                new GetAllOrganizationLevelForPersonnelInsertService(_context);
        }
    }

    private IGetAllJobForPersonnelInsertService _getAllJobForPersonnelInsertService;

    public IGetAllJobForPersonnelInsertService getAllJobForPersonnelInsertService
    {
        get
        {
            return _getAllJobForPersonnelInsertService = _getAllJobForPersonnelInsertService ??
                                                         new GetAllJobForPersonnelInsertService(_context);
        }
    }

    private IGetAllTypeOfInfoForPersonnelInsertService _getAllTypeOfInfoForPersonnelInsertService;

    public IGetAllTypeOfInfoForPersonnelInsertService getAllTypeOfInfoForPersonnelInsertService
    {
        get
        {
            return _getAllTypeOfInfoForPersonnelInsertService = _getAllTypeOfInfoForPersonnelInsertService ??
                                                                new GetAllTypeOfInfoForPersonnelInsertService(_context);
        }
    }

    private IGetAllWorkplaceStatusForPersonnelInsertService _getAllWorkplaceStatusForPersonnelInsertService;

    public IGetAllWorkplaceStatusForPersonnelInsertService getAllWorkplaceStatusForPersonnelInsertService
    {
        get
        {
            return _getAllWorkplaceStatusForPersonnelInsertService = _getAllWorkplaceStatusForPersonnelInsertService ??
                                                                     new GetAllWorkplaceStatusForPersonnelInsertService(
                                                                         _context);
        }
    }

    private IGetAllTypeOfContractForPersonnelInsertService _getAllTypeOfContractForPersonnelInsertService;

    public IGetAllTypeOfContractForPersonnelInsertService getAllTypeOfContractForPersonnelInsertService
    {
        get
        {
            return _getAllTypeOfContractForPersonnelInsertService = _getAllTypeOfContractForPersonnelInsertService ??
                                                                    new GetAllTypeOfContractForPersonnelInsertService(
                                                                        _context);
        }
    }

    private IGetAllEmployeeStatusForPersonnelInsertService _getAllEmployeeStatusForPersonnelInsertService;

    public IGetAllEmployeeStatusForPersonnelInsertService getAllEmployeeStatusForPersonnelInsertService
    {
        get
        {
            return _getAllEmployeeStatusForPersonnelInsertService = _getAllEmployeeStatusForPersonnelInsertService
                ?? new GetAllEmployeeStatusForPersonnelInsertService(_context);
        }
    }

    private IGetAllTypeOfEmploymentsForPersonnelInsertService _getAllTypeOfEmploymentsForPersonnelInsertService;

    public IGetAllTypeOfEmploymentsForPersonnelInsertService getAllTypeOfEmploymentsForPersonnelInsertService
    {
        get
        {
            return _getAllTypeOfEmploymentsForPersonnelInsertService =
                _getAllTypeOfEmploymentsForPersonnelInsertService ??
                new GetAllTypeOfEmploymentsForPersonnelInsertService(_context);
        }
    }

    private IGetAllEducationForPersonnelInsertService _getAllEducationForPersonnelInsertService;

    public IGetAllEducationForPersonnelInsertService getAllEducationForPersonnelInsertService
    {
        get
        {
            return _getAllEducationForPersonnelInsertService = _getAllEducationForPersonnelInsertService ??
                                                               new GetAllEducationForPersonnelInsertService(_context);
        }
    }

    private IGetAllTypeOfTaxExemptionForPersonnelInsertService _getAllTypeOfTaxExemptionForPersonnelInsertService;

    public IGetAllTypeOfTaxExemptionForPersonnelInsertService getAllTypeOfTaxExemptionForPersonnelInsertService
    {
        get
        {
            return _getAllTypeOfTaxExemptionForPersonnelInsertService =
                _getAllTypeOfTaxExemptionForPersonnelInsertService ??
                new GetAllTypeOfTaxExemptionForPersonnelInsertService(_context);
        }
    }

    private IGetAllTypeOfInsuranceForPersonnelInsertService _getAllTypeOfInsuranceForPersonnelInsertService;

    public IGetAllTypeOfInsuranceForPersonnelInsertService getAllTypeOfInsuranceForPersonnelInsertService
    {
        get
        {
            return _getAllTypeOfInsuranceForPersonnelInsertService = _getAllTypeOfInsuranceForPersonnelInsertService ??
                                                                     new GetAllTypeOfInsuranceForPersonnelInsertService(
                                                                         _context);
        }
    }
}
