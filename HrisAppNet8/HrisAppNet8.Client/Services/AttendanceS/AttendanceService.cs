using ShareLibrary.Interfaces.IAttendance;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.AttendanceS
{
    public class AttendanceService(HttpClient http) : IAttendanceM
    {
        private readonly HttpClient http = http;

        #region ATTENDANCE

        public async Task CreateObj(BioModelT model)
        {
            await http.PostAsJsonAsync("api/Attendance/Create-Obj", model);
        }

        public async Task<BioModelT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/Attendance/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<BioModelT>();
            return response!;
        }

        public async Task<List<BioModelT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/Attendance/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<BioModelT>>();
            return response!;
        }

        public async Task<BioModelT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/Attendance/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<BioModelT>();
            return response!;
        }

        public async Task<BioModelT> UpdateObj(BioModelT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Attendance/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<BioModelT>();
            return response!;
        }

        public async Task<int> CleanAttendance()
        {
            var obj = await http.GetAsync($"api/Attendance/CleanAttendance");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }
        #endregion ATTENDANCE

        //====================================================================================================================================================================

        #region LEAVE TYPES

        public async Task<List<LeaveTypesT>> GetAllLeaveTypes()
        {
            var obj = await http.GetAsync("api/Attendance/All-LeaveTypes");
            var response = await obj.Content.ReadFromJsonAsync<List<LeaveTypesT>>();
            return response!;
        }

        public async Task<LeaveTypesT> UpdateLeaveTypes(LeaveTypesT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Attendance/Update-LeaveTypes", model);
            var response = await obj.Content.ReadFromJsonAsync<LeaveTypesT>();
            return response!;
        }

        #endregion LEAVE TYPES

        //====================================================================================================================================================================

        #region TIME TABLE

        public async Task CreateTimeTable(ShiftTimetableT model)
        {
            await http.PostAsJsonAsync("api/Attendance/Create-TimeTable", model);
        }

        public async Task<ShiftTimetableT> DeleteTimeTable(int id)
        {
            var obj = await http.DeleteAsync($"api/Attendance/Delete-TimeTable?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<ShiftTimetableT>();
            return response!;
        }

        public async Task<List<ShiftTimetableT>> GetAllTimeTable()
        {
            var obj = await http.GetAsync("api/Attendance/All-TimeTable");
            var response = await obj.Content.ReadFromJsonAsync<List<ShiftTimetableT>>();
            return response!;
        }

        public async Task<ShiftTimetableT> GetSingleTimeTable(int id)
        {
            var obj = await http.GetAsync($"api/Attendance/Single-TimeTable?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<ShiftTimetableT>();
            return response!;
        }

        public async Task<ShiftTimetableT> UpdateTimeTable(ShiftTimetableT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Attendance/Update-TimeTable", model);
            var response = await obj.Content.ReadFromJsonAsync<ShiftTimetableT>();
            return response!;
        }

        #endregion TIME TABLE
    }
}