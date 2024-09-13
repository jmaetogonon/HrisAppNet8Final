using Microsoft.AspNetCore.Mvc;

namespace HrisAppNet8.Controllers.SettingsC.AttendanceSettingC
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceSettingController(IAttendanceSettings irepo) : ControllerBase
    {
        private readonly IAttendanceSettings irepo = irepo;

        #region BIO IP

        [HttpPost("Create-Obj")]
        public async Task<ActionResult> CreateObj(BioIPModel model)
        {
            await irepo.CreateObj(model);
            return Ok();
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<BioIPModel>> UpdateObj(BioIPModel model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<BioIPModel>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<BioIPModel>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<BioIPModel>> GetSingleObj([FromQuery] int id)
        {
            var obj = await irepo.GetSingleObj(id);
            return Ok(obj);
        }

        #endregion BIO IP

        //====================================================================================================================================================================

        #region EXTRACT LOG

        [HttpPost("Create-ExtractLog")]
        public async Task<ActionResult> CreateExtractLog(ExtractLogsModel model)
        {
            await irepo.CreateExtractLog(model);
            return Ok();
        }

        [HttpPut("Update-ExtractLog")]
        public async Task<ActionResult<ExtractLogsModel>> UpdateExtractLog(ExtractLogsModel model)
        {
            var obj = await irepo.UpdateExtractLog(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-ExtractLog")]
        public async Task<ActionResult<ExtractLogsModel>> DeleteExtractLog([FromQuery] int id)
        {
            var obj = await irepo.DeleteExtractLog(id);
            return Ok(obj);
        }

        [HttpGet("All-ExtractLog")]
        public async Task<ActionResult<List<ExtractLogsModel>>> GetAllExtractLog()
        {
            var obj = await irepo.GetAllExtractLog();
            return Ok(obj);
        }

        [HttpGet("Single-ExtractLog")]
        public async Task<ActionResult<ExtractLogsModel>> GetSingleExtractLog([FromQuery] int id)
        {
            var obj = await irepo.GetSingleExtractLog(id);
            return Ok(obj);
        }

        [HttpGet("GetExtractingCheckingModel")]
        public async Task<ActionResult<ExtractLogsModel>> GetExtractingCheckingModel()
        {
            var obj = await irepo.GetExtractingCheckingModel();
            return Ok(obj);
        }

        [HttpGet("GetExistExtract")]
        public async Task<ActionResult<int>> GetExistExtract([FromQuery] string status)
        {
            var obj = await irepo.GetExistExtract(status);
            return Ok(obj);
        }
        [HttpGet("CleanExtractLog")]
        public async Task<ActionResult<int>> CleanExtractLog()
        {
            var obj = await irepo.CleanExtractLog();
            return Ok(obj);
        }

        #endregion EXTRACT LOG
    }
}