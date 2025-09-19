using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.DependencyInjection;
using Accounting.Common.Dto.Settings;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Identity;
using Accounting.Infrastructure.Ioc;
using Accounting.Persistence.Context;
using Accounting.Persistence.IdentityServices;
using DbLogger.Core;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
//builder.Services.Configure<SiteSettings>(builder.Configuration.Bind);
builder.Services.Configure<SiteSettings>(options => builder.Configuration.Bind(options));
builder.Services.AddCustomIdentityServices(builder.Configuration);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddProgressiveWebApp();

builder.Services.AddDbLogger(option =>
{
    option.logLevel = LogLevel.Warning;
    option.Path = "DbLogs";
    option.ApplicationName = "AccountingSystem";
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AccessDeniedPath).AddCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

//SetConstantValues(app);

app.Run();


// قرار دادن یکسری آیدی های خاص در متغیر های ایستا که در همه جای پروژه به آنها دسترسی داشته باشیم
//void SetConstantValues(IApplicationBuilder app)
//{
//    app.ApplicationServices.RunScopedService<IHttpContextAccessor, IDataBaseContext>((_httpContextAccessor, _context) =>
//    {
//        Guid? _UserId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
//        if (_UserId != null)
//        {
//            List<Guid> lstGuildIds = _context.CustomerPlaceInfoGuilds.Include(x => x.CustomerPlaceInfo).Where(x => x.CustomerPlaceInfo.UserInfoId == _UserId).Select(x => x.GuildId).ToList();
//            ConstantKeys.GuildIds = lstGuildIds;
//        }
//    });
//}