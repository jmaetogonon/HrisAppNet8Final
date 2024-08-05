using ShareLibrary.Interfaces.IAssetMasterData;
using ShareLibrary.Models.AssetMasterDataM;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.AssetMasterDataS
{
    public class AssetCategoryService(HttpClient http) : IAssetCategory
    {
        private readonly HttpClient http = http;

        public async Task CreateObj(AssetCategoryT model)
        {
            await http.PostAsJsonAsync("api/AssetCategory/Create-Obj", model);
        }

        public async Task<AssetCategoryT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/AssetCategory/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetCategoryT>();
            return response!;
        }

        public async Task<List<AssetCategoryT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/AssetCategory/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetCategoryT>>();
            return response!;
        }

        public async Task<AssetCategoryT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/AssetCategory/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetCategoryT>();
            return response!;
        }

        public async Task<int> GetLastCode()
        {
            var obj = await http.GetAsync($"api/AssetCategory/GetLastCode");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<AssetCategoryT> UpdateObj(AssetCategoryT model)
        {
            var obj = await http.PutAsJsonAsync($"api/AssetCategory/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<AssetCategoryT>();
            return response!;
        }
    }
}
