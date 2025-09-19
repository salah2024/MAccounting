using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Distribute;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductModelUnit;
using Accounting.Application.Services.DistributeSection.Circular.Queries.GetAllCircular;
using Accounting.Application.Services.DistributeSection.CircularStep.Forms;
using Accounting.Application.Services.DistributeSection.CircularStep.Queries.GetAllCircularStep;
using Accounting.Application.Services.DistributeSection.CircularStep.Queries.GetCircularStepWithId;
using Accounting.Application.Services.OtherSection.FacadPattern.Distribute;
using Accounting.Common.Dto.DistributeSection.Circular;
using Accounting.Domain.Entities.Commons.Enums.Distribute;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Distribute;

/// <summary>
/// کنترلر پله بخشنامه
/// </summary>
[Route("api/[controller]/[action]")]
[ApiController]
public class CircularStepController : ControllerBase
{
    private readonly ICircularStepFacade _circularStepFacade;
    private readonly IProductModelUnitFacade _productModelUnitFacade;
    private readonly IBaseInfoFacad _baseInfoFacad;
    private readonly IMapper _mapper;

    public CircularStepController(
        ICircularStepFacade circularStepFacade,
        IBaseInfoFacad baseInfoFacad,
        IProductModelUnitFacade productModelUnitFacade,
        IMapper mapper)
    {
        _circularStepFacade = circularStepFacade;
        _baseInfoFacad = baseInfoFacad;
        _productModelUnitFacade = productModelUnitFacade;
        _mapper = mapper;
    }

    /// <summary>
    /// گرفتن دیتای اولیه برای صفحه افزودن پله بخشنامه
    /// </summary>
    /// <param name="circularId"></param>
    /// <returns></returns>
    [HttpGet]
    public async Task<IActionResult> GetFirstDataForAdd(Guid circularId)
    {
        var circular = await _circularStepFacade.GetCircularDataForInsertCircularStepService.ExecuteAsync(circularId);
        if (circular is null)
        {
            return NotFound();
        }

        var result = new ShowCreateCircularDto
        {
            CircularType = circular.CircularType
        };

        if (circular.CircularType == CircularType.Product)
        {
            result.Units =
                await _productModelUnitFacade.GetUnitsByProductModelIdService.ExecuteAsync(circular.ProductModelId);
        }
        else
        {
            result.Units = await _baseInfoFacad.GetAllUnitsInDictionaryService.ExecuteAsync();
        }

        return Ok(result);
    }

    /// <summary>
    /// ایجاد یک پله بخشنامه جدید
    /// نوع فروش تعدادی
    /// نوع جایزه محصول
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> CreateStepWithNumbersAndPrizes(InsertCircularStepWithNumbersAndPrizesFrm request)
    {
        var dtoToAdd = _mapper.Map<MainInsertCircularStepDto>(request);
        dtoToAdd.SellType = SellType.Numbers;
        dtoToAdd.PrizeType = PrizeType.Product;
        var result = await _circularStepFacade.InsertCircularStepService.ExecuteAsync(dtoToAdd);
        return Ok(result);
    }

