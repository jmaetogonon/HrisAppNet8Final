using ShareLibrary.Interfaces.IMasterData;
using ShareLibrary.Models.MasterDataM;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.MasterDataS
{
    public class VendorService(HttpClient http) : IVendor
    {
        private readonly HttpClient http = http;

        public async Task<int> CreateObj(VendorT model)
        {
            var obj = await http.PostAsJsonAsync("api/Vendor/Create-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<VendorT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/Vendor/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<VendorT>();
            return response!;
        }

        public async Task<List<VendorT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/Vendor/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<VendorT>>();
            return response!;
        }

        public async Task<VendorT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/Vendor/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<VendorT>();
            return response!;
        }

        public async Task<VendorT> UpdateObj(VendorT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Vendor/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<VendorT>();
            return response!;
        }
    }
}
