namespace Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerWithId;

public class ResultGetCustomerWithIdDto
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
    public List<UserInfoSocialNumberForGetCustomerWithIdDto> lstUserInfoSocialNumber { get; set; }
    public List<UserInfoOtherCallNumberForGetCustomerWithIdDto> lstUserInfoOtherCallNumber { get; set; }
    public List<Guid> lstGuilds { get; set; }
}
public class UserInfoSocialNumberForGetCustomerWithIdDto
{
    public Guid TypeId { get; set; }
    public string Number { get; set; }
}
public class UserInfoOtherCallNumberForGetCustomerWithIdDto
{
    public string Name { get; set; }
    public string Number { get; set; }
    public Guid PostTypeId { get; set; }
}