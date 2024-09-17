global using ShareLibrary.Models.EmployeeM;
global using ShareLibrary.Models.EmployeeM.DTOs;
global using ShareLibrary.Models.EmployeeM.EducationM;
global using ShareLibrary.Models.UserM.AuditLogM;
global using ShareLibrary.Models.AssetMonitoringM;
global using ShareLibrary.Models.AssetMasterDataM;
global using ShareLibrary.Models.AssetMonitoringM.License;
global using ShareLibrary.Models.AssetMonitoringM.Consumable;
global using ShareLibrary.Models.AssetMonitoringM.Accessory;
global using ShareLibrary.Models.AssetMonitoringM.MainAss;
global using ShareLibrary.Models.AnnouncementM;
global using ShareLibrary.Models.MasterDataM;
global using ShareLibrary.Models.StaticDataM;
global using ShareLibrary.Models.AttendanceM;
global using ShareLibrary.Models.UserM;
global using ShareLibrary.Models.UserM.DTO;
global using ShareLibrary.Models.SettingsM;
global using ShareLibrary.Models.AttendanceM.AttendancesM;
global using ShareLibrary.Models.ApplicantM;
global using Microsoft.AspNetCore.Components;
global using Microsoft.AspNetCore.Components.Forms;
global using Microsoft.FluentUI.AspNetCore.Components;
using HrisAppNet8.Client.GlobalService;
using HrisAppNet8.Client.Services.AnnouncementS;
using HrisAppNet8.Client.Services.AssetMasterDataS;
using HrisAppNet8.Client.Services.AssetMonitoringS;
using HrisAppNet8.Client.Services.EmployeeS;
using HrisAppNet8.Client.Services.ExportExcelS;
using HrisAppNet8.Client.Services.MasterDataS;
using HrisAppNet8.Client.Services.StaticDataS;
using HrisAppNet8.Client.Services.UserS;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.FluentUI.AspNetCore.Components.Components.Tooltip;
using ShareLibrary.Interfaces.IAnnouncement;
using ShareLibrary.Interfaces.IAssetMasterData;
using ShareLibrary.Interfaces.IAssetMonitoring;
using ShareLibrary.Interfaces.IEmployee;
using ShareLibrary.Interfaces.IMasterData;
using ShareLibrary.Interfaces.IStaticData;
using ShareLibrary.Interfaces.IUser;
using ShareLibrary.Interfaces.IAttendance;
using HrisAppNet8.Client.Services.AttendanceS;
using ShareLibrary.Interfaces.ISettings.ForAttendance;
using HrisAppNet8.Client.Services.SettingS.AttendanceSettingS;
using ShareLibrary.Interfaces.IApplicantM;
using HrisAppNet8.Client.Services.ApplicantS;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddDataGridEntityFrameworkAdapter(); 
builder.Services.AddOptions();
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();


builder.Services.AddScoped<GClaimService>();
builder.Services.AddTransient<GlobalConfService>();
builder.Services.AddSingleton<TableCons>();
builder.Services.AddSingleton<TokenCons>();

builder.Services.AddScoped<IDialogService, DialogService>();
builder.Services.AddScoped<IToastService, ToastService>();
builder.Services.AddScoped<ITooltipService, TooltipService>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IKeyCodeService, KeyCodeService>();
builder.Services.AddScoped<GlobalState>();
builder.Services.AddScoped<LibraryConfiguration>();

builder.Services.AddScoped<IArea, AreaService>();
builder.Services.AddScoped<IDivision, DivisionService>();
builder.Services.AddScoped<IDepartment, DepartmentService>();
builder.Services.AddScoped<ISection, SectionService>();
builder.Services.AddScoped<IPosition, PositionService>();
builder.Services.AddScoped<IUom, UomService>();
builder.Services.AddScoped<IVendor, VendorService>();

builder.Services.AddScoped<IAnnouncementM, AnnouncementService>();

builder.Services.AddScoped<IStaticData, StaticDataService>();

builder.Services.AddScoped<IEmployeeM, EmployeeService>();
builder.Services.AddScoped<IEmployeeEduc, EmployeeEducService>();

builder.Services.AddScoped<IAssetType, AssetTypeService>();
builder.Services.AddScoped<IAssetCategory, AssetCategoryService>();
builder.Services.AddScoped<IAssetSubCategory, AssetSubCategoryService>();
builder.Services.AddScoped<IAssetSubCategory2, AssetSubCategory2Service>();
builder.Services.AddScoped<IAccessoryAsset, AccessoryAssetService>();
builder.Services.AddScoped<ILicenseAsset, LicenseAssetService>();
builder.Services.AddScoped<IConsumableAsset,ConsumableAssetService>();
builder.Services.AddScoped<IMainAsset, MainAssetService>();

builder.Services.AddScoped<IAttendanceSettings, AttendanceSettingService>();


builder.Services.AddScoped<IUserM, UserService>();

builder.Services.AddScoped<IAttendanceM, AttendanceService>();

builder.Services.AddScoped<IApplicant, ApplicantService>();
builder.Services.AddScoped<IApplicantEduc, ApplicantEducService>();

builder.Services.AddTransient<ExportExcelPackage>();

await builder.Build().RunAsync();