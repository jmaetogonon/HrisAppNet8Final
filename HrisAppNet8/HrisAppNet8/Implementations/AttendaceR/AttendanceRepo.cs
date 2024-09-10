using ShareLibrary.Interfaces.IAttendance;

namespace HrisAppNet8.Implementations.AttendaceR
{
    public class AttendanceRepo(DataContext context) : IAttendanceM
    {
        private readonly DataContext context = context;

        #region LEAVE TYPES

        public async Task<List<LeaveTypesT>> GetAllLeaveTypes() => await context.LeaveTypesT.ToListAsync();

        #endregion LEAVE TYPES
    }
}