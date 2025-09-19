using Accounting.Application.Interface.Application.CustomerPlaceMedia.Queries.GetAllMediaWithIds;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.Application.CustomerPlaceMedia.Queries.GetAllMediaByIds;
using Accounting.Common.Dto;
using Accounting.Application.Services.Application.CustomerPlaceMedia.Queries.GetAllMediaWithCustomerPlaceInfoId;
using Accounting.Common.Function;
using Microsoft.EntityFrameworkCore;
using Accounting.Common.Constants;

namespace Accounting.Application.Services.Application.CustomerPlaceMedia.Queries.GetAllMediaWithIds
{
    public class GetAllMediaWithIdsService: IGetAllMediaWithIdsService
    {
        private IDataBaseContext _context;

        public GetAllMediaWithIdsService(IDataBaseContext context)
        {
            _context = context;
        }
        public ResultDto<List<ResultGetAllMediaWithIdsDto>> GetAllMediaWithIds(List<RequestGetAllMediaWithIdsDto> lstRequest)
        {
            var ids = lstRequest.Select(i => i.Id).ToList();
            var resultDto = new ResultDto<List<ResultGetAllMediaWithIdsDto>>();
            var getAllMedia = _context.CustomerPlaceMedias
                .Where(c => ids.Contains(c.ID))
                .Include(x => x.Media)
                .Select(item => new ResultGetAllMediaWithIdsDto()
                {
                    Id = item.ID,
                    CustomerPlaceInfoId = item.CustomerPlaceId,
                    MediaTypeId = item.Media.MediaTypeId,
                    DownloadUrl = item.Media.DownloadUrl,
                    LocalPath = item.Media.LocalPath,
                    FileName = item.Media.FileName,
                    Extension = item.Media.Extension,
                    InsertDate = FunctionPublic.ConvertToPersianDate(item.InsertDateTime),
                    UpdateTime = FunctionPublic.ConvertToPersianDate(item.UpdateDateTime),
                    IsDeleted = item.IsDeleted


                }).IgnoreQueryFilters().ToList();
            resultDto.IsSuccess = true;
            resultDto.Message = ConstantKeys.ListMessageCorrectly;
            resultDto.Data = getAllMedia;
            return resultDto;
        }
    }
}
