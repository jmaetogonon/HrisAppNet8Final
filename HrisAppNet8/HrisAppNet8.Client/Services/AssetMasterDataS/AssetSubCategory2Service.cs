using ShareLibrary.Interfaces.IAssetMasterData;
using ShareLibrary.Models.AssetMasterDataM;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.AssetMasterDataS
{
    public class AssetSubCategory2Service(HttpClient http) : IAssetSubCategory2
    {
        private readonly HttpClient http = http;

        public async Task CreateObj(AssetSubCategory2T model)
        {
            await http.PostAsJsonAsync("api/AssetSubCategory2/Create-Obj", model);
        }

        public async Task<AssetSubCategory2T> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/AssetSubCategory2/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetSubCategory2T>();
            return response!;
        }

        public async Task<List<AssetSubCategory2T>> GetAllObj()
        {
            var obj = await http.GetAsync("api/AssetSubCategory2/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetSubCategory2T>>();
            return response!;
        }

        public async Task<AssetSubCategory2T> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/AssetSubCategory2/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetSubCategory2T>();
            return response!;
        }

        public async Task<int> GetLastCode()
        {
            var obj = await http.GetAsync($"api/AssetSubCategory2/GetLastCode");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<AssetSubCategory2T> UpdateObj(AssetSubCategory2T model)
        {
            var obj = await http.PutAsJsonAsync($"api/AssetSubCategory2/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<AssetSubCategory2T>();
            return response!;
        }
    }
}
