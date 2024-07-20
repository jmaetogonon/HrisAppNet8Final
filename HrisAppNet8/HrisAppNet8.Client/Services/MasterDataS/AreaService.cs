using ShareLibrary.Interfaces.IMasterData;
using ShareLibrary.Models.MasterDataM;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.MasterDataS
{
    public class AreaService(HttpClient http) : IArea
    {
        private readonly HttpClient http = http;

        public async Task CreateObj(AreaT model)
        {
            await http.PostAsJsonAsync("api/Area/Create-Obj", model);
        }

        public async Task<AreaT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/Area/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AreaT>();
            return response!;
        }

        public async Task<List<AreaT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/Area/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<AreaT>>();
            return response!;
        }

        public async Task<AreaT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/Area/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AreaT>();
            return response!;
        }

        public async Task<AreaT> UpdateObj(AreaT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Area/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<AreaT>();
            return response!;
        }
    }
}