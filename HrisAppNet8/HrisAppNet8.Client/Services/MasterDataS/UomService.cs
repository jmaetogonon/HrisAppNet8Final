using ShareLibrary.Interfaces.IMasterData;
using ShareLibrary.Models.MasterDataM;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.MasterDataS
{
    public class UomService(HttpClient http) : IUom
    {
        private readonly HttpClient http = http;

        public async Task<int> CreateObj(UOMT model)
        {
           var obj= await http.PostAsJsonAsync("api/Uom/Create-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<UOMT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/Uom/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<UOMT>();
            return response!;
        }

        public async Task<List<UOMT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/Uom/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<UOMT>>();
            return response!;
        }

        public async Task<UOMT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/Uom/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<UOMT>();
            return response!;
        }

        public async Task<UOMT> UpdateObj(UOMT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Uom/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<UOMT>();
            return response!;
        }
    }
}
