using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Brand.Commands.DeleteBrandMedia;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.Brand.Commands.DeleteBrandMedia;

public class DeleteBrandMediaService: IDeleteBrandMediaService
{
    private readonly IDataBaseContext _context;

    public DeleteBrandMediaService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteBrandMedia(RequestDeleteBrandMediaDto request)
    {
        var result = _context.BrandMedias.Include(x => x.Media)
            .FirstOrDefault(a => a.ID == request.BrandMediaId);
        if (result != null)
        {
            result.IsDeleted = true;
            result.RemoveDateTime = DateTime.Now;
            _context.SaveChanges();
            string strMessage = "Delete was successful";
            DeleteFizicalFiles(result.Media.FilePath, result.Media.FileName);
            if (result.Media.ContentType.ToLower() == "image/jpeg" || result.Media.ContentType.ToLower() == "image/bmp"
                                                                   || result.Media.ContentType.ToLower() == "image/png")
            {
                DeleteFizicalFiles(result.Media.FilePath + "/thumb", result.Media.FileName);
            }
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage
            };
        }
        else
        {
            string strMessage = "The record was not found";
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
    private void DeleteFizicalFiles(string DirectoryName, string FileName)
    {
        DirectoryInfo di = new DirectoryInfo(DirectoryName);
        foreach (FileInfo fi in di.GetFiles())
        {
            if (fi.Name == FileName)
            {
                fi.Delete();
            }
        }
    }
}