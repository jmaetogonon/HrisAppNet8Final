using ShareLibrary.Interfaces.IAssetMasterData;
using ShareLibrary.Models.AssetMasterDataM;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.AssetMasterDataS
{
    public class AssetSubCategoryService(HttpClient http) : IAssetSubCategory
    {
        private readonly HttpClient http = http;

        public async Task CreateObj(AssetSubCategoryT model)
        {
            await http.PostAsJsonAsync("api/AssetSubCategory/Create-Obj", model);
        }

        public async Task<AssetSubCategoryT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/AssetSubCategory/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetSubCategoryT>();
            return response!;
        }

        public async Task<List<AssetSubCategoryT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/AssetSubCategory/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetSubCategoryT>>();
            return response!;
        }

        public async Task<AssetSubCategoryT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/AssetSubCategory/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetSubCategoryT>();
            return response!;
        }

        public async Task<int> GetLastCode()
        {
            var obj = await http.GetAsync($"api/AssetSubCategory/GetLastCode");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<AssetSubCategoryT> UpdateObj(AssetSubCategoryT model)
        {
            var obj = await http.PutAsJsonAsync($"api/AssetSubCategory/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<AssetSubCategoryT>();
            return response!;
        }
    }
}
