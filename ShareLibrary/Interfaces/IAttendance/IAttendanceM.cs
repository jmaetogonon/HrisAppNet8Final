using ShareLibrary.Models.AttendanceM;
using ShareLibrary.Models.AttendanceM.AttendancesM;
using ShareLibrary.Models.EmployeeM;

namespace ShareLibrary.Interfaces.IAttendance
{
    public interface IAttendanceM
    {
        #region ATTENDANCE

        Task CreateObj(BioModelT model);

        Task<BioModelT> UpdateObj(BioModelT model);

        Task<BioModelT> DeleteObj(int id);

        Task<List<BioModelT>> GetAllObj();

        Task<BioModelT> GetSingleObj(int id);

        Task<int> CleanAttendance();

        #endregion ATTENDANCE

        //====================================================================================================================================================================

        #region LEAVE TYPES

        Task<List<LeaveTypesT>> GetAllLeaveTypes();

        Task<LeaveTypesT> UpdateLeaveTypes(LeaveTypesT model);

        #endregion LEAVE TYPES

        //====================================================================================================================================================================

        #region TIMETABLE

        Task CreateTimeTable(ShiftTimetableT model);

        Task<ShiftTimetableT> UpdateTimeTable(ShiftTimetableT model);

        Task<ShiftTimetableT> DeleteTimeTable(int id);

        Task<List<ShiftTimetableT>> GetAllTimeTable();

        Task<ShiftTimetableT> GetSingleTimeTable(int id);

        #endregion TIMETABLE
    }
}