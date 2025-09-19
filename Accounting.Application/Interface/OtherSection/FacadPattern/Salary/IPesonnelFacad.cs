using Accounting.Application.Interface.SalarySection.Personnel.Commands.InsertPersonnel;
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

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Salary;
public interface IPesonnelFacad
{
    IInsertPersonnelService insertPersonnelService { get; }
    IGetAllCountryForPersonnelInsertService getAllCountryForPersonnelInsertService { get;}
    IGetAllLanguageForPersonnelInsertService getAllLanguageForPersonnelInsertService { get;}
    IGetAllOrganizationalPositionForPersonnelInsertService getAllOrganizationalPositionForPersonnelInsertService { get; }
    IGetAllOrganizationLevelForPersonnelInsertService getAllOrganizationLevelForPersonnelInsertService { get; }
    IGetAllJobForPersonnelInsertService getAllJobForPersonnelInsertService { get; }
    IGetAllTypeOfInfoForPersonnelInsertService getAllTypeOfInfoForPersonnelInsertService { get; }
    IGetAllWorkplaceStatusForPersonnelInsertService getAllWorkplaceStatusForPersonnelInsertService { get; }
    IGetAllTypeOfContractForPersonnelInsertService getAllTypeOfContractForPersonnelInsertService { get; }
    IGetAllEmployeeStatusForPersonnelInsertService getAllEmployeeStatusForPersonnelInsertService { get; }
    IGetAllTypeOfEmploymentsForPersonnelInsertService getAllTypeOfEmploymentsForPersonnelInsertService { get; }
    IGetAllEducationForPersonnelInsertService getAllEducationForPersonnelInsertService { get; }
    IGetAllTypeOfTaxExemptionForPersonnelInsertService getAllTypeOfTaxExemptionForPersonnelInsertService { get; }
    IGetAllTypeOfInsuranceForPersonnelInsertService getAllTypeOfInsuranceForPersonnelInsertService { get; }
}
