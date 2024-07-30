global using ShareLibrary.Models.EmployeeM;
global using ShareLibrary.Models.EmployeeM.DTOs;
using HrisAppNet8.Client.GlobalService;
using HrisAppNet8.Client.Services.AnnouncementS;
using HrisAppNet8.Client.Services.EmployeeS;
using HrisAppNet8.Client.Services.ExportExcelS;
using HrisAppNet8.Client.Services.MasterDataS;
using HrisAppNet8.Client.Services.StaticDataS;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.FluentUI.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components.Components.Tooltip;
using ShareLibrary.Interfaces.IAnnouncement;
using ShareLibrary.Interfaces.IEmployee;
using ShareLibrary.Interfaces.IMasterData;
using ShareLibrary.Interfaces.IStaticData;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddDataGridEntityFrameworkAdapter();
builder.Services.AddOptions();
builder.Services.AddAuthorizationCore();

builder.Services.AddTransient<GClaimService>();
builder.Services.AddSingleton<TableCons>();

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


builder.Services.AddTransient<ExportExcelPackage>();


await builder.Build().RunAsync();
