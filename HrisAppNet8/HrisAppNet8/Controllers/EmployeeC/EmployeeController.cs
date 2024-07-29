using Microsoft.AspNetCore.Mvc;
using ShareLibrary.Interfaces.IEmployee;
using ShareLibrary.Models.EmployeeM;

namespace HrisAppNet8.Controllers.EmployeeC
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController(IWebHostEnvironment evs, IEmployeeM irepo) : ControllerBase
    {
        private readonly IWebHostEnvironment _evs = evs ?? throw new ArgumentNullException(nameof(evs));
        private readonly IEmployeeM irepo = irepo;


        #region EMPLOYEE
        [HttpPost("Create-Obj")]
        public async Task<ActionResult> CreateObj(EmployeeT model)
        {
            await irepo.CreateObj(model);
            return Ok();
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<EmployeeT>> UpdateObj(EmployeeT model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<EmployeeT>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<EmployeeT>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<EmployeeT>> GetSingleObj([FromQuery] int id)
        {
            var obj = await irepo.GetSingleObj(id);
            return Ok(obj);
        }
        #endregion

        #region IMAGE
        [HttpGet("GetImageByte")]
        public async Task<ActionResult<byte[]>> GetImageByte([FromQuery] string verCode, [FromQuery] int gender)
        {
            var obj = await irepo.GetImageByte(verCode, gender);
            return Ok(obj);
        }
        #endregion

        #region EMP_POSHISTORY
        [HttpGet("GetEmpPosHistoryDateEndedIsNotNullByPosCode")]
        public async Task<ActionResult<List<Emp_PosHistoryT>>> GetEmpPosHistoryDateEndedIsNotNullByPosCode([FromQuery] string poscode)
        {
            var obj = await irepo.GetEmpPosHistoryDateEndedIsNotNullByPosCode(poscode);
            return Ok(obj);
        }
        #endregion
    }
}
