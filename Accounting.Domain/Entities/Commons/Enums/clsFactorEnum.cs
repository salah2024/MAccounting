namespace Accounting.Domain.Entities.Commons.Enums;

public class clsFactorEnum
{
    public enum FactorType
    {
        StoreHouseReciept = 1,
        SellFactor = 2,
        ReturnBack_StoreHouseReceipt = 3,
        ReturnBack_SellFactor = 4,
        GetCheque = 5, // گرفتن چک
        ChequeClearing = 6, // خواباندن چک
        ChequeCleared = 7, // وصول چک
        PayCheque = 8, // پرداخت چک
        PayChequeCleared = 9, // وصول چک پرداختی
        OpeningEntry = 10, // افتتاحیه
        SalaryAndInsurance = 11, // حقوق و بیمه
        Manual = 12, // دستی
    }

    public enum ProductModelStockBuySellType
    {
        Buy = 1,
        Sell = 2,
        Return_Sell = 3,
        Return_Buy = 4
    }
}