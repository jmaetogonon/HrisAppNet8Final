using HrisAppNet8.Client.GlobalService;
using HrisAppNet8.Client.Services.MasterDataS;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.FluentUI.AspNetCore.Components;
using Microsoft.FluentUI.AspNetCore.Components.Components.Tooltip;
using ShareLibrary.Interfaces.IMasterData;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddOptions();
builder.Services.AddAuthorizationCore();

builder.Services.AddDataGridEntityFrameworkAdapter();
builder.Services.AddScoped<IDialogService, DialogService>();
builder.Services.AddScoped<IToastService, ToastService>();
builder.Services.AddScoped<ITooltipService, TooltipService>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IKeyCodeService, KeyCodeService>();
builder.Services.AddScoped<LibraryConfiguration>();

builder.Services.AddSingleton<TableCons>();


builder.Services.AddScoped<IArea, AreaService>();
builder.Services.AddScoped<IDivision, DivisionService>();
builder.Services.AddScoped<IDepartment, DepartmentService>();
builder.Services.AddScoped<ISection, SectionService>();
builder.Services.AddScoped<IPosition, PositionService>();

await builder.Build().RunAsync();
