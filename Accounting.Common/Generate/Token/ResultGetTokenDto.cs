namespace Accounting.Common.Generate.Token;

/// <summary>
/// مقادیر داخل توکن
/// </summary>
public class ResultGetTokenDto
{
    /// <summary>
    /// آیدی کاربر
    /// </summary>
    public string UserId { get; set; }

    /// <summary>
    /// زبان کاربر
    /// </summary>
    public string LanguageId { get; set; }

    /// <summary>
    /// نام کامل کاربر
    /// </summary>
    public string FullName { get; set; }


    /// <summary>
    /// نقش مدیر دارد یا خیر ؟
    /// </summary>
    public bool HasManagerRole { get; set; }

    /// <summary>
    /// نقش اپراتور دارد ؟
    /// </summary>
    public bool HasOperatorRole { get; set; }
}