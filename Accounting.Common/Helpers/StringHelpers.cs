namespace Accounting.Common.Helpers;

public static class StringHelpers
{
    public static Guid GenerateGuid()
    {
        return Guid.NewGuid();
    }

    public static string GenerateGuidWithOutDash()
    {
        return GenerateGuid().ToString("N");
    }
}