using ShareLibrary.Interfaces.IMasterData;
using ShareLibrary.Models.MasterDataM;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.MasterDataS
{
    public class DepartmentService(HttpClient http) : IDepartment
    {
        private readonly HttpClient http = http;

        public async Task CreateObj(DepartmentT model)
        {
            await http.PostAsJsonAsync("api/Department/Create-Obj", model);
        }

        public async Task<DepartmentT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/Department/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<DepartmentT>();
            return response!;
        }

        public async Task<List<DepartmentT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/Department/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<DepartmentT>>();
            return response!;
        }

        public async Task<DepartmentT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/Department/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<DepartmentT>();
            return response!;
        }

        public async Task<DepartmentT> UpdateObj(DepartmentT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Department/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<DepartmentT>();
            return response!;
        }

        public async Task<int> GetNextInsertId()
        {
            var obj = await http.GetAsync($"api/Department/GetNextInsertId");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<int> IsSharedExist(int divid)
        {
            var obj = await http.GetAsync($"api/Department/IsSharedExist?divid={divid}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }
    }
}