namespace Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorWithId;

public class ResultGetVisitorWithIdDto
{
    public Guid LanguageId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public bool Gender { get; set; }
    public bool IsLoginApp { get; set; }
    public string Mobile { get; set; }
    public Guid NationalityId { get; set; }
    public DateTime? BirthDate { get; set; }
    public string NationalCode { get; set; }
    public string? Email { get; set; }
    public string DisplayName { get; set; }
    public string UserName { get; set; }
    public string Address { get; set; }
    public List<UserInfoSocialNumberForGetVisitorWithIdDto> lstUserInfoSocialNumber { get; set; }
    public List<UserInfoOtherCallNumberForGetVisitorWithIdDto> lstUserInfoOtherCallNumber { get; set; }
}
public class UserInfoSocialNumberForGetVisitorWithIdDto
{
    public Guid TypeId { get; set; }
    public string Number { get; set; }
}
public class UserInfoOtherCallNumberForGetVisitorWithIdDto
{
    public string Name { get; set; }
    public string Number { get; set; }
}