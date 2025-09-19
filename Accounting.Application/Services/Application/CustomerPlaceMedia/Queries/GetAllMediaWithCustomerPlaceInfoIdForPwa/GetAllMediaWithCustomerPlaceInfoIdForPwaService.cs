using Accounting.Application.Interface.Application.CustomerPlaceMedia.Queries.GetAllMediaWithCustomerPlaceInfoIdForPwa;
using Accounting.Application.Interface.OtherSection.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.CustomerPlaceMedia.Queries.GetAllMediaWithCustomerPlaceInfoIdForPwa;

public  class GetAllMediaWithCustomerPlaceInfoIdForPwaService(IDataBaseContext context)
    : IGetAllMediaWithCustomerPlaceInfoIdForPwaService
{
    private IDataBaseContext _context = context;
    public async Task<Dictionary<Guid, string?>> GetAllMediaWithCustomerPlaceInfoIdForPwaAsync(RequestGetAllMediaWithCustomerPlaceInfoIdForPwaDto request,string mediaType)
    {
        
        return await _context.CustomerPlaceMedias
            .Include(x => x.Media)
            .Where(x => x.CustomerPlaceId == request.CustomerPlaceInfoId)
            .Where(x=> x.Media.ContentType.StartsWith(mediaType))
            .ToDictionaryAsync(x => x.ID, x => x.Media.DownloadUrl);
    }
}