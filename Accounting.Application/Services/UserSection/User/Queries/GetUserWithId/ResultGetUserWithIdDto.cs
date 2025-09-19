namespace Accounting.Application.Services.UserSection.User.Queries.GetUserWithId;

public class ResultGetUserWithIdDto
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
    public string Address { get; set; }
    public List<UserInfoSocialNumberForGetUserWithIdDto> lstUserInfoSocialNumber { get; set; }
    public List<UserInfoOtherCallNumberForGetUserWithIdDto> lstUserInfoOtherCallNumber { get; set; }
}
public class UserInfoSocialNumberForGetUserWithIdDto
{
    public Guid TypeId { get; set; }
    public string Number { get; set; }
}
public class UserInfoOtherCallNumberForGetUserWithIdDto
{
    public string Name { get; set; }
    public string Number { get; set; }
}