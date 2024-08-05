using ShareLibrary.Interfaces.IUser;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.UserS
{
    public class UserService(HttpClient http) : IUserM
    {
        private readonly HttpClient http = http;

        public async Task CreateAuditlog(int userId, string action, string type)
        {
            var _model = new AuditlogsT()
            {
                EmployeeUserId = userId,
                Action = action,
                Type = type,
                Date = DateTime.Now,
            };
            await http.PostAsJsonAsync($"api/User/CreateAuditlog?userId={userId}&&action={action}&type={type}", _model);
        }

        public async Task<List<AuditlogsT>> GetAllAuditlog()
        {
            var obj = await http.GetAsync("api/User/GetAllAuditlog");
            var response = await obj.Content.ReadFromJsonAsync<List<AuditlogsT>>();
            return response!;
        }

        public async Task<List<AuditlogsT>> GetAllAuditlogByEmp(int id)
        {
            var obj = await http.GetAsync($"api/User/GetAllAuditlogByEmp?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<List<AuditlogsT>>();
            return response!;
        }
    }
}
