using Microsoft.AspNetCore.Mvc;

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

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<UserMasterT>> GetSingleObj([FromQuery] int id)
        {
            var obj = await irepo.GetSingleObj(id);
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

        [HttpGet("GetAllAuditlogByEmp")]
        public async Task<ActionResult<List<AuditlogsT>>> GetAllAuditlogByEmp([FromQuery] int id)
        {
            var obj = await irepo.GetAllAuditlogByEmp(id);
            return Ok(obj);
        }

        #endregion AUDITLOGS
    }
}