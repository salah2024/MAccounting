using Microsoft.AspNetCore.Mvc;
using Stimulsoft.Report;
using Stimulsoft.Base;
using Accounting.Application.Interface.OtherSection.FacadPattern.Document;
using Stimulsoft.Report.Export;
using Accounting.Application.Services.DocumentSection.Reports.AllBooks.Queries.ReportGetAllBooksWithAccountingheadId;
using Accounting.Application.Services.DocumentSection.Reports.DailyBooks.Queries.ReportDailyBooks;
using Accounting.Application.Services.DocumentSection.Reports.Persons.Queries.ReportGetAllPersonsAccount;
using Accounting.Application.Services.SellFactorSection.SellFactor.Reports.ReportSellFactor;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Reports.ReportStoreHouseReceipt;

namespace EndPoint.Accounting.Areas.Document.DocumentReports;
[Route("api/[controller]")]
[ApiController]
public class ReportController : ControllerBase
{
    private readonly IReportsFacad _reportsFacad;
    public ReportController(IReportsFacad reportsFacad)
    {
        _reportsFacad = reportsFacad;
        StiLicense.LoadFromString("6vJhGtLLLz2GNviWmUTrhSqnOItdDwjBylQzQcAOiHl2AD0gPVknKsaW0un+3PuM6TTcPMUAWEURKXNso0e5OJN40hxJjK5JbrxU+NrJ3E0OUAve6MDSIxK3504G4vSTqZezogz9ehm+xS8zUyh3tFhCWSvIoPFEEuqZTyO744uk+ezyGDj7C5jJQQjndNuSYeM+UdsAZVREEuyNFHLm7gD9OuR2dWjf8ldIO6Goh3h52+uMZxbUNal/0uomgpx5NklQZwVfjTBOg0xKBLJqZTDKbdtUrnFeTZLQXPhrQA5D+hCvqsj+DE0n6uAvCB2kNOvqlDealr9mE3y978bJuoq1l4UNE3EzDk+UqlPo8KwL1XM+o1oxqZAZWsRmNv4Rr2EXqg/RNUQId47/4JO0ymIF5V4UMeQcPXs9DicCBJO2qz1Y+MIpmMDbSETtJWksDF5ns6+B0R7BsNPX+rw8nvVtKI1OTJ2GmcYBeRkIyCB7f8VefTSOkq5ZeZkI8loPcLsR4fC4TXjJu2loGgy4avJVXk32bt4FFp9ikWocI9OQ7CakMKyAF6Zx7dJF1nZw");
    }

    [HttpPost]
    [Route("PrintAllBook")]
    public ActionResult PrintAllBook(RequestReportAllBooksWithAccountingheadIdDto Request)
    {
        var Result = _reportsFacad.reportGetAllBooksWithAccountingheadIdService.ReportGetAllBooksWithAccountingheadId(Request);

        if (Result.IsSuccess)
        {
            StiReport report = StiReport.CreateNewReport();
            MemoryStream stream;
            report.Load("PrintFiles/Report.mrt");
            report.RegData("dt", Result.Data);
            report.Render();
            byte[] buffer;
            stream = new MemoryStream();

            //report.ExportDocument(StiExportFormat.Word2007, stream);
            //buffer = stream.ToArray();
            //stream.Close();
            //return File(buffer, "application/vnd.openxmlformats-officedocument.wordprocessingml.document");


            var pdfSettings = new StiPdfExportSettings();
            report.ExportDocument(StiExportFormat.Pdf, stream, pdfSettings);
            buffer = stream.ToArray();
            stream.Close();
            return File(buffer, "application/pdf");
        }
        else
            return new JsonResult(Result.Message);
        //var excelSettings = new StiExcel2007ExportSettings();
        //// settings, if required

        //stream = new MemoryStream();
        //report.ExportDocument(StiExportFormat.Excel2007, stream, excelSettings);
        //buffer = stream.ToArray();
        //stream.Close();
        //return File(buffer, "application/vnd.ms-excel");

        //var htmlSettings = new StiHtmlExportSettings();
        //// settings, if required

        //stream = new MemoryStream();
        //report.ExportDocument(StiExportFormat.Html, stream, htmlSettings);
        //buffer = stream.ToArray();
        //stream.Close();
        //return File(buffer, "text/html");
        //return StiNetCoreViewer.GetReportResult(this, report);
    }

