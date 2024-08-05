using Microsoft.AspNetCore.Mvc;

namespace HrisAppNet8.Controllers.AssetMasterDataC
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetCategoryController(IAssetCategory irepo) : ControllerBase
    {
        private readonly IAssetCategory irepo = irepo;

        [HttpPost("Create-Obj")]
        public async Task<ActionResult> CreateObj(AssetCategoryT model)
        {
            await irepo.CreateObj(model);
            return Ok();
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<AssetCategoryT>> UpdateObj(AssetCategoryT model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<AssetCategoryT>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<AssetCategoryT>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<AssetCategoryT>> GetSingleObj([FromQuery] int id)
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
