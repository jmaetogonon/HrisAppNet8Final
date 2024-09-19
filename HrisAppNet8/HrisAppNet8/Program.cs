global using HrisAppNet8.Data;
global using Microsoft.EntityFrameworkCore;
global using ShareLibrary.Interfaces.IAnnouncement;
global using ShareLibrary.Interfaces.IApplicantM;
global using ShareLibrary.Interfaces.IAssetMasterData;
global using ShareLibrary.Interfaces.IAssetMonitoring;
global using ShareLibrary.Interfaces.IAttendance;
global using ShareLibrary.Interfaces.IEmployee;
global using ShareLibrary.Interfaces.IMasterData;
global using ShareLibrary.Interfaces.ISettings.ForAttendance;
global using ShareLibrary.Interfaces.IStaticData;
global using ShareLibrary.Interfaces.IUser;
global using ShareLibrary.Models.AnnouncementM;
global using ShareLibrary.Models.ApplicantM;
global using ShareLibrary.Models.AssetMasterDataM;
global using ShareLibrary.Models.AssetMonitoringM.Accessory;
global using ShareLibrary.Models.AssetMonitoringM.Consumable;
global using ShareLibrary.Models.AssetMonitoringM.License;
global using ShareLibrary.Models.AssetMonitoringM.MainAss;
global using ShareLibrary.Models.AttendanceM;
global using ShareLibrary.Models.AttendanceM.AttendancesM;
global using ShareLibrary.Models.EmployeeM;
global using ShareLibrary.Models.EmployeeM.EducationM;
global using ShareLibrary.Models.MasterDataM;
global using ShareLibrary.Models.SettingsM;
global using ShareLibrary.Models.StaticDataM;
global using ShareLibrary.Models.UserM;
global using ShareLibrary.Models.UserM.AuditLogM;
using HrisAppNet8.Client.GlobalService;
using HrisAppNet8.Client.Services.ExportExcelS;
using HrisAppNet8.Components;
using HrisAppNet8.Controllers.AssetMonitoringC;
using HrisAppNet8.Controllers.EmployeeC;
using HrisAppNet8.Implementations.AnnouncementR;
using HrisAppNet8.Implementations.ApplicantR;
using HrisAppNet8.Implementations.AssetMasterDataR;
using HrisAppNet8.Implementations.AssetMonitoringR;
using HrisAppNet8.Implementations.AttendaceR;
using HrisAppNet8.Implementations.EmployeeR;
using HrisAppNet8.Implementations.MasterDataR;
using HrisAppNet8.Implementations.SettingsR.AttendanceSettingsRepo;
using HrisAppNet8.Implementations.StaticDataR;
using HrisAppNet8.Implementations.UserR;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.FluentUI.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components.Components.Tooltip;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddScoped(http => new HttpClient
{
    BaseAddress = new Uri(builder.Configuration.GetSection("BaseAddress").Value!)
});


builder.Services.AddDbContext<DataContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddAuthorization();
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(option =>
    {
        option.Cookie.Name = "hris_authorize";
        option.LoginPath = "/";
        //option.Cookie.MaxAge = TimeSpan.FromMinutes(10);
        option.AccessDeniedPath = "/access-error";
    });




builder.Services.AddFluentUIComponents();
builder.Services.AddDataGridEntityFrameworkAdapter();

builder.Services.AddServerSideBlazor().AddCircuitOptions(option => { option.DetailedErrors = true; }); //DETAILED ERRORS NA YAWA!

builder.Services.AddControllers();

builder.Services.AddSingleton<TableCons>();
builder.Services.AddSingleton<TokenCons>();

builder.Services.AddScoped<IDialogService, DialogService>();
builder.Services.AddScoped<IToastService, ToastService>();
builder.Services.AddScoped<ITooltipService, TooltipService>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IKeyCodeService, KeyCodeService>();
builder.Services.AddScoped<GlobalState>();
builder.Services.AddScoped<LibraryConfiguration>();

builder.Services.AddScoped<IArea, AreaRepo>();
builder.Services.AddScoped<IDivision, DivisionRepo>();
builder.Services.AddScoped<IDepartment, DepartmentRepo>();
builder.Services.AddScoped<ISection, SectionRepo>();
builder.Services.AddScoped<IPosition, PositionRepo>();
builder.Services.AddScoped<IUom, UOMRepo>();
builder.Services.AddScoped<IVendor, VendorRepo>();

builder.Services.AddScoped<IAnnouncementM, AnnouncementRepo>();

builder.Services.AddScoped<IEmployeeM, EmployeeRepo>();
builder.Services.AddScoped<IEmployeeEduc, EmployeeEducRepo>();

builder.Services.AddScoped<IStaticData, StaticDataRepo>();

builder.Services.AddScoped<IAssetType, AssetTypeRepo>();
builder.Services.AddScoped<IAssetCategory, AssetCategoryRepo>();
builder.Services.AddScoped<IAssetSubCategory, AssetSubCategoryRepo>();
builder.Services.AddScoped<IAssetSubCategory2, AssetSubCategory2Repo>();
builder.Services.AddScoped<IAccessoryAsset, AccessoryAssetRepo>();
builder.Services.AddScoped<ILicenseAsset, LicenseAssetRepo>();
builder.Services.AddScoped<IConsumableAsset, ConsumableRepo>();

builder.Services.AddScoped<IMainAsset, MainAssetRepo>();

builder.Services.AddScoped<IAttendanceSettings, AttendanceSettingRepo>();

builder.Services.AddScoped<GClaimService>();
builder.Services.AddTransient<GlobalConfService>();

builder.Services.AddTransient<ExportExcelPackage>();

builder.Services.AddScoped<IUserM, UserRepo>();

builder.Services.AddScoped<IAttendanceM, AttendanceRepo>();

builder.Services.AddScoped<IApplicant, ApplicantRepo>();
builder.Services.AddScoped<IApplicantEduc, ApplicantEducRepo>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.MapControllers();
//app.MapBlazorHub();
app.UseHttpsRedirection();


app.UseStaticFiles();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(HrisAppNet8.Client._Imports).Assembly);

app.Run();