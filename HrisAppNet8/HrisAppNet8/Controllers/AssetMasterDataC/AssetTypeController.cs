using Microsoft.AspNetCore.Mvc;
using ShareLibrary.Interfaces.IAssetMasterData;

namespace HrisAppNet8.Controllers.AssetMasterDataC
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetTypeController(IAssetType irepo) : ControllerBase
    {
        private readonly IAssetType irepo = irepo;

        [HttpPost("Create-Obj")]
        public async Task<ActionResult> CreateObj(AssetTypesT model)
        {
            await irepo.CreateObj(model);
            return Ok();
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<AssetTypesT>> UpdateObj(AssetTypesT model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<AssetTypesT>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<AssetTypesT>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<AssetTypesT>> GetSingleObj([FromQuery] int id)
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
