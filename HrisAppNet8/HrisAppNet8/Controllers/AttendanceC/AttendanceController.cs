using Microsoft.AspNetCore.Mvc;

namespace HrisAppNet8.Controllers.AttendanceC
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController(IAttendanceM irepo) : ControllerBase
    {
        private readonly IAttendanceM irepo = irepo;

        #region ATTENDACE

        [HttpPost("Create-Obj")]
        public async Task<ActionResult> CreateObj(BioModelT model)
        {
            await irepo.CreateObj(model);
            return Ok();
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<BioModelT>> UpdateObj(BioModelT model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<BioModelT>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<BioModelT>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<BioModelT>> GetSingleObj([FromQuery] int id)
        {
            var obj = await irepo.GetSingleObj(id);
            return Ok(obj);
        }
        [HttpGet("CleanAttendance")]
        public async Task<ActionResult<int>> CleanAttendance()
        {
            var obj = await irepo.CleanAttendance();
            return Ok(obj);
        }


        #endregion ATTENDACE

        //====================================================================================================================================================================

        #region LEAVE TYPES

        [HttpGet("All-LeaveTypes")]
        public async Task<ActionResult<List<LeaveTypesT>>> GetAllLeaveTypes()
        {
            var obj = await irepo.GetAllLeaveTypes();
            return Ok(obj);
        }

        [HttpPut("Update-LeaveTypes")]
        public async Task<ActionResult<LeaveTypesT>> UpdateLeaveTypes(LeaveTypesT model)
        {
            var obj = await irepo.UpdateLeaveTypes(model);
            return Ok(obj);
        }

        #endregion LEAVE TYPES

        //====================================================================================================================================================================

        #region TIMETABLE

        [HttpPost("Create-TimeTable")]
        public async Task<ActionResult> CreateTimeTable(ShiftTimetableT model)
        {
            await irepo.CreateTimeTable(model);
            return Ok();
        }

        [HttpPut("Update-TimeTable")]
        public async Task<ActionResult<ShiftTimetableT>> UpdateTimeTable(ShiftTimetableT model)
        {
            var obj = await irepo.UpdateTimeTable(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-TimeTable")]
        public async Task<ActionResult<ShiftTimetableT>> DeleteTimeTable([FromQuery] int id)
        {
            var obj = await irepo.DeleteTimeTable(id);
            return Ok(obj);
        }

        [HttpGet("All-TimeTable")]
        public async Task<ActionResult<List<ShiftTimetableT>>> GetAllTimeTable()
        {
            var obj = await irepo.GetAllTimeTable();
            return Ok(obj);
        }

        [HttpGet("Single-TimeTable")]
        public async Task<ActionResult<ShiftTimetableT>> GetSingleTimeTable([FromQuery] int id)
        {
            var obj = await irepo.GetSingleTimeTable(id);
            return Ok(obj);
        }

        #endregion TIMETABLE
    }
}