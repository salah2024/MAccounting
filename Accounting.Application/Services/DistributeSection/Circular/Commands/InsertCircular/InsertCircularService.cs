using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.DistributeSection.Circular.Commands.InsertCircular;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.DistributeSection.Circular.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons.Enums.Distribute;
using Accounting.Domain.Entities.Distribute;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DistributeSection.Circular.Commands.InsertCircular;

public class InsertCircularService : IInsertCircularService
{
    private readonly IDataBaseContext _context;
    private readonly IApplicationUserManager _userManager;
    private readonly IMapper _mapper;
    private readonly IDateTimeService _dateTimeService;

    public InsertCircularService(
        IDataBaseContext context,
        IApplicationUserManager userManager,
        IMapper mapper,
        IDateTimeService dateTimeService)
    {
        _context = context;
        _userManager = userManager;
        _mapper = mapper;
        _dateTimeService = dateTimeService;
    }

    public async Task<ResultDto<ResultInsertCircularDto>> ExecuteAsync(InsertCircularFrm reqFrm)
    {
        var result = new ResultDto<ResultInsertCircularDto>();

        // اگر آیدی دسته بندی وارد شده بود بررسی کن که این دسته بندی وجود دارد یا خیر
        // اگر آیدی مدل محصول وارد شده بود بررسی کن که این مدل محصول وجود دارد یا خیر
        // آیا آیدی گیرنده در جدول نقش ها وجود دارد یا خیر
        if (reqFrm.CategoryId != null && !await _context.Categories.AnyAsync(x => x.ID == reqFrm.CategoryId) ||
            reqFrm.ProductModelId != null && !await _context.ProductModels.AnyAsync(x => x.ID == reqFrm.ProductModelId) ||
            !await _context.Roles.AnyAsync(x => x.Id == reqFrm.ReceiverId))
        {
            return result;
        }

        // تاریخ شروع این بخشنامه باید در بازه زمانی سال مالی جاری باشد
        // تاریخ شروع این بخشنامه نباید کوچکتر از تاریخ شروع سال مالی جاری باشد
        // تاریخ شروع این بخشنامه نباید بزرگتر از تاریخ پایان سال مالی جاری باشد
        if (reqFrm.FromDate < ConstantKeys.CurrentFinancialYear.FromDate &&
            reqFrm.FromDate > ConstantKeys.CurrentFinancialYear.ToDate)
        {
            return result;
        }

        var now = _dateTimeService.GetDateTimeNow();
        var userId = _userManager.GetLoggedInUserId();
        var circularToAdd = _mapper.Map<clsCircular>(reqFrm);

        // اگر تاریخ پایان این بخشنامه بزرگتر از تاریخ پایان سال مالی جاری بود
        if (reqFrm.ToDate > ConstantKeys.CurrentFinancialYear.ToDate)
        {
            // تاریخ پایان میتواند بزرگتر از تاریخ پایان سال مالی جاری باشد
            var canToDateTimeBeOutOfFinancialYear = await
                _context.Settings
                    .Where(x => x.IsActive && now >= x.FromDate && now <= x.ToDate)
                    .Where(x => x.QuestionSetting.Abbreviation == "EDOOFY")
                    .Select(x => x.AnswerBool)
                    .SingleOrDefaultAsync();
            // تاریخ پایان بخشنامه نمیتواند بزرگتر از تاریخ پایان سال مالی جاری باشد
            if (canToDateTimeBeOutOfFinancialYear is null || !canToDateTimeBeOutOfFinancialYear.Value)
            {
                return result;
            }

            // افزودن این بخشنامه به جدول خارج از سال مالی
            _context.OutOfFinancialYear.Add(new clsOutOfFinancialYear()
            {
                TableName = "tblCirculars",
                IdValue = circularToAdd.ID,
                CreatorId = userId,
                InsertDateTime = now
            });
        }

        // آخرین کد بخشنامه
        var circularCode = await _context.Circulars
            .OrderByDescending(x => x.Code)
            .Select(x => x.Code)
            .FirstOrDefaultAsync();
        if (circularCode is default(int)) circularCode = 10_000;
        else circularCode++;

        circularToAdd.Code = circularCode;
        circularToAdd.InsertDateTime = now;
        // سال مالی جاری
        circularToAdd.FinancialYearId = ConstantKeys.CurrentFinancialYear.ID;
        circularToAdd.CreatorId = userId;
        // نباید مدل محصول و دسته بندی با هم مقدار داشته باشند
        if (reqFrm is { CategoryId: not null, ProductModelId: not null })
        {
            return result;
        }
        // اگر مدل محصول و دسته بندی نال باشند یعنی نوع این بخشنامه فاکتور است
        if (reqFrm.CategoryId is null && reqFrm.ProductModelId is null)
        {
            circularToAdd.CircularType = CircularType.Factor;
        }
        // اگر دسته بندی نال باشد یعنی نوع این بخشنامه محصول است
        else if (reqFrm.CategoryId is null)
        {
            circularToAdd.CircularType = CircularType.Product;
        }
        // در غیر اینصورت نوع این بخشنامه دسته بندی است
        else
        {
            circularToAdd.CircularType = CircularType.Category;
        }

        _context.Circulars.Add(circularToAdd);
        await _context.SaveChangesAsync();

        result.IsSuccess = true;
        result.Message = ConstantKeys.InsertDoneSuccessfully;
        result.Data = new ResultInsertCircularDto
        {
            Id = circularToAdd.ID
        };

        return result;
    }
}
