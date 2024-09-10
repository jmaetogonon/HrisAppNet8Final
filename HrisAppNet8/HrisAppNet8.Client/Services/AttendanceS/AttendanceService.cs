using ShareLibrary.Interfaces.IAttendance;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.AttendanceS
{
    public class AttendanceService(HttpClient http) : IAttendanceM
    {
        private readonly HttpClient http = http;


        #region LEAVE TYPES

        public async Task<List<LeaveTypesT>> GetAllLeaveTypes()
        {
            var obj = await http.GetAsync("api/Attendance/GetAllLeaveTypes");
            var response = await obj.Content.ReadFromJsonAsync<List<LeaveTypesT>>();
            return response!;
        }

        #endregion LEAVE TYPES
    }
}
