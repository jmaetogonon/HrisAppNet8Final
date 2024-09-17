using Microsoft.JSInterop;

namespace HrisAppNet8.Client.GlobalService
{
#nullable disable
    public class ConsoleHelper
    {
        private static IJSRuntime _jsRuntime;

        // Initialize IJSRuntime (this can be done once in your application setup)
        public static void Initialize(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public static async Task ConsoleLog(string message)
        {
            if (_jsRuntime != null)
            {
                await _jsRuntime.InvokeVoidAsync("console.log", message);
            }
        }
    }
}
