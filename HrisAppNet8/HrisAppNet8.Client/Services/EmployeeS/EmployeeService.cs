using ShareLibrary.Interfaces.IEmployee;
using ShareLibrary.Models.EmployeeM;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.EmployeeS
{
    public class EmployeeService(HttpClient http) : IEmployeeM
    {
        private readonly HttpClient http = http;

        #region EMPLOYEE

        public async Task CreateObj(EmployeeT model)
        {
            await http.PostAsJsonAsync("api/Employee/Create-Obj", model);
        }

        public async Task<EmployeeT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/Employee/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<EmployeeT>();
            return response!;
        }

        public async Task<List<EmployeeT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/Employee/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<EmployeeT>>();
            return response!;
        }

        public async Task<EmployeeT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/Employee/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<EmployeeT>();
            return response!;
        }

        public async Task<EmployeeT> UpdateObj(EmployeeT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Employee/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<EmployeeT>();
            return response!;
        }

        #endregion EMPLOYEE

        #region IMAGE

        public async Task<byte[]> GetImageByte(string verCode, int gender)
        {
            var obj = await http.GetAsync($"api/Employee/GetImageByte?verCode={verCode}&gender={gender}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        #endregion IMAGE

        #region EMP_POSHISTORY

        public async Task<List<Emp_PosHistoryT>> GetEmpPosHistoryDateEndedIsNotNullByPosCode(string poscode)
        {
            var obj = await http.GetAsync($"api/Employee/GetEmpPosHistoryDateEndedIsNotNullByPosCode?poscode={poscode}");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_PosHistoryT>>();
            return response!;
        }

        #endregion IMAGE
    }
}