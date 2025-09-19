using Accounting.Application.Services.RouteSection.Area.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.RouteSection.Area.Commands.UpdateArea;

public interface IUpdateAreaService
{
    public ResultDto UpdateArea(UpdateAreaFrm Request);
}