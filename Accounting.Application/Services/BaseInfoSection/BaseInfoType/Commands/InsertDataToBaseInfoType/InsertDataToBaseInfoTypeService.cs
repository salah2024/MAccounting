using Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Commands.InsertDataToBaseInfo;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.BaseInfo;

namespace Accounting.Application.Services.BaseInfoSection.BaseInfoType.Commands.InsertDataToBaseInfo;

public class InsertDataToBaseInfoTypeService: IInsertDataToBaseInfoTypeService
{
    private IDataBaseContext _context;

    public InsertDataToBaseInfoTypeService(IDataBaseContext context)
    {
            _context = context;
        }

    public ResultDto InsertDataToBaseInfoType()
    {
            try
            {
                List<clsBaseInfoType> lstBaseInfoTypes = new List<clsBaseInfoType>();
                lstBaseInfoTypes.Add(new clsBaseInfoType {
                    Name = "OrganizationalPosition",
                    Description = "پست سازمانی",
                    BaseInfos = new List<clsBaseInfo>
                    {
                        new clsBaseInfo()
                        {
                            Name = "CEO",
                            Description = "مدیر عامل",
                            Order = 1
                        },
                        new clsBaseInfo()
                        {
                            Name = "Chief",
                            Description = "رئیس",
                            Order = 2
                        }
                    }

                });
                lstBaseInfoTypes.Add(new clsBaseInfoType
                {
                    Name = "OrganizationLevel",
                    Description = "رسته سازمانی",
                    BaseInfos = new List<clsBaseInfo>()
                {
                    new clsBaseInfo()
                    {
                        Name = "AdministrativeAnFinancial",
                        Description = "اداری مالی",
                        Order = 1
                    },
                    new clsBaseInfo()
                    {
                        Name = "آموزشی و فرهنگی",
                        Description = "آموزشی و فرهنگی",
                        Order = 2
                    },
                    new clsBaseInfo()
                    {
                        Name = "SocialAffairs",
                        Description = "امور اجتماعی",
                        Order = 3
                    },
                    new clsBaseInfo()
                    {
                        Name = "InformationTechnology",
                        Description = "فن آوری و اطلاعات",
                        Order = 4
                    },
                   
                }
                });
                lstBaseInfoTypes.Add(new clsBaseInfoType
                {
                    Name = "TypeOfInfo",
                    Description = "نوع اطلاعات",
                });
                lstBaseInfoTypes.Add(new clsBaseInfoType
                {
                    Name = "WorkPlaceStatus",
                    Description = "وضعیت محل کار",
                });
                lstBaseInfoTypes.Add(new clsBaseInfoType
                {
                    Name = "TypeOfcontract",
                    Description = "وضعیت محل کار",
                });
                lstBaseInfoTypes.Add(new clsBaseInfoType
                {
                    Name = "EmployeeStatus",
                    Description = "وضعیت کارمند",
                });
                lstBaseInfoTypes.Add(new clsBaseInfoType
                {
                    Name = "Education",
                    Description = "سابقه تحصیلی",
                });
                lstBaseInfoTypes.Add(new clsBaseInfoType
                {
                    Name = "TypeOfTaxExemption",
                    Description = "نوع معافیت از مالیات"
                });
                lstBaseInfoTypes.Add(new clsBaseInfoType
                {
                    Name = "TypeOfInsurance",
                    Description = "نوع بیمه"
                });
                lstBaseInfoTypes.Add(new clsBaseInfoType
                {
                    Name = "DefinitionOfTheTypeOfSentence",
                    Description = "نوع حکم",
                });
                lstBaseInfoTypes.Add(new clsBaseInfoType
                {
                    Name = "TypeOfPaySlip",
                    Description = "نوع فیش حقوقی",
                });
                _context.BaseInfoTypes.AddRange(lstBaseInfoTypes);
                _context.SaveChanges();
                return new ResultDto
                {
                    IsSuccess = true,
                    Message = "Insert Success"
                };

            }
            catch (Exception ex)
            {
                return new ResultDto
                {
                    IsSuccess = true,
                    Message = ex.Message
                };
            }



        }
}