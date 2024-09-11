using ShareLibrary.Interfaces.IUser;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.UserS
{
    public class UserService(HttpClient http) : IUserM
    {
        private readonly HttpClient http = http;

        #region USER

        public async Task CreateObj(UserMasterT model)
        {
            await http.PostAsJsonAsync("api/User/Create-Obj", model);
        }

        public async Task<UserMasterT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/User/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<UserMasterT>();
            return response!;
        }

        public async Task<List<UserMasterT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/User/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<UserMasterT>>();
            return response!;
        }
        
        public async Task<List<string>> GetAllExistingEmployeeId()
        {
            var obj = await http.GetAsync("api/User/GetAllExistingEmployeeId");
            var response = await obj.Content.ReadFromJsonAsync<List<string>>();
            return response!;
        }

        public async Task<UserMasterT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/User/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<UserMasterT>();
            return response!;
        }
        public async Task<bool> IsUsernameexist(string username)
        {
            var obj = await http.GetAsync($"api/User/IsUsernameexist?username={username}");
            var response = await obj.Content.ReadFromJsonAsync<bool>();
            return response!;
        }
        public async Task<bool> IsPasswordMatched(int userid, string password)
        {
            var obj = await http.GetAsync($"api/User/IsPasswordMatched?userid={userid}&password={password}");
            var response = await obj.Content.ReadFromJsonAsync<bool>();
            return response!;
        }

        public async Task<UserMasterT> UpdateObj(UserMasterT model)
        {
            var obj = await http.PutAsJsonAsync($"api/User/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<UserMasterT>();
            return response!;
        }
        public async Task<UserMasterT> UpdateLoginStatus(UserMasterT model)
        {
            var obj = await http.PutAsJsonAsync($"api/User/UpdateLoginStatus", model);
            var response = await obj.Content.ReadFromJsonAsync<UserMasterT>();
            return response!;
        }
        public async Task<int> UpdatePassword(ChangePasswordDTO model)
        {
            var obj = await http.PutAsJsonAsync($"api/User/UpdatePassword", model);
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        #endregion USER

        //====================================================================================================================================================================

        #region AUDITLOGS

        public async Task CreateAuditlog(int userId, string action, string type, string module)
        {
            var _model = new AuditlogsT()
            {
                EmployeeUserId = userId,
                Action = action,
                Type = type,
                Module = module,
                Date = DateTime.Now,
            };
            await http.PostAsJsonAsync($"api/User/CreateAuditlog?userId={userId}&&action={action}&type={type}&module={module}", _model);
        }

        public async Task<List<AuditlogsT>> GetAllAuditlog()
        {
            var obj = await http.GetAsync("api/User/GetAllAuditlog");
            var response = await obj.Content.ReadFromJsonAsync<List<AuditlogsT>>();
            return response!;
        }
        
        public async Task<List<AuditlogsT>> GetAllAuditlogDateRange(DateTime? start, DateTime? end)
        {
            var obj = await http.GetAsync($"api/User/GetAllAuditlogDateRange?start={start}&end={end}");
            var response = await obj.Content.ReadFromJsonAsync<List<AuditlogsT>>();
            return response!;
        }
        public async Task<List<AuditlogsT>> GetAllAuditlogDateRangeByUser(DateTime? start, DateTime? end, int empid)
        {
            var obj = await http.GetAsync($"api/User/GetAllAuditlogDateRangeByUser?start={start}&end={end}&empid={empid}");
            var response = await obj.Content.ReadFromJsonAsync<List<AuditlogsT>>();
            return response!;
        }

        public async Task<List<AuditlogsT>> GetAllAuditlogByEmp(int id)
        {
            var obj = await http.GetAsync($"api/User/GetAllAuditlogByEmp?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<List<AuditlogsT>>();
            return response!;
        }
        public async Task<int> CleanAuditLogs()
        {
            var obj = await http.GetAsync($"api/User/CleanAuditLogs");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        #endregion AUDITLOGS
    }
}