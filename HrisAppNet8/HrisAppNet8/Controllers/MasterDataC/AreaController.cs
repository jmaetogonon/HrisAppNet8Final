using Microsoft.AspNetCore.Mvc;

namespace HrisAppNet8.Controllers.MasterDataC
{
    [Route("api/[controller]")]
    [ApiController]
    public class AreaController(IArea irepo) : ControllerBase
    {
        private readonly IArea irepo = irepo;

        [HttpPost("Create-Obj")]
        public async Task<ActionResult> CreateObj(AreaT model)
        {
            await irepo.CreateObj(model);
            return Ok();
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<AreaT>> UpdateObj(AreaT model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<AreaT>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<AreaT>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<AreaT>> GetSingleObj([FromQuery] int id)
        {
            var obj = await irepo.GetSingleObj(id);
            return Ok(obj);
        }
    }
}
