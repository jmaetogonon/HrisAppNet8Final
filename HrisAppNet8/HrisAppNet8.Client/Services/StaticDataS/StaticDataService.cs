using ShareLibrary.Interfaces.IStaticData;
using ShareLibrary.Models.StaticDataM;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.StaticDataS
{
    public class StaticDataService(HttpClient http) : IStaticData
    {
        private readonly HttpClient http = http;

        public async Task<List<StatusT>> GetAllEmpStatus()
        {
            var obj = await http.GetAsync("api/StaticData/GetAllEmpStatus");
            var response = await obj.Content.ReadFromJsonAsync<List<StatusT>>();
            return response!;
        }
        public async Task<List<GenderT>> GetAllGender()
        {
            var obj = await http.GetAsync("api/StaticData/GetAllGender");
            var response = await obj.Content.ReadFromJsonAsync<List<GenderT>>();
            return response!;
        }
        public async Task<List<CivilStatusT>> GetAllCivilStatus()
        {
            var obj = await http.GetAsync("api/StaticData/GetAllCivilStatus");
            var response = await obj.Content.ReadFromJsonAsync<List<CivilStatusT>>();
            return response!;
        }
        public async Task<List<EmerRelationshipT>> GetAllEmerRelationship()
        {
            var obj = await http.GetAsync("api/StaticData/GetAllEmerRelationship");
            var response = await obj.Content.ReadFromJsonAsync<List<EmerRelationshipT>>();
            return response!;
        }
        public async Task<List<EmploymentStatusT>> GetAllEmploymentStatus()
        {
            var obj = await http.GetAsync("api/StaticData/GetAllEmploymentStatus");
            var response = await obj.Content.ReadFromJsonAsync<List<EmploymentStatusT>>();
            return response!;
        }
        public async Task<List<RateTypeT>> GetAllRateTypes()
        {
            var obj = await http.GetAsync("api/StaticData/GetAllRateTypes");
            var response = await obj.Content.ReadFromJsonAsync<List<RateTypeT>>();
            return response!;
        }
        public async Task<List<CashBondT>> GetAllCashbond()
        {
            var obj = await http.GetAsync("api/StaticData/GetAllCashbond");
            var response = await obj.Content.ReadFromJsonAsync<List<CashBondT>>();
            return response!;
        }
        public async Task<List<AssetStatusT>> GetAllAssetStatus()
        {
            var obj = await http.GetAsync("api/StaticData/GetAllAssetStatus");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetStatusT>>();
            return response!;
        }
        public async Task<List<UOMT>> GetAllUOM()
        {
            var obj = await http.GetAsync("api/StaticData/GetAllUOM");
            var response = await obj.Content.ReadFromJsonAsync<List<UOMT>>();
            return response!;
        }
        public async Task<List<UserRoleT>> GetAllUserRoles()
        {
            var obj = await http.GetAsync("api/StaticData/GetAllUserRoles");
            var response = await obj.Content.ReadFromJsonAsync<List<UserRoleT>>();
            return response!;
        }
    }
}
