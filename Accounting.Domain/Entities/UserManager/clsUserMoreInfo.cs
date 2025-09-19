using System.ComponentModel.DataAnnotations;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.UserManager;

[Table("tblUserMoreInfo")]
public class clsUserMoreInfo : clsBaseEntity
{
    [ForeignKey(nameof(clsUserInfo))]
    public Guid UserInfoId { get; set; }
    public clsUserInfo UserInfo { get; set; }
    /// <summary>
    /// کد پرسنلی
    /// </summary>
    [MaxLength(10)]
    public int? PersonnelCode { get; set; }
    /// <summary>
    /// شماره بیمه
    /// </summary>
    [MaxLength(20)]
    public string? InsuranceNumber { get; set; }
    /// <summary>
    /// شماره حساب
    /// </summary>
    [MaxLength(50)]
    public string? AccountNumber { get; set; }
    /// <summary>
    /// کارت بانکی
    /// </summary>
    [MaxLength(16)]
    public string? BankCardNumber { get; set; }
    /// <summary>
    /// سابقه
    /// </summary>
   
    public sbyte? WorkingYears { get; set; }
    /// <summary>
    /// پست سازمانی
    /// </summary>
    [ForeignKey(nameof(clsBaseInfo))]    
    public Guid? OrganizationalPositionId { get; set; }
    public clsBaseInfo OrganizationalPosition { get; set; }
    /// <summary>
    /// رسته سازمانی
    /// </summary>
    [ForeignKey(nameof(clsBaseInfo))]
    public Guid? OrganizationLevelId { get; set; }
    public clsBaseInfo OrganizationLevel { get; set; }
    /// <summary>
    /// شغل
    /// </summary>
    [ForeignKey(nameof(clsBaseInfo))]
    public Guid? JobId { get; set; }
    public clsBaseInfo Job { get; set; }
    /// <summary>
    /// نوع اطلاعات
    /// </summary>
    [ForeignKey(nameof(clsBaseInfo))]
    public Guid? TypeOfInfoId { get; set; }
    public clsBaseInfo TypeOfInfo { get; set; }
    /// <summary>
    /// محل کار
    /// </summary>
    public string? Workplace { get; set; }
    /// <summary>
    /// وضعیت محل کار
    /// </summary>
    [ForeignKey(nameof(clsBaseInfo))]
    public Guid? WorkplaceStatusId { get; set; }
    public clsBaseInfo WorkplaceStatus { get; set; }
    /// <summary>
    /// نوع قرارداد
    /// </summary>
    [ForeignKey(nameof(clsBaseInfo))]
    public Guid? TypeOfContractId { get; set; }
    public clsBaseInfo TypeOfContract { get; set; }
    /// <summary>
    /// وضعیت کارمند
    /// </summary>
    [ForeignKey(nameof(clsBaseInfo))]
    public Guid? EmployeeStatusId { get; set; }
    public clsBaseInfo EmployeeStatus { get; set; }
    /// <summary>
    /// نوع استخدام
    /// </summary>
    [ForeignKey(nameof(clsBaseInfo))]
    public Guid? TypeOfEmploymentId { get; set; }
    public clsBaseInfo TypeOfEmployment { get; set; }
    /// <summary>
    /// تحصیلات
    /// </summary>
    [ForeignKey(nameof(clsBaseInfo))]
    public Guid? EducationId { get; set; }
    public clsBaseInfo Education { get; set; }
    /// <summary>
    /// نوع معافیت از مالیات
    /// </summary>
    [ForeignKey(nameof(clsBaseInfo))]
    public Guid? TypeOfTaxExemptionId { get; set; }
    public clsBaseInfo TypeOfTaxExemption { get; set; }
    /// <summary>
    /// نوع بیمه
    /// </summary>
    [ForeignKey(nameof(clsBaseInfo))]
    public Guid? TypeOfInsuranceId { get; set; }
    public clsBaseInfo TypeOfInsurance { get; set; }
    /// <summary>
    /// وضعیت تاهل
    /// </summary>
    public bool? MaritalStatus { get; set; }
    /// <summary>
    /// تعداد فرزندان
    /// </summary>
    public sbyte? NumberOfChildren { get; set; } = 0;
    /// <summary>
    /// تاریخ شروع به کار
    /// </summary>
    public DateTime? StartJobDate { get; set; } 
    /// <summary>
    /// تاریخ اتمام کار
    /// </summary>
    public DateTime? EndJobDate { get; set; } 
    /// <summary>
    /// تعریف نوع حکم
    /// </summary>
    public Guid? DefinitionOfTheTypeOfSentence { get; set; }
    /// <summary>
    /// تعریف نوع فیش پرداخت
    /// </summary>
    public Guid? TypeOfPaySlip { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    [MaxLength(1000)]
    public string? Description { get; set; }

    
}