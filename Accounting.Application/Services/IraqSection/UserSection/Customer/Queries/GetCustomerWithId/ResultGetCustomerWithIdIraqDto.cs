namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetCustomerWithId;

public class ResultGetCustomerWithIdIraqDto
{
    public Guid LanguageId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public bool Gender { get; set; }
    public string Mobile { get; set; }
    public Guid NationalityId { get; set; }
    public DateTime? BirthDate { get; set; }
    public string NationalCode { get; set; }
    public string? Email { get; set; }
    public string DisplayName { get; set; }
    public string UserName { get; set; }
    public decimal PercentOff { get; set; }
    public string Address { get; set; }
    public List<UserInfoSocialNumberForGetCustomerWithIdIraqDto> lstUserInfoSocialNumber { get; set; }
    public List<UserInfoOtherCallNumberForGetCustomerWithIdIraqDto> lstUserInfoOtherCallNumber { get; set; }
    public List<Guid> lstGuilds { get; set; }
}
public class UserInfoSocialNumberForGetCustomerWithIdIraqDto
{
    public Guid TypeId { get; set; }
    public string Number { get; set; }
}
public class UserInfoOtherCallNumberForGetCustomerWithIdIraqDto
{
    public string Name { get; set; }
    public string Number { get; set; }
    public Guid PostTypeId { get; set; }
}