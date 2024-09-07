using ShareLibrary.Interfaces.IMasterData;
using ShareLibrary.Models.MasterDataM;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.MasterDataS
{
    public class SectionService(HttpClient http) : ISection
    {
        private readonly HttpClient http = http;

        public async Task CreateObj(SectionT model)
        {
            await http.PostAsJsonAsync("api/Section/Create-Obj", model);
        }

        public async Task<SectionT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/Section/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<SectionT>();
            return response!;
        }

        public async Task<List<SectionT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/Section/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<SectionT>>();
            return response!;
        }

        public async Task<SectionT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/Section/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<SectionT>();
            return response!;
        }

        public async Task<SectionT> UpdateObj(SectionT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Section/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<SectionT>();
            return response!;
        }
        public async Task<int> GetNextInsertId()
        {
            var obj = await http.GetAsync($"api/Section/GetNextInsertId");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<int> IsSharedExist(int divid,int deptid)
        {
            var obj = await http.GetAsync($"api/Section/IsSharedExist?divid={divid}&deptid={deptid}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }
    }
}
