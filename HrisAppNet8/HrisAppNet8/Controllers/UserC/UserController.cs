using Microsoft.AspNetCore.Mvc;
using ShareLibrary.Models.UserM.DTO;

namespace HrisAppNet8.Controllers.UserC
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserM irepo) : ControllerBase
    {
        private readonly IUserM irepo = irepo;

        #region USER

        [HttpPost("Create-Obj")]
        public async Task<ActionResult> CreateObj(UserMasterT model)
        {
            await irepo.CreateObj(model);
            return Ok();
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<UserMasterT>> UpdateObj(UserMasterT model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpPut("UpdateLoginStatus")]
        public async Task<ActionResult<UserMasterT>> UpdateLoginStatus(UserMasterT model)
        {
            var obj = await irepo.UpdateLoginStatus(model);
            return Ok(obj);
        }

        [HttpPut("UpdatePassword")]
        public async Task<ActionResult<int>> UpdatePassword(ChangePasswordDTO model)
        {
            var obj = await irepo.UpdatePassword(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<UserMasterT>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<UserMasterT>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }
        
        [HttpGet("GetAllExistingEmployeeId")]
        public async Task<ActionResult<List<string>>> GetAllExistingEmployeeId()
        {
            var obj = await irepo.GetAllExistingEmployeeId();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<UserMasterT>> GetSingleObj([FromQuery] int id)
        {
            var obj = await irepo.GetSingleObj(id);
            return Ok(obj);
        }
        [HttpGet("IsUsernameexist")]
        public async Task<ActionResult<bool>> IsUsernameexist([FromQuery]string username)
        {
            var obj = await irepo.IsUsernameexist(username);
            return Ok(obj);
        }
        
        [HttpGet("IsPasswordMatched")]
        public async Task<ActionResult<bool>> IsPasswordMatched([FromQuery] int userid, [FromQuery] string password)
        {
            var obj = await irepo.IsPasswordMatched(userid, password);
            return Ok(obj);
        }

        #endregion USER

        //====================================================================================================================================================================

        #region AUDITLOGS

        [HttpPost("CreateAuditlog")]
        public async Task<ActionResult> CreateAuditlog([FromQuery] int userId, [FromQuery] string action, [FromQuery] string type, [FromQuery] string module)
        {
            await irepo.CreateAuditlog(userId, action, type, module);
            return Ok();
        }

        [HttpGet("GetAllAuditlog")]
        public async Task<ActionResult<List<AuditlogsT>>> GetAllAuditlog()
        {
            var obj = await irepo.GetAllAuditlog();
            return Ok(obj);
        }
        [HttpGet("GetAllAuditlogDateRange")]
        public async Task<ActionResult<List<AuditlogsT>>> GetAllAuditlogDateRange([FromQuery] DateTime? start, [FromQuery] DateTime? end)
        {
            var obj = await irepo.GetAllAuditlogDateRange(start,end);
            return Ok(obj);
        }
        [HttpGet("GetAllAuditlogDateRangeByUser")]
        public async Task<ActionResult<List<AuditlogsT>>> GetAllAuditlogDateRangeByUser([FromQuery] DateTime? start, [FromQuery] DateTime? end,[FromQuery] int empid)
        {
            var obj = await irepo.GetAllAuditlogDateRangeByUser(start,end,empid);
            return Ok(obj);
        }

        [HttpGet("GetAllAuditlogByEmp")]
        public async Task<ActionResult<List<AuditlogsT>>> GetAllAuditlogByEmp([FromQuery] int id)
        {
            var obj = await irepo.GetAllAuditlogByEmp(id);
            return Ok(obj);
        }
        [HttpGet("CleanAuditLogs")]
        public async Task<ActionResult<int>> CleanAuditLogs()
        {
            var obj = await irepo.CleanAuditLogs();
            return Ok(obj);
        }

        #endregion AUDITLOGS
    }
}