    [HttpPost]
    [Route("PrintDailyBooks")]
    public ActionResult PrintDailyBooks(RequestReportDailyBooksDto Request)
    {
        var Result = _reportsFacad.reportDailyBooksService.ReportDailyBooks(Request);
        if (Result.IsSuccess)
        {
            StiReport report = StiReport.CreateNewReport();
            MemoryStream stream;
            report.Load("PrintFiles/ReportDailyBooks.mrt");
            report.RegData("dt", Result.Data);
            report.Render();
            byte[] buffer;
            stream = new MemoryStream();

            //report.ExportDocument(StiExportFormat.Word2007, stream);
            //buffer = stream.ToArray();
            //stream.Close();
            //return File(buffer, "application/vnd.openxmlformats-officedocument.wordprocessingml.document");


            var pdfSettings = new StiPdfExportSettings();
            report.ExportDocument(StiExportFormat.Pdf, stream, pdfSettings);
            buffer = stream.ToArray();
            stream.Close();
            return File(buffer, "application/pdf");
        }
        else
            return new JsonResult(Result.Message);
        //var excelSettings = new StiExcel2007ExportSettings();
        //// settings, if required

        //stream = new MemoryStream();
        //report.ExportDocument(StiExportFormat.Excel2007, stream, excelSettings);
        //buffer = stream.ToArray();
        //stream.Close();
        //return File(buffer, "application/vnd.ms-excel");

        //var htmlSettings = new StiHtmlExportSettings();
        //// settings, if required

        //stream = new MemoryStream();
        //report.ExportDocument(StiExportFormat.Html, stream, htmlSettings);
        //buffer = stream.ToArray();
        //stream.Close();
        //return File(buffer, "text/html");
        //return StiNetCoreViewer.GetReportResult(this, report);
    }

    [HttpPost]
    [Route("PrintAllPersonsAccount")]
    public ActionResult PrintAllPersonsAccount(RequestReportAllPersonsAccountDto Request)
    {
        var Result = _reportsFacad.reportGetAllPersonsAccountService.ReportGetAllPersonsAccount(Request);
        if (Result.IsSuccess)
        {
            StiReport report = StiReport.CreateNewReport();
            MemoryStream stream;
            report.Load("PrintFiles/ReportAllPersonsAccount.mrt");
            report.RegData("dt", Result.Data);
            report.Render();
            byte[] buffer;
            stream = new MemoryStream();

            //report.ExportDocument(StiExportFormat.Word2007, stream);
            //buffer = stream.ToArray();
            //stream.Close();
            //return File(buffer, "application/vnd.openxmlformats-officedocument.wordprocessingml.document");


            var pdfSettings = new StiPdfExportSettings();
            report.ExportDocument(StiExportFormat.Pdf, stream, pdfSettings);
            buffer = stream.ToArray();
            stream.Close();
            return File(buffer, "application/pdf");
        }
        else
            return new JsonResult(Result.Message);
        //var excelSettings = new StiExcel2007ExportSettings();
        //// settings, if required

        //stream = new MemoryStream();
        //report.ExportDocument(StiExportFormat.Excel2007, stream, excelSettings);
        //buffer = stream.ToArray();
        //stream.Close();
        //return File(buffer, "application/vnd.ms-excel");

        //var htmlSettings = new StiHtmlExportSettings();
        //// settings, if required

        //stream = new MemoryStream();
        //report.ExportDocument(StiExportFormat.Html, stream, htmlSettings);
        //buffer = stream.ToArray();
        //stream.Close();
        //return File(buffer, "text/html");
        //return StiNetCoreViewer.GetReportResult(this, report);
    }

