using Accounting.Application.Interface.Application.CustomerPlaceInfo.Commands.UpsertCustomerPlaceInfoForRaco;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpSert;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Guilds;
using Accounting.Domain.Entities.PlaceManagement;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Accounting.Application.Interface.DateTimeSection;

namespace Accounting.Application.Services.Application.CustomerPlaceInfo.Commands.UpsertCustomerPlaceInfoForRaco;

public class UpsertCustomerPlaceInfoForRacoService(
        IDataBaseContext context,
        IHttpContextAccessor httpContextAccessor,
        IDateTimeService dateTimeService
    )
    : IUpsertCustomerPlaceInfoForRacoService
{
    private bool IsExistPlaceInfo;
    private bool IsConfirmPlaceInfo = true;
    private readonly Guid _currentUserId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();

    public async Task<ResultDto<ResultUpsertCustomerPlaceInfoForRacoDto>> ExecuteAsync(RequestUpsertCustomerPlaceInfoForRacoDto request)
    {
        var resultDto = new ResultDto<ResultUpsertCustomerPlaceInfoForRacoDto>();
        var currentVisitorId = httpContextAccessor.HttpContext.GetLoggedInUserId();

        // آیا ویزیتوری که این مغازه را ایجاد میکند
        // ویزیتور صاحب مغازه هست ؟
        if (!await context.Users.Where(x => x.Id == request.CustomerId).AnyAsync(x => x.CreatorId == currentVisitorId))
        {
            return resultDto;
        }

        if (await IsExistCustomerPlaceInfo(request.CustomerPlaceInfoId))
        {
            IsExistPlaceInfo = true;
        }
        if (IsExistPlaceInfo)
        {
            // بررسی میکنیم که آیا اطلاعات محل کار توسط مدیر تایید شده است یا خیر ؟ 
            // اگر تایید شده باشد امکان ویرایش نیست و در همین قسمت پاسخ کاربر را ارسال میکنیم ؟ 
            // اگر تایید نشده باشد اجازه ویرایش را میدهیم ؟ 
            var result = await IsConfirmCustomerPlaceInfo(request.CustomerPlaceInfoId);
            if (result)
            {
                resultDto.Message = "confirmation of the information, it is not possible to edit ";
                return resultDto;
            }
            IsConfirmPlaceInfo = false; // اجازه ویرایش را دارد
        }

        if (IsExistPlaceInfo && !IsConfirmPlaceInfo) // اگر این دو مورد ترو باشد ویرایش انجام میشود
        {
            await UpsertCustomerPlaceInfo("Update", request);
            resultDto.IsSuccess = true;
            resultDto.Message = ConstantKeys.UpdateDoneSuccessfully; //"update was done correctly";
            return resultDto;
        }
        if (!IsExistPlaceInfo)
        {
            await UpsertCustomerPlaceInfo("Insert", request);
            resultDto.IsSuccess = true;
            resultDto.Message = ConstantKeys.InsertDoneSuccessfully; //"insert was done correctly";
            return resultDto;
        }

        return resultDto;
    }

    #region PrivateFunction

    private async Task<bool> IsExistCustomerPlaceInfo(Guid customerPlaceInfoId)
    {
        return await context.CustomerPlaceInfo.AnyAsync(c => c.ID == customerPlaceInfoId);
    }

    private async Task UpsertCustomerPlaceInfo(string typeAction, RequestUpsertCustomerPlaceInfoForRacoDto request)
    {
        if (typeAction == "Update")
        {
            await UpdateCustomerPlaceInfo(request);
        }
        else
        {
            await InsertCustomerPlaceInfo(request);
        }
    }

    private async Task InsertCustomerPlaceInfo(RequestUpsertCustomerPlaceInfoForRacoDto request)
    {
        var rentalId = await context.BaseInfos
            .Where(x => x.Name == "Rental")
            .Where(x => x.BaseInfoType.Name == "OwnerShipType")
            .Select(x => x.ID)
            .FirstAsync();
        var routeId = await context.Routes.Select(x => x.ID).FirstAsync();
        var customerPlaceInfo = new clsCustomerPlaceInfo
        {
            ID = request.CustomerPlaceInfoId,
            UserInfoId = request.CustomerId,
            CreatorId = _currentUserId,
            Name = request.Name,
            Address = request.Address,
            Lang = request.Lng,
            Lat = request.Lat,
            Metrazh = request.Metrazh,
            InsertDateTime = _now,
            PostalCode = "0",
            Phone = "0",
            OwnershipTypeId = rentalId,
            RouteId = routeId
        };
        context.CustomerPlaceInfo.Add(customerPlaceInfo);

        var customerPlaceInfoClass = new clsCustomerPlaceInfoClass()
        {

            CustomerPlaceInfoId = request.CustomerPlaceInfoId,
            ClassId = request.ClassId,
            IsActive = true,
            FromDate = _now,
            InsertDateTime = _now,
            CreatorId = _currentUserId,

        };
        context.CustomerPlaceInfoClasses.Add(customerPlaceInfoClass);
        clsCustomerPlaceInfoGuild customerPlaceInfoGuild = new clsCustomerPlaceInfoGuild()
        {

            CustomerPlaceInfoId = request.CustomerPlaceInfoId,
            CreatorId = _currentUserId,
            InsertDateTime = _now,
            GuildId = request.GuildId

        };
        context.CustomerPlaceInfoGuilds.Add(customerPlaceInfoGuild);
        await context.SaveChangesAsync();
    }
    private async Task UpdateCustomerPlaceInfo(RequestUpsertCustomerPlaceInfoForRacoDto request)
    {

        var getInfoCustomerPlaceInfo = await context.CustomerPlaceInfo
            .Include(x => x.CustomerPlaceInfoMoreInfoForApp)
            .Include(x => x.CustomerPlaceInfoClasses)
            .Include(x => x.CustomerPlaceInfoGuilds)
            .Include(x => x.CompanyInfo)
            .FirstOrDefaultAsync(c => c.ID == request.CustomerPlaceInfoId && c.UserInfoId == request.CustomerId);
        if (getInfoCustomerPlaceInfo != null)
        {
            getInfoCustomerPlaceInfo.Name = request.Name;
            getInfoCustomerPlaceInfo.Lang = request.Lng;
            getInfoCustomerPlaceInfo.Lat = request.Lat;
            getInfoCustomerPlaceInfo.Address = request.Address;
            getInfoCustomerPlaceInfo.Metrazh = request.Metrazh;
            getInfoCustomerPlaceInfo.UpdateDateTime = _now;
            getInfoCustomerPlaceInfo.UpdaterId = _currentUserId;
            #region UpdateClassAndGuildDisabledInPwa

            clsCustomerPlaceInfoClass customerPlaceInfoClass = getInfoCustomerPlaceInfo.CustomerPlaceInfoClasses.FirstOrDefault(x => x.IsActive == true);
            if (customerPlaceInfoClass != null)
            {
                customerPlaceInfoClass.IsActive = false;
                customerPlaceInfoClass.ToDate = _now;
            }
            context.CustomerPlaceInfoClasses.Add(new clsCustomerPlaceInfoClass()
            {
                ClassId = request.ClassId,
                CustomerPlaceInfoId = getInfoCustomerPlaceInfo.ID,
                CreatorId = _currentUserId,
                InsertDateTime = _now,
                IsActive = true,
            });

            foreach (var placeInfoGuild in getInfoCustomerPlaceInfo.CustomerPlaceInfoGuilds)
            {
                placeInfoGuild.IsDeleted = true;
                placeInfoGuild.DeleterId = _currentUserId;
                placeInfoGuild.RemoveDateTime = _now;
            }
            //فیلتر ثبت همزمان چند guildid با شرط اینکه isdelete یکی فقط false باشد اعمال نشده است
            context.CustomerPlaceInfoGuilds.Add(new clsCustomerPlaceInfoGuild()
            {
                GuildId = request.GuildId,
                CustomerPlaceInfoId = getInfoCustomerPlaceInfo.ID,
                CreatorId = _currentUserId,
                InsertDateTime = _now,

            });
            #endregion
            await context.SaveChangesAsync();
        }
    }

    private Task<bool> IsConfirmCustomerPlaceInfo(Guid customerPlaceInfoId)
    {
        return context.CustomerPlaceInfo.Where(u => u.ID == customerPlaceInfoId)
            .Select(x => x.Confirm)
            .FirstOrDefaultAsync();
    }

    #endregion
}