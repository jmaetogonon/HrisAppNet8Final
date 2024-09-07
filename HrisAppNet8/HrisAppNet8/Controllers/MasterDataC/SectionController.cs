using Microsoft.AspNetCore.Mvc;

namespace HrisAppNet8.Controllers.MasterDataC
{
    [Route("api/[controller]")]
    [ApiController]
    public class SectionController(ISection irepo) : ControllerBase
    {
        private readonly ISection irepo = irepo;

        [HttpPost("Create-Obj")]
        public async Task<ActionResult> CreateObj(SectionT model)
        {
            await irepo.CreateObj(model);
            return Ok();
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<SectionT>> UpdateObj(SectionT model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<SectionT>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<SectionT>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<SectionT>> GetSingleObj([FromQuery] int id)
        {
            var obj = await irepo.GetSingleObj(id);
            return Ok(obj);
        }
        [HttpGet("GetNextInsertId")]
        public async Task<ActionResult<int>> GetNextInsertId()
        {
            var obj = await irepo.GetNextInsertId();
            return Ok(obj);
        }
        [HttpGet("IsSharedExist")]
        public async Task<ActionResult<int>> IsSharedExist([FromQuery] int divid, [FromQuery] int deptid)
        {
            var obj = await irepo.IsSharedExist(divid, deptid);
            return Ok(obj);
        }
    }
}