    [HttpPost]
    [Route("PrintSellFactor")]
    public ActionResult PrintSellFactor(ReportGetAllSellFactorDto Request)
    {
        var Result = _reportsFacad.reportSellFactorService.GetAllSellFactor(Request);
        if (Result.IsSuccess)
        {
            StiReport report = StiReport.CreateNewReport();
            MemoryStream stream;
            report.Load("PrintFiles/ReportSellFactor.mrt");
            report.RegData("dt", Result.Data);
            report.RegData("dtPM", Result.Data.lstPMInSF);
            //report.RegData("LstPayingTypeMixed", Result.Data.LstPayingTypeMixed);
            report.RegData("lstAHPTM", Result.Data.LstAccountingHeadForPayingTypeMixed);
            report.RegData("lstAccountingHeadForSellFactor", Result.Data.lstAccountingHeadForSellFactor);
            report.RegData("LstChequePaperForPayingTypeMixed", Result.Data.LstChequePaperForPayingTypeMixed);
            report.RegData("lstSellFactorChequePaper", Result.Data.lstSellFactorChequePaper);
            report.Render();
            byte[] buffer;
            stream = new MemoryStream();

            //report.ExportDocument(StiExportFormat.Word2007, stream);
            //buffer = stream.ToArray();
            //stream.Close();
            //return File(buffer, "application/vnd.openxmlformats-officedocument.wordprocessingml.document");

            //var htmlSettings = new StiHtmlExportSettings();
            //report.ExportDocument(StiExportFormat.Html, stream, htmlSettings);
            //buffer = stream.ToArray();
            //stream.Close();
            //return File(buffer, "text/html");

            var pdfSettings = new StiPdfExportSettings();
            report.ExportDocument(StiExportFormat.Pdf, stream, pdfSettings);
            buffer = stream.ToArray();
            stream.Close();
            return File(buffer, "application/pdf");
        }
        else
            return new JsonResult(Result.Message);

        //var excelSettings = new StiExcel2007ExportSettings();
        //// settings, if required

        //stream = new MemoryStream();
        //report.ExportDocument(StiExportFormat.Excel2007, stream, excelSettings);
        //buffer = stream.ToArray();
        //stream.Close();
        //return File(buffer, "application/vnd.ms-excel");

        //var htmlSettings = new StiHtmlExportSettings();
        //// settings, if required

        //stream = new MemoryStream();
        //report.ExportDocument(StiExportFormat.Html, stream, htmlSettings);
        //buffer = stream.ToArray();
        //stream.Close();
        //return File(buffer, "text/html");
        //return StiNetCoreViewer.GetReportResult(this, report);
    }

    [HttpPost]
    [Route("PrintStoreHouseReceipt")]
    public ActionResult PrintStoreHouseReceipt(RequestReportStoreHouseReceiptDto Request)
    {
        var Result = _reportsFacad.reportStoreHouseReceiptService.GetStoreHouseReceipt(Request);
        if (Result.IsSuccess)
        {
            StiReport report = StiReport.CreateNewReport();
            MemoryStream stream;
            report.Load("PrintFiles/ReportStorehouseReciept.mrt");
            report.RegData("dt", Result.Data);
            report.RegData("dtPM", Result.Data.lstPM);
            report.RegData("dtPM", Result.Data.lstPM);
            report.RegData("lstAHPTM", Result.Data.lstAccountingHeadForPayingTypeMix);
            report.RegData("lstAccountingHeadForStoreHouseReceipt", Result.Data.lstAccountingHeadForStoreHouseReceipt);
            report.RegData("lstChequePaperForPayingTypeMixed", Result.Data.lstChequePaperForPayingTypeMixed);
            report.RegData("lstStorehouseReceiptChequePaper", Result.Data.lstStorehouseReceiptChequePaper);
            
            report.Render();
            byte[] buffer;
            stream = new MemoryStream();

            //report.ExportDocument(StiExportFormat.Word2007, stream);
            //buffer = stream.ToArray();
            //stream.Close();
            //return File(buffer, "application/vnd.openxmlformats-officedocument.wordprocessingml.document");


            var pdfSettings = new StiPdfExportSettings();
            report.ExportDocument(StiExportFormat.Pdf, stream, pdfSettings);
            buffer = stream.ToArray();
            stream.Close();
            return File(buffer, "application/pdf");
        }
        else
            return new JsonResult(Result.Message);

        //var excelSettings = new StiExcel2007ExportSettings();
        //// settings, if required

        //stream = new MemoryStream();
        //report.ExportDocument(StiExportFormat.Excel2007, stream, excelSettings);
        //buffer = stream.ToArray();
        //stream.Close();
        //return File(buffer, "application/vnd.ms-excel");

        //var htmlSettings = new StiHtmlExportSettings();
        //// settings, if required

        //stream = new MemoryStream();
        //report.ExportDocument(StiExportFormat.Html, stream, htmlSettings);
        //buffer = stream.ToArray();
        //stream.Close();
        //return File(buffer, "text/html");
        //return StiNetCoreViewer.GetReportResult(this, report);
    }

}
