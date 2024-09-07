using Microsoft.AspNetCore.Mvc;

namespace HrisAppNet8.Controllers.MasterDataC
{
    [Route("api/[controller]")]
    [ApiController]
    public class DivisionController(IDivision irepo) : ControllerBase
    {
        private readonly IDivision irepo = irepo;

        [HttpPost("Create-Obj")]
        public async Task<ActionResult> CreateObj(DivisionT model)
        {
            await irepo.CreateObj(model);
            return Ok();
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<DivisionT>> UpdateObj(DivisionT model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<DivisionT>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<DivisionT>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }
        
        [HttpGet("GetAllDivisionName")]
        public async Task<ActionResult<List<string>>> GetAllDivisionName()
        {
            var obj = await irepo.GetAllDivisionName();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<DivisionT>> GetSingleObj([FromQuery] int id)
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
    }
}
