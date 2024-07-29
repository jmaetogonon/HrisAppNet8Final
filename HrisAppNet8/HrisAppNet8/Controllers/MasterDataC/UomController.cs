using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HrisAppNet8.Controllers.MasterDataC
{
    [Route("api/[controller]")]
    [ApiController]
    public class UomController(IUom irepo) : ControllerBase
    {
        private readonly IUom irepo = irepo;

        [HttpPost("Create-Obj")]
        public async Task<ActionResult<int>> CreateObj(UOMT model)
        {
           var obj = await irepo.CreateObj(model);
            return Ok(obj);
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<UOMT>> UpdateObj(UOMT model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<UOMT>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<UOMT>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<UOMT>> GetSingleObj([FromQuery] int id)
        {
            var obj = await irepo.GetSingleObj(id);
            return Ok(obj);
        }
    }
}
