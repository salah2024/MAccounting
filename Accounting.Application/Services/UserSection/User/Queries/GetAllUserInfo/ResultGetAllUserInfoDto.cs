namespace Accounting.Application.Services.UserSection.User.Queries.GetAllUserInfo;

public class ResultGetAllUserInfoDto
{
    public Guid UserId { get; set; }
    public string? Email { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string DisplayName { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? Mobile { get; set; }
    public string? NationalCode { get; set; }
    public bool Gender { get; set; }
    public bool IsLoadedImage { get; set; }
    public bool IsActive { get; set; }
    public bool IsVerificationCode { get; set; }
    public List<UserInfoSocialNumberForGetAllUserDto>  lstUserInfoSocialNumber{ get; set; }
    public List<UserInfoOtherCallNumberForGetAllUserDto> lstUserInfoOtherCallNumber  { get; set; }
}
public class UserInfoSocialNumberForGetAllUserDto
{
    public Guid TypeId { get; set; }
    public string Number { get; set; }
}
public class UserInfoOtherCallNumberForGetAllUserDto
{
    public string Name { get; set; }
    public string Number { get; set; }
}