    /// <summary>
    /// ویرایش پله بخشنامه
    /// نوع فروش تعدادی
    /// نوع جایزه محصول
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPut]
    public async Task<IActionResult> UpdateStepWithNumbersAndPrizes(UpdateCircularStepWithNumbersAndPrizesFrm request)
    {
        var dtoToUpdate = _mapper.Map<MainUpdateCircularStepDto>(request);
        dtoToUpdate.SellType = SellType.Numbers;
        dtoToUpdate.PrizeType = PrizeType.Product;
        var result = await _circularStepFacade.UpdateCircularStepService.ExecuteAsync(dtoToUpdate);
        return Ok(result);
    }

    /// <summary>
    /// ایجاد یک پله بخشنامه جدید
    /// نوع فروش تعدادی
    /// نوع جایزه تخفیف
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> CreateStepWithNumbersAndDiscount(InsertCircularStepWithNumbersAndDiscountFrm request)
    {
        var dtoToAdd = _mapper.Map<MainInsertCircularStepDto>(request);
        dtoToAdd.SellType = SellType.Numbers;
        dtoToAdd.PrizeType = PrizeType.Discount;
        var result = await _circularStepFacade.InsertCircularStepService.ExecuteAsync(dtoToAdd);
        return Ok(result);
    }


    /// <summary>
    /// ویرایش پله بخشنامه
    /// نوع فروش تعدادی
    /// نوع جایزه تخفیف
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPut]
    public async Task<IActionResult> UpdateStepWithNumbersAndDiscount(UpdateCircularStepWithNumbersAndDiscountFrm request)
    {
        var dtoToUpdate = _mapper.Map<MainUpdateCircularStepDto>(request);
        dtoToUpdate.SellType = SellType.Numbers;
        dtoToUpdate.PrizeType = PrizeType.Discount;
        var result = await _circularStepFacade.UpdateCircularStepService.ExecuteAsync(dtoToUpdate);
        return Ok(result);
    }


    /// <summary>
    /// ایجاد یک پله بخشنامه جدید
    /// نوع فروش تعدادی
    /// نوع جایزه فرجه پرداخت
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> CreateStepWithNumbersAndPaymentDeadLineDaysCount(InsertCircularStepWithNumbersAndPaymentDeadLineDaysCountFrm request)
    {
        var dtoToAdd = _mapper.Map<MainInsertCircularStepDto>(request);
        dtoToAdd.SellType = SellType.Numbers;
        dtoToAdd.PrizeType = PrizeType.PaymentDeadLine;
        var result = await _circularStepFacade.InsertCircularStepService.ExecuteAsync(dtoToAdd);
        return Ok(result);
    }


    /// <summary>
    /// ویرایش پله بخشنامه
    /// نوع فروش تعدادی
    /// نوع جایزه فرجه پرداخت
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPut]
    public async Task<IActionResult> UpdateStepWithNumbersAndPaymentDeadLineDaysCount(UpdateCircularStepWithNumbersAndPaymentDeadLineDaysCountFrm request)
    {
        var dtoToUpdate = _mapper.Map<MainUpdateCircularStepDto>(request);
        dtoToUpdate.SellType = SellType.Numbers;
        dtoToUpdate.PrizeType = PrizeType.Discount;
        var result = await _circularStepFacade.UpdateCircularStepService.ExecuteAsync(dtoToUpdate);
        return Ok(result);
    }


    /// <summary>
    /// ایجاد یک پله بخشنامه جدید
    /// نوع فروش مبلغ
    /// نوع جایزه کالا
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> CreateStepWithPriceAndPrizes([FromBody] InsertCircularStepWithPriceAndPrizes request)
    {
        var dtoToAdd = _mapper.Map<MainInsertCircularStepDto>(request);
        dtoToAdd.SellType = SellType.Price;
        dtoToAdd.PrizeType = PrizeType.Product;
        var result = await _circularStepFacade.InsertCircularStepService.ExecuteAsync(dtoToAdd);
        return Ok(result);
    }

    /// <summary>
    /// ویرایش پله بخشنامه
    /// نوع فروش مبلغ
    /// نوع جایزه کالا
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPut]
    public async Task<IActionResult> UpdateStepWithPriceAndPrizes(UpdateCircularStepWithPriceAndPrizesFrm request)
    {
        var dtoToUpdate = _mapper.Map<MainUpdateCircularStepDto>(request);
        dtoToUpdate.SellType = SellType.Numbers;
        dtoToUpdate.PrizeType = PrizeType.Discount;
        var result = await _circularStepFacade.UpdateCircularStepService.ExecuteAsync(dtoToUpdate);
        return Ok(result);
    }



    /// <summary>
    /// ایجاد یک پله بخشنامه جدید
    /// نوع فروش مبلغ
    /// نوع جایزه تخفیف
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> CreateStepWithPriceAndDiscount(InsertCircularStepWithPriceAndDiscount request)
    {
        var dtoToAdd = _mapper.Map<MainInsertCircularStepDto>(request);
        dtoToAdd.SellType = SellType.Price;
        dtoToAdd.PrizeType = PrizeType.Discount;
        var result = await _circularStepFacade.InsertCircularStepService.ExecuteAsync(dtoToAdd);
        return Ok(result);
    }

    /// <summary>
    /// ویرایش پله بخشنامه
    /// نوع فروش مبلغ
    /// نوع جایزه تخفیف
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPut]
    public async Task<IActionResult> UpdateStepWithPriceAndDiscount(UpdateCircularStepWithPriceAndDiscountFrm request)
    {
        var dtoToUpdate = _mapper.Map<MainUpdateCircularStepDto>(request);
        dtoToUpdate.SellType = SellType.Numbers;
        dtoToUpdate.PrizeType = PrizeType.Discount;
        var result = await _circularStepFacade.UpdateCircularStepService.ExecuteAsync(dtoToUpdate);
        return Ok(result);
    }

    /// <summary>
    /// ایجاد یک پله بخشنامه جدید
    /// نوع فروش مبلغ
    /// نوع جایزه فرجه پرداخت
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> CreateStepWithPriceAndPaymentDeadLineDaysCount(InsertCircularStepWithPriceAndPaymentDeadLineDaysCountFrm request)
    {
        var dtoToAdd = _mapper.Map<MainInsertCircularStepDto>(request);
        dtoToAdd.SellType = SellType.Numbers;
        dtoToAdd.PrizeType = PrizeType.PaymentDeadLine;
        var result = await _circularStepFacade.InsertCircularStepService.ExecuteAsync(dtoToAdd);
        return Ok(result);
    }


    /// <summary>
    /// ویرایش پله بخشنامه
    /// نوع فروش مبلغ
    /// نوع جایزه فرجه پرداخت
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPut]
    public async Task<IActionResult> UpdateStepWithPriceAndPaymentDeadLineDaysCount(UpdateCircularStepWithPriceAndPaymentDeadLineDaysCountFrm request)
    {
        var dtoToUpdate = _mapper.Map<MainUpdateCircularStepDto>(request);
        dtoToUpdate.SellType = SellType.Numbers;
        dtoToUpdate.PrizeType = PrizeType.Discount;
        var result = await _circularStepFacade.UpdateCircularStepService.ExecuteAsync(dtoToUpdate);
        return Ok(result);
    }



    [HttpPost]
    public async Task<IActionResult> GetAllCircularStep(RequestGetAllCircularStepDto request)
    {
        var result = await _circularStepFacade.getAllCircularStepService.GetAllCircularStep(request);
        return Ok(result);
    }


    [HttpPost]
    public async Task<IActionResult> GetCircularStepWithId(RequestGetCircularStepWithIdDto request)
    {
        var result = await _circularStepFacade.getCircularStepWithIdService.GetCircularStepWithId(request);
        return Ok(result);
    }
}