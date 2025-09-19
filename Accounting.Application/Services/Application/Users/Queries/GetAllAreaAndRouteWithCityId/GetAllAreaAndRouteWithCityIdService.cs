using Accounting.Application.Interface.Application.Users.Queries.GetAllAreaAndRouteWithCityId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Application.Users.Queries.GetAllAreaAndRouteWithCityId;

public class GetAllAreaAndRouteWithCityIdService: IGetAllAreaAndRouteWithCityIdService
{
    private readonly IDataBaseContext _context;
    public GetAllAreaAndRouteWithCityIdService(IDataBaseContext context)
    {
            _context = context;
        }
    public ResultDto<List<ResultGetAllAreaAndRouteWithCityIdDto>> GetAllAreaAndRouteWithCityId(RequestGetAllAreaAndRouteWithCityIdDto requset)
    {
            var result =new ResultDto<List<ResultGetAllAreaAndRouteWithCityIdDto>>();
            try
            {
               /*var x = _context.Areas

                    Where(a => a.ProvinceCityId == re1.CityId)

                    Select(area => new ResultGetAllAreaAndRouteWithCityIdDto

                    

                        reaId = area.ID,

                        reaTitle = area.Name,

                        outes = area.Routes.Select(route => new RoutesDto()

                        

                            outeId = route.ID,

                            outeTitle = route.Name


                        ).ToList()

                    ).ToList();*/

               result.Data = _context.Areas
                    .Where(a => a.ProvinceCityId == requset.CityId)
                    .SelectMany(area => area.Routes.Select(route => new ResultGetAllAreaAndRouteWithCityIdDto
                    {
                        AreaId = area.ID,
                        AreaTitle = area.Name,
                        RouteId = route.ID,
                        RouteTitle = route.Name

                    })).ToList();
               result.IsSuccess = true;
               result.Message = "The list was returned correctly";
               result.ListCount = result.Data.Count();
            }
            catch (Exception)
            {
                
                result.Message = "An error occurred while listing";
                result.ListCount = 0;
            }

            return result;
        }
}