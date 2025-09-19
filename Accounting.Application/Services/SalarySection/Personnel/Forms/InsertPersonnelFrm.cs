using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.SalarySection.Personnel.Forms;
public class InsertPersonnelFrm
{
    public Guid Id { get; set; }
    public Guid NationalityId { get; set; }
    public Guid LanguageId { get; set; }
    [Display(Name = "FirstName")]
    [Required(ErrorMessage = "The firstname cannot be empty")]
    public string FirstName { get; set; }
    [Display(Name = "LastName")]
    public string LastName { get; set; }
    public bool Gender { get; set; }
    [Display(Name = "MobileNumber")]
    public string? Mobile { get; set; }

    [EmailAddress]
    public string? Email { get; set; }
   
    [MaxLength(10)]
    [Display(Name = "NationalCode")]
    public string? NationalCode { get; set; }
    ///////////////////////////////////////////////
    
    public Guid? UserInfoId { get; set; }
   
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
   
    public Guid? OrganizationalPositionId { get; set; }
   
    /// <summary>
    /// رسته سازمانی
    /// </summary>
    
    public Guid? OrganizationLevelId { get; set; }
    
    /// <summary>
    /// شغل
    /// </summary>
   
    public Guid? JobId { get; set; }
   
    /// <summary>
    /// نوع اطلاعات
    /// </summary>
   
    public Guid? TypeOfInfoId { get; set; }
   
    /// <summary>
    /// محل کار
    /// </summary>
    public string? Workplace { get; set; }
    /// <summary>
    /// وضعیت محل کار
    /// </summary>
  
    public Guid? WorkplaceStatusId { get; set; }
   
    /// <summary>
    /// نوع قرارداد
    /// </summary>
   
    public Guid? TypeOfContractId { get; set; }
  
    /// <summary>
    /// وضعیت کارمند
    /// </summary>
    
    public Guid? EmployeeStatusId { get; set; }
  
    /// <summary>
    /// نوع استخدام
    /// </summary>
   
    public Guid? TypeOfEmploymentId { get; set; }
  
    /// <summary>
    /// تحصیلات
    /// </summary>
   
    public Guid? EducationId { get; set; }
  
    /// <summary>
    /// نوع معافیت از مالیات
    /// </summary>
   
    public Guid? TypeOfTaxExemptionId { get; set; }
 
    /// <summary>
    /// نوع بیمه
    /// </summary>
 
    public Guid? TypeOfInsuranceId { get; set; }
   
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
