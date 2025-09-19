using Accounting.Common.Dto.Settings;
using Accounting.Infrastructure.Ioc;
using DbLogger.Core;
using EndPoint.Accounting.Resource;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.IdentityModel.Tokens;
using System.Globalization;
using System.Reflection;
using System.Text;
using Accounting.Application;
using Microsoft.OpenApi.Models;
using EndPoint.Accounting.Filters;
using Swashbuckle.AspNetCore.SwaggerUI;
using Accounting.Application.Mappings.Salary;
using Microsoft.Extensions.FileProviders;
using Accounting.Application.Services.Initialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//

builder.Services.AddControllers().AddJsonOptions(options =>
{
    //options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddMemoryCache();
builder.Services.AddSwaggerGen();
builder.Services.AddMvc(options =>
{
    options.Filters.Add(typeof(CheckFinancialYearAttribute));
    //options.Filters.Add(typeof(PermissionDynamic));
})
.AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
.AddDataAnnotationsLocalization(options =>
{
    options.DataAnnotationLocalizerProvider = (type, factory) =>
    {
        var assemblyName = new AssemblyName(typeof(ApplicationResource).GetTypeInfo().Assembly.FullName);
        return factory.Create("ApplicationResource", assemblyName.Name);
    };
});
//IConfigurationRoot configuration = new ConfigurationBuilder()
//            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
//            .AddJsonFile("appsettings.json")
//            .Build();
//string connectionString = "Data Source=DESKTOP-7BESJJS;Initial Catalog=AccountingSys;user id=sa;password=123456;";
builder.Services.Configure<SiteSettings>(builder.Configuration.Bind);
builder.Services.AddCustomIdentityServices(builder.Configuration);
builder.Services.AddControllersWithViews();
builder.Services.AddAutoMapper(typeof(PersonnelMappingProfile).Assembly);

//builder.Services.Initialize();

//var defaultConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");//.Replace("{dbName}", dbName);

#region Old add db context

//builder.Services.AddEntityFrameworkSqlServer().AddDbContext<DataBaseContext>((serviceProvider, option) =>
//{
//    //var httpContextAccessor = serviceProvider.GetRequiredService<IHttpContextAccessor>();
//    //var dbName = httpContextAccessor.HttpContext.Request.Headers["tenantId"].First();
//    //string DefaultConnection = clsGetConnectionString.GetCurrentConnectionString(DefaultConnection1);
//    option.UseSqlServer(defaultConnectionString);
//});

#endregion

builder.Services.AddLocalization(option => option.ResourcesPath = "Resource");
builder.Services.AddSingleton<LocalizationService>();

#region Jwt

builder.Services.AddAuthentication(Options =>
{
    Options.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;
    Options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    Options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(configureOptions =>
{
    configureOptions.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidIssuer = "localhost",
        ValidAudience = "localhost",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("{16D9BBF8-FA00-4D89-9BB5-99610E95BA70}")),
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true
    };
    configureOptions.SaveToken = true; //httpcontext.gettokenAsync ra mitavan be shart true bodan in mored gereft
    configureOptions.Events = new JwtBearerEvents()
    {
        OnAuthenticationFailed = context =>
        {
            /////
            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            return Task.CompletedTask;
        },
        OnChallenge = context =>
        {
            return Task.CompletedTask;
        },
        OnMessageReceived = context =>
        {
            return Task.CompletedTask;
        },
        OnForbidden = context =>
        {
            return Task.CompletedTask;
        },

    };
});


builder.Services.AddCors(options =>
{
    options.AddPolicy("EnableCors", configurePolicy =>
    {
        configurePolicy.AllowAnyOrigin()// access another
            .AllowAnyHeader()// in http header set mishavad
            .AllowAnyMethod();// in all method
                              //AllowCredentials()//.AllowCredentials() //  ssl
                              //.Build();// besaz
    });
});
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "پخش کاردانی", Version = "v1" });

    // تنظیم توکن برای متد‌های محافظت شده
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] { }
        }
    });
    options.OperationFilter<AuthorizeCheckOperationFilter>();
});
#endregion


var supportedCultures = new List<CultureInfo>()
{
    new CultureInfo("fa-IR"),
    new CultureInfo("en-US"),
    new CultureInfo("ku-IR"),
};

builder.Services.AddDbLogger(option =>
{
    option.logLevel = LogLevel.Critical;
    option.Path = "DbLogs";
    option.ApplicationName = "AccountingSystem";
});

