using ShareLibrary.Models.AttendanceM;

namespace ShareLibrary.Interfaces.IAttendance
{
    public interface IAttendanceM
    {

        #region LEAVE TYPES

        Task<List<LeaveTypesT>> GetAllLeaveTypes();
        #endregion
    }
}
