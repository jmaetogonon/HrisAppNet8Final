using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HrisAppNet8.Controllers.MasterDataC
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController(IDepartment irepo) : ControllerBase
    {
        private readonly IDepartment irepo = irepo;

        [HttpPost("Create-Obj")]
        public async Task<ActionResult<string>> CreateObj(DepartmentT model)
        {
            await irepo.CreateObj(model);
            return Ok();
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<DepartmentT>> UpdateObj(DepartmentT model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<DepartmentT>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<DepartmentT>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<DepartmentT>> GetSingleObj([FromQuery] int id)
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
        public async Task<ActionResult<int>> IsSharedExist([FromQuery]int divid)
        {
            var obj = await irepo.IsSharedExist(divid);
            return Ok(obj);
        }
    }
}
