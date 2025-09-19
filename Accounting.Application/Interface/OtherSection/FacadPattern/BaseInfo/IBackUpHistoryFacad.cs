using Accounting.Application.Interface.OtherSection.DBBackUp.Commands.TakeBackUp;
using Accounting.Application.Interface.OtherSection.DBBackUp.Queries.GetAllBackUpWithYear;
using Accounting.Application.Interface.OtherSection.DBBackUp.Queries.GetBackUpYears;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;

public interface IBackUpHistoryFacad
{
    ITakeBackUpService takeBackUpService { get; }
    IGetAllBackUpWithYearService getAllBackUpWithYearService { get; }
    IGetBackUpYearsService getBackUpYearsService { get; }
}