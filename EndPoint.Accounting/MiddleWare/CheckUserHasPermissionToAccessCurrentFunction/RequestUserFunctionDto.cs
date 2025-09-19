namespace Accounting.MiddleWare.CheckUserHasPermissionToAccessCurrentFunction;

public class RequestUserFunctionDto
{
    public string FunctionName { get; set; }
    public Guid UserId { get; set; }
}