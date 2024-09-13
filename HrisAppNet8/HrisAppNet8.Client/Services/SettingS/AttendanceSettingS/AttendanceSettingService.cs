using ShareLibrary.Interfaces.ISettings.ForAttendance;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.SettingS.AttendanceSettingS
{
    public class AttendanceSettingService(HttpClient http) : IAttendanceSettings
    {
        private readonly HttpClient http = http;

        #region BIO IP

        public async Task CreateObj(BioIPModel model)
        {
            await http.PostAsJsonAsync("api/AttendanceSetting/Create-Obj", model);
        }

        public async Task<BioIPModel> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/AttendanceSetting/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<BioIPModel>();
            return response!;
        }

        public async Task<List<BioIPModel>> GetAllObj()
        {
            var obj = await http.GetAsync("api/AttendanceSetting/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<BioIPModel>>();
            return response!;
        }

        public async Task<BioIPModel> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/AttendanceSetting/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<BioIPModel>();
            return response!;
        }

        public async Task<BioIPModel> UpdateObj(BioIPModel model)
        {
            var obj = await http.PutAsJsonAsync($"api/AttendanceSetting/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<BioIPModel>();
            return response!;
        }

        #endregion BIO IP

        //====================================================================================================================================================================

        #region BIO IP

        public async Task CreateExtractLog(ExtractLogsModel model)
        {
            await http.PostAsJsonAsync("api/AttendanceSetting/Create-ExtractLog", model);
        }

        public async Task<ExtractLogsModel> DeleteExtractLog(int id)
        {
            var obj = await http.DeleteAsync($"api/AttendanceSetting/Delete-ExtractLog?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<ExtractLogsModel>();
            return response!;
        }

        public async Task<ExtractLogsModel> UpdateExtractLog(ExtractLogsModel model)
        {
            var obj = await http.PutAsJsonAsync($"api/AttendanceSetting/Update-ExtractLog", model);
            var response = await obj.Content.ReadFromJsonAsync<ExtractLogsModel>();
            return response!;
        }

        public async Task<List<ExtractLogsModel>> GetAllExtractLog()
        {
            var obj = await http.GetAsync("api/AttendanceSetting/All-ExtractLog");
            var response = await obj.Content.ReadFromJsonAsync<List<ExtractLogsModel>>();
            return response!;
        }

        public async Task<ExtractLogsModel> GetSingleExtractLog(int id)
        {
            var obj = await http.GetAsync($"api/AttendanceSetting/Single-ExtractLog?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<ExtractLogsModel>();
            return response!;
        }

        public async Task<ExtractLogsModel> GetExtractingCheckingModel()
        {
            var obj = await http.GetAsync($"api/AttendanceSetting/GetExtractingCheckingModel");
            var response = await obj.Content.ReadFromJsonAsync<ExtractLogsModel>();
            return response!;
        }

        public async Task<int> GetExistExtract(string status)
        {
            var obj = await http.GetAsync($"api/AttendanceSetting/GetExistExtract?status={status}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }
        public async Task<int> CleanExtractLog()
        {
            var obj = await http.GetAsync($"api/AttendanceSetting/CleanExtractLog");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        #endregion BIO IP
    }
}