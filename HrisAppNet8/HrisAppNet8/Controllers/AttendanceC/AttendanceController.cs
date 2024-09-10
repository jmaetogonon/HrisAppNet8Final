using Microsoft.AspNetCore.Mvc;
using ShareLibrary.Interfaces.IAttendance;

namespace HrisAppNet8.Controllers.AttendanceC
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController(IAttendanceM irepo) : ControllerBase
    {
        private readonly IAttendanceM irepo = irepo;

        #region Leave Types

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<LeaveTypesT>>> GetAllLeaveTypes()
        {
            var obj = await irepo.GetAllLeaveTypes();
            return Ok(obj);
        }

        #endregion Leave Types
    }
}