builder.Services.AddSingleton<ConstantKeysInitializer>();
var webApp = builder.Build();

using (var scope = webApp.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<ConstantKeysInitializer>();
    initializer.Initialize();
}


// قرار دادن یکسری آیدی های خاص در متغیر های ایستا که در همه جای پروژه به آنها دسترسی داشته باشیم
//builder.Services.AddScoped<ConstantKeysInitializer>();
//using (var scope = webApp.Services.CreateScope())
//{
//    var initializer = scope.ServiceProvider.GetRequiredService<ConstantKeysInitializer>();
//    initializer.Initialize();
//}


//ConstantKeysInitializer.Initialize();

webApp.UseDeveloperExceptionPage();

//using var scope = app.Services.CreateScope();
//var context = scope.ServiceProvider.GetRequiredService<DataBaseContext>();
//context.Database.EnsureCreated();

//app.UsemidCheckUserHasPermissionForCurrentTask();

//var options = new RequestLocalizationOptions()
//{
//    DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture("fa-IR"),
//    SupportedCultures = supportedCultures,
//    SupportedUICultures = supportedCultures,
//    RequestCultureProviders = new List<IRequestCultureProvider>()
//    {
//        new QueryStringRequestCultureProvider(),
//        new CookieRequestCultureProvider()
//    }
//};
//webApp.UseRequestLocalization(options);
// Configure the HTTP request pipeline.
if (webApp.Environment.IsDevelopment())
{

}
webApp.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "Medias")),
    RequestPath = "/Medias"

});
webApp.UseSwagger();
webApp.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "پخش کاردانی");
    c.RoutePrefix = "swagger";
    c.ConfigObject = new ConfigObject
    {
        ShowCommonExtensions = true
    };
});
webApp.UseCors("EnableCors");
//app.UseCors("EnableCors");

/// <summary>
/// middleware 
/// ãÑÈæØ Èå ÇÓÊÝÇÏå
/// logger
/// </summary>
//webApp.UseDbLogger();

webApp.UseHttpsRedirection();
webApp.UseRouting();
webApp.UseAuthentication();
webApp.UseAuthorization();
webApp.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

ConfigureDatabase(webApp);

//await SetConstantValues(webApp);


webApp.Run();

void ConfigureDatabase(IApplicationBuilder app)
{
    app.ApplicationServices.InitializeDb();
}


// قرار دادن یکسری آیدی های خاص در متغیر های ایستا که در همه جای پروژه به آنها دسترسی داشته باشیم
//async Task SetConstantValues(IApplicationBuilder app)
//{

//    app.ApplicationServices.RunScopedService<IDataBaseContext>(dbContext =>
//    {
//    var now = DateTime.Now;
//    //var roles = dbContext.Roles.ToList();
//    // Visitor role id
//    var iran = dbContext.ProvinceCities.SingleOrDefault(x => x.Name == "Iran");
//    if (iran != null)
//    {
//        ConstantKeys.IranId = iran.ID;
//    }


//        //var visitorRole = roles.SingleOrDefault(x => x.NormalizedName == "VISITOR");
//        //if (visitorRole != null)
//        //{
//        //    ConstantKeys.VisitorRoleId = visitorRole.Id;
//        //}
//        //ConstantKeys.DistributorRoleId = roles.Single(x => x.NormalizedName == "DISTRIBUTOR").Id;
//        //ConstantKeys.DriverRoleId = roles.Single(x => x.NormalizedName == "DRIVER").Id;
//        //ConstantKeys.CustomerRoleId = roles.Single(x => x.NormalizedName == "CUSTOMER").Id;


//        var rolesDict = dbContext.Roles.AsNoTracking().ToDictionary(r => r.NormalizedName, r => r.Id);
//        rolesDict.TryGetValue("VISITOR", out ConstantKeys.VisitorRoleId);
//        rolesDict.TryGetValue("DISTRIBUTOR", out ConstantKeys.DistributorRoleId);
//        rolesDict.TryGetValue("DRIVER", out ConstantKeys.DriverRoleId);
//        rolesDict.TryGetValue("CUSTOMER", out ConstantKeys.CustomerRoleId);

//        // English language id
//        ConstantKeys.EnglishLanguageId = dbContext.BaseInfos.Where(x => x.BaseInfoType.Name == "Language")
//            .Single(x => x.Name == "en-US").ID;
//        ConstantKeys.PersianLanguageId = dbContext.BaseInfos.Where(x => x.BaseInfoType.Name == "Language")
//            .Single(x => x.Name == "fa-IR").ID;
//        // Current financial year




