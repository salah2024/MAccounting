namespace Accounting.Application.Services.OtherSection.DBBackUp.Commands.TakeBackUp;

public class RequestNewBackUpHistoryDto
{
    public string FileName { get; set; }
    public string FilePath { get; set; }
    public int Year { get; set; }
    public string Description { get; set; }
}