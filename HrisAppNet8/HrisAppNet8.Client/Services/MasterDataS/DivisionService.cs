using ShareLibrary.Interfaces.IMasterData;
using ShareLibrary.Models.MasterDataM;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.MasterDataS
{
    public class DivisionService(HttpClient http) : IDivision
    {
        private readonly HttpClient http = http;

        public async Task CreateObj(DivisionT model)
        {
            await http.PostAsJsonAsync("api/Division/Create-Obj", model);
        }

        public async Task<DivisionT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/Division/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<DivisionT>();
            return response!;
        }

        public async Task<List<DivisionT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/Division/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<DivisionT>>();
            return response!;
        }
        
        public async Task<List<string>> GetAllDivisionName()
        {
            var obj = await http.GetAsync("api/Division/GetAllDivisionName");
            var response = await obj.Content.ReadFromJsonAsync<List<string>>();
            return response!;
        }

        public async Task<DivisionT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/Division/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<DivisionT>();
            return response!;
        }

        public async Task<int> GetNextInsertId()
        {
            var obj = await http.GetAsync($"api/Division/GetNextInsertId");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<DivisionT> UpdateObj(DivisionT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Division/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<DivisionT>();
            return response!;
        }
    }
}
