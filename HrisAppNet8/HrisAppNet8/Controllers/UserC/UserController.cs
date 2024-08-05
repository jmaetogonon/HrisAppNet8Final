using Microsoft.AspNetCore.Mvc;

namespace HrisAppNet8.Controllers.UserC
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserM irepo) : ControllerBase
    {
        private readonly IUserM irepo = irepo;

        #region AUDITLOGS

        [HttpPost("CreateAuditlog")]
        public async Task<ActionResult> CreateAuditlog([FromQuery] int userId, [FromQuery] string action, [FromQuery] string type)
        {
            await irepo.CreateAuditlog(userId, action, type);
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