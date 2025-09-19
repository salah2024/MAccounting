using Accounting.Application.Interface.Application.CustomerPlaceMedia.Queries.GetAllMediaWithCustomerPlaceInfoId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.Function;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.CustomerPlaceMedia.Queries.GetAllMediaWithCustomerPlaceInfoId
{
    public class GetAllMediaWithCustomerPlaceInfoIdService: IGetAllMediaWithCustomerPlaceInfoIdService
    {
        private IDataBaseContext _context;

        public GetAllMediaWithCustomerPlaceInfoIdService(IDataBaseContext context)
        {
            _context = context;
        }
        public ResultDto<List<ResultGetAllMediaWithCustomerPlaceInfoIdDto>> GetAllMediaWithCustomerPlaceInfoId(RequestGetAllMediaWithCustomerPlaceInfoIdDto request)
        {
            var resultDto = new ResultDto<List<ResultGetAllMediaWithCustomerPlaceInfoIdDto>>();
            var getAllMedia = _context.CustomerPlaceMedias
                .Where(c => c.CustomerPlaceId == request.CustomerPlaceInfoId)
                .OrderByDescending(o=>o.InsertDateTime)
                .Include(x => x.Media)
                .Select(item => new ResultGetAllMediaWithCustomerPlaceInfoIdDto()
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
