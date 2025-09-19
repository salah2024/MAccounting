using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetVisitorDailySales;
using Accounting.Domain.Entities.SellFactor;
using AutoMapper;
using System.Globalization;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetConfirmedFactorsForOutgoingRemittance;

namespace Accounting.Application.Mappings.SellFactor;

public class SellFactorMappingProfile : Profile
{
    public SellFactorMappingProfile()
    {
        Guid userLanguageId = default;
        CreateMap<clsSellFactor, GetFactorForVisitorDailySalesDto>()
            .ForMember(dest => dest.CustomerFullName,
                options =>
                    options.MapFrom(src => src.UserBuyer.FirstName + " " + src.UserBuyer.LastName))
            .ForMember(dest => dest.PayType,
                options =>
                    options.MapFrom(src => src.SellFactorPayingType.BaseInfoTranslates
                        .Where(bt => bt.LanguageId == userLanguageId)
                        .Select(bt => bt.Name).FirstOrDefault() ?? src.SellFactorPayingType.Name))
            .ForMember(dest => dest.Price,
                options =>
                    options.MapFrom(src => src.AllPrice))
            .ForMember(dest => dest.RowCount,
                options =>
                    options.MapFrom(src => src.ProductModelSellFactors.Count))
            .ForMember(dest => dest.ItemCount,
                options =>
                    options.MapFrom(src => src.AllCount))
            .AfterMap((src, dest) =>
            {
                dest.InsertDateTime = ConvertToPersianDate(src.InsertDateTime);
            });

        CreateMap<clsSellFactor, GetFactorForOutgoingRemittanceDto>()
            .ForMember(dest => dest.CustomerFullName,
                options =>
                    options.MapFrom(src => src.UserBuyer.FirstName + " " + src.UserBuyer.LastName))
            .ForMember(dest => dest.PayType,
                options =>
                    options.MapFrom(src => src.SellFactorPayingType.BaseInfoTranslates
                        .Where(bt => bt.LanguageId == userLanguageId)
                        .Select(bt => bt.Name).FirstOrDefault() ?? src.SellFactorPayingType.Name))
            .ForMember(dest => dest.Price,
                options =>
                    options.MapFrom(src => src.AllPrice))
            .ForMember(dest => dest.RowCount,
                options =>
                    options.MapFrom(src => src.ProductModelSellFactors.Count))
            .ForMember(dest => dest.ItemCount,
                options =>
                    options.MapFrom(src => src.AllCount))
            .AfterMap((src, dest) =>
            {
                dest.InsertDateTime = ConvertToPersianDate(src.InsertDateTime);
            });
    }
    private string ConvertToPersianDate(DateTime date)
    {
        PersianCalendar persianCalendar = new PersianCalendar();
        int year = persianCalendar.GetYear(date);
        int month = persianCalendar.GetMonth(date);
        int day = persianCalendar.GetDayOfMonth(date);

        return $"{year}/{month:D2}/{day:D2}";
    }
}