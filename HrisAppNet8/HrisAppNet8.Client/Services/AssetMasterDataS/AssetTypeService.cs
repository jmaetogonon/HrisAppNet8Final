using ShareLibrary.Interfaces.IAssetMasterData;
using ShareLibrary.Models.AssetMasterDataM;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.AssetMasterDataS
{
    public class AssetTypeService(HttpClient http) : IAssetType
    {
        private readonly HttpClient http = http;

        public async Task CreateObj(AssetTypesT model)
        {
            await http.PostAsJsonAsync("api/AssetType/Create-Obj", model);
        }

        public async Task<AssetTypesT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/AssetType/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetTypesT>();
            return response!;
        }

        public async Task<List<AssetTypesT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/AssetType/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetTypesT>>();
            return response!;
        }

        public async Task<AssetTypesT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/AssetType/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetTypesT>();
            return response!;
        }

        public async Task<int> GetLastCode()
        {
            var obj = await http.GetAsync($"api/AssetType/GetLastCode");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<AssetTypesT> UpdateObj(AssetTypesT model)
        {
            var obj = await http.PutAsJsonAsync($"api/AssetType/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<AssetTypesT>();
            return response!;
        }
    }
}