//        //var valueTypes = dbContext.BaseInfoTypes
//        //    .Include(x => x.BaseInfos)
//        //    .Single(x => x.Name == "ValueType");
//        //ConstantKeys.BaseInfoCurrentSystemCurrencyId = valueTypes.BaseInfos.Single(x => x.Name == "Currency").ID;
//        //ConstantKeys.BaseInfoPercentId = valueTypes.BaseInfos.Single(x => x.Name == "%").ID;

//        var baseInfoTypes = dbContext.BaseInfoTypes.Include(x => x.BaseInfos).ToList();
//        var valueType = baseInfoTypes.SingleOrDefault(x => x.Name == "ValueType");
//        if (valueType != null)
//        {
//            ConstantKeys.BaseInfoCurrentSystemCurrencyId = valueType.BaseInfos.SingleOrDefault(x => x.Name == "Currency")?.ID ?? new Guid();
//            ConstantKeys.BaseInfoPercentId = valueType.BaseInfos.SingleOrDefault(x => x.Name == "%")?.ID ?? new Guid();
//        }


//        var currencySetting = dbContext.Settings.FirstOrDefault(x => x.QuestionSetting.Abbreviation == "CCCS");
//        ConstantKeys.CurrentSystemCurrency = currencySetting?.AnswerInBaseInfoId ??
//                                             dbContext.BaseInfos.FirstOrDefault(x => x.BaseInfoType.Name == "CurrencyType")?.ID ?? new Guid();


//        clsSetting? SettingCTATType = dbContext.Settings.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CTATType".ToUpper());
//        if (SettingCTATType != null)
//        {
//            clsBaseInfo? SettingCTATTypeAnswer = SettingCTATType.Answer;
//            if (SettingCTATTypeAnswer != null)
//                ConstantKeys.SystemTollAndTaxTypeName = SettingCTATTypeAnswer.Name;
//        }

//        clsSetting? SettingEToll = dbContext.Settings.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper());
//        if (SettingEToll != null)
//            ConstantKeys.SystemToll = SettingEToll.AnswerValue;

//        clsSetting? SettingETax = dbContext.Settings.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper());
//        if (SettingETax != null)
//        {
//            ConstantKeys.SystemTax = SettingETax.AnswerValue;
//        }

//        ConstantKeys.CurrentSystemCurrencyHasDecimal = dbContext.Settings
//                                                           .Where(x => x.ToDate == null)
//                                                           .Single(x => x.QuestionSetting.Abbreviation == "CCHD").AnswerBool
//                                                       ?? throw new Exception("Current currency has decimal doesn't have a data in database!");

//        var currentSystemCurrencyDecimalCount = dbContext.Settings
//            .Where(x => x.ToDate == null)
//            .Where(x => x.QuestionSetting.Abbreviation == "CCDC")
//            .Select(x => x.AnswerValue)
//            .SingleOrDefault();
//        if (currentSystemCurrencyDecimalCount != null)
//        {
//            ConstantKeys.CurrentSystemCurrencyDecimalCount = Convert.ToByte(currentSystemCurrencyDecimalCount.Value);//.ToString(CultureInfo.InvariantCulture));
//        }

//        ConstantKeys.CurrentFinancialYear = dbContext.FinancialYears
//            .SingleOrDefault(x => x.IsOpen && x.ToDate >= now);

//        ConstantKeys.DefaultSystemCalendarName = dbContext.Settings
//            .Single(x => x.QuestionSetting.Abbreviation == "DSCN")
//            .AnswerValueText;

//        ConstantKeys.DefaultSystemStartDayOfWeek = dbContext.Settings
//            .Single(x => x.QuestionSetting.Abbreviation == "DSSDOW")
//            .AnswerValueText;
//    });
//#if DEBUG
//        using var ping = new Ping();
//        try
//        {
//            var reply78 = await ping.SendPingAsync(ConstantKeys.JpIp, 5000);

//            if (reply78.Status == IPStatus.Success)
//            {
//                return;
//            }
//            var reply31 = await ping.SendPingAsync("31.25.133.149", 5000);
//            if (reply31.Status == IPStatus.Success)
//            {
//                ConstantKeys.JpIp = "31.25.133.149";
//            }
//        }
//        catch (Exception ex)
//        {
//            throw new Exception($"Can't send ping request! -> {ex.Message}");
//        }
//#endif
//}
