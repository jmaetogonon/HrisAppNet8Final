using Microsoft.JSInterop;

namespace HrisAppNet8.Client.GlobalService
{
    public class GlobalConfService(IJSRuntime _jsRuntime, HttpClient _httpClient)
    {
        private readonly IJSRuntime jsRuntime = _jsRuntime;
        private readonly HttpClient httpClient = _httpClient;

        public async void OpenInNewTab(string url)
        {
            await jsRuntime.InvokeVoidAsync("openInNewTab", url);
        }
        public async Task ConsoleGlobal(string url)
        {
            // Initialize the helper with the JSRuntime instance
            ConsoleHelper.Initialize(jsRuntime);

            // Call the ConsoleLog method to log "Hello World"
            await ConsoleHelper.ConsoleLog(@url);
        }
        public async Task Test(int id)
        {
            await httpClient.GetAsync($"api/AssetReport/GetReport?id={id}");
        }
    }
}