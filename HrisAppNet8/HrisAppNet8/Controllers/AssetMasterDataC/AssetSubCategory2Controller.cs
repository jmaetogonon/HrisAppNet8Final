using Microsoft.AspNetCore.Mvc;

namespace HrisAppNet8.Controllers.AssetMasterDataC
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetSubCategory2Controller(IAssetSubCategory2 irepo) : ControllerBase
    {
        private readonly IAssetSubCategory2 irepo = irepo;

        [HttpPost("Create-Obj")]
        public async Task<ActionResult> CreateObj(AssetSubCategory2T model)
        {
            await irepo.CreateObj(model);
            return Ok();
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<AssetSubCategory2T>> UpdateObj(AssetSubCategory2T model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<AssetSubCategory2T>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<AssetSubCategory2T>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<AssetSubCategory2T>> GetSingleObj([FromQuery] int id)
        {
            var obj = await irepo.GetSingleObj(id);
            return Ok(obj);
        }

        [HttpGet("GetLastCode")]
        public async Task<ActionResult<int>> GetLastCode()
        {
            var obj = await irepo.GetLastCode();
            return Ok(obj);
        }
    }
}
