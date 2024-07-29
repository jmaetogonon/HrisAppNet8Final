using Microsoft.AspNetCore.Mvc;

namespace HrisAppNet8.Controllers.MasterDataC
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorController(IVendor irepo) : ControllerBase
    {
        private readonly IVendor irepo = irepo;

        [HttpPost("Create-Obj")]
        public async Task<ActionResult<int>> CreateObj(VendorT model)
        {
            var obj = await irepo.CreateObj(model);
            return Ok(obj);
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<VendorT>> UpdateObj(VendorT model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<VendorT>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<VendorT>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<VendorT>> GetSingleObj([FromQuery] int id)
        {
            var obj = await irepo.GetSingleObj(id);
            return Ok(obj);
        }
    }
}
