using Microsoft.AspNetCore.Mvc;

namespace HrisAppNet8.Controllers.StaticDataC
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaticDataController(IStaticData irepo) : ControllerBase
    {
        private readonly IStaticData irepo = irepo;


        [HttpGet("GetAllEmpStatus")]
        public async Task<ActionResult<List<StatusT>>> GetAllEmpStatus()
        {
            var obj = await irepo.GetAllEmpStatus();
            return Ok(obj);
        }

        [HttpGet("GetAllGender")]
        public async Task<ActionResult<List<GenderT>>> GetAllGender()
        {
            var obj = await irepo.GetAllGender();
            return Ok(obj);
        }

        [HttpGet("GetAllCivilStatus")]
        public async Task<ActionResult<List<CivilStatusT>>> GetAllCivilStatus()
        {
            var obj = await irepo.GetAllCivilStatus();
            return Ok(obj);
        }

        [HttpGet("GetAllEmerRelationship")]
        public async Task<ActionResult<List<EmerRelationshipT>>> GetAllEmerRelationship()
        {
            var obj = await irepo.GetAllEmerRelationship();
            return Ok(obj);
        }
        [HttpGet("GetAllEmploymentStatus")]
        public async Task<ActionResult<List<EmploymentStatusT>>> GetAllEmploymentStatus()
        {
            var obj = await irepo.GetAllEmploymentStatus();
            return Ok(obj);
        }
        [HttpGet("GetAllRateTypes")]
        public async Task<ActionResult<List<RateTypeT>>> GetAllRateTypes()
        {
            var obj = await irepo.GetAllRateTypes();
            return Ok(obj);
        }
        [HttpGet("GetAllCashbond")]
        public async Task<ActionResult<List<CashBondT>>> GetAllCashbond()
        {
            var obj = await irepo.GetAllCashbond();
            return Ok(obj);
        }
        [HttpGet("GetAllAssetStatus")]
        public async Task<ActionResult<List<AssetStatusT>>> GetAllAssetStatus()
        {
            var obj = await irepo.GetAllAssetStatus();
            return Ok(obj);
        }
        [HttpGet("GetAllUOM")]
        public async Task<ActionResult<List<UOMT>>> GetAllUOM()
        {
            var obj = await irepo.GetAllUOM();
            return Ok(obj);
        }
        [HttpGet("GetAllUserRoles")]
        public async Task<ActionResult<List<UserRoleT>>> GetAllUserRoles()
        {
            var obj = await irepo.GetAllUserRoles();
            return Ok(obj);
        }
    }
}
