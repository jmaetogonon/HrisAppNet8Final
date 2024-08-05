using Microsoft.JSInterop;

namespace HrisAppNet8.Client.GlobalService
{
    public class GlobalConfService
    {
        private readonly IJSRuntime jsRuntime;

        public GlobalConfService(IJSRuntime _jsRuntime)
        {
            jsRuntime = _jsRuntime;
        }

        public async void OpenInNewTab(string url)
        {
            await jsRuntime.InvokeVoidAsync("openInNewTab", url);
        }
    }
}