using Microsoft.AspNetCore.Mvc;

namespace HrisAppNet8.Controllers.MasterDataC
{
    [Route("api/[controller]")]
    [ApiController]
    public class PositionController(IPosition irepo) : ControllerBase
    {
        private readonly IPosition irepo = irepo;

        #region POSITION

        [HttpPost("Create-Obj")]
        public async Task<ActionResult> CreateObj(PositionT model)
        {
            await irepo.CreateObj(model);
            return Ok();
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<PositionT>> UpdateObj(PositionT model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<PositionT>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<PositionT>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<PositionT>> GetSingleObj([FromQuery] int id)
        {
            var obj = await irepo.GetSingleObj(id);
            return Ok(obj);
        }

        [HttpGet("GetSingleObjByEmpId")]
        public async Task<ActionResult<PositionT>> GetSingleObjByEmpId([FromQuery] int id)
        {
            var obj = await irepo.GetSingleObjByEmpId(id);
            return Ok(obj);
        }

        #endregion POSITION

        //===========================================================================================================================================================================

        #region MP EXTERNAL

        [HttpPost("Create-MPExternal")]
        public async Task<ActionResult> CreateMPExternal(PosMPExternalT model)
        {
            await irepo.CreateMPExternal(model);
            return Ok();
        }

        [HttpPut("Update-MPExternal")]
        public async Task<ActionResult<PosMPExternalT>> UpdateMPExternal(PosMPExternalT model)
        {
            var obj = await irepo.UpdateMPExternal(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-MPExternal")]
        public async Task<ActionResult<PosMPExternalT>> DeleteMPExternal([FromQuery] int id)
        {
            var obj = await irepo.DeleteMPExternal(id);
            return Ok(obj);
        }

        [HttpGet("All-MPExternal")]
        public async Task<ActionResult<List<PosMPExternalT>>> GetAllMPExternal()
        {
            var obj = await irepo.GetAllMPExternal();
            return Ok(obj);
        }

        [HttpGet("Single-MPExternal")]
        public async Task<ActionResult<PosMPExternalT>> GetSingleMPExternal([FromQuery] int id)
        {
            var obj = await irepo.GetSingleMPExternal(id);
            return Ok(obj);
        }

        #endregion MP EXTERNAL

        //===========================================================================================================================================================================

        #region EDUC

        [HttpPost("Create-Educ")]
        public async Task<ActionResult> CreateEduc(PositionEducT model)
        {
            await irepo.CreateEduc(model);
            return Ok();
        }

        [HttpPut("Update-Educ")]
        public async Task<ActionResult<PositionEducT>> UpdateEduc(PositionEducT model)
        {
            var obj = await irepo.UpdateEduc(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Educ")]
        public async Task<ActionResult<PositionEducT>> DeleteEduc([FromQuery] int id)
        {
            var obj = await irepo.DeleteEduc(id);
            return Ok(obj);
        }

        [HttpGet("All-Educ")]
        public async Task<ActionResult<List<PositionEducT>>> GetAllEduc([FromQuery] string poscode)
        {
            var obj = await irepo.GetAllEduc(poscode);
            return Ok(obj);
        }

        [HttpGet("Exist-Educ")]
        public async Task<ActionResult<int>> GetExistEduc([FromQuery] string vercode)
        {
            var obj = await irepo.GetExistEduc(vercode);
            return Ok(obj);
        }

        #endregion EDUC

        //===========================================================================================================================================================================

        #region WORK EXP

        [HttpPost("Create-WorkExp")]
        public async Task<ActionResult> CreateWorkExp(PositionWorkExpT model)
        {
            await irepo.CreateWorkExp(model);
            return Ok();
        }

        [HttpPut("Update-WorkExp")]
        public async Task<ActionResult<PositionWorkExpT>> UpdateWorkExp(PositionWorkExpT model)
        {
            var obj = await irepo.UpdateWorkExp(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-WorkExp")]
        public async Task<ActionResult<PositionWorkExpT>> DeleteWorkExp([FromQuery] int id)
        {
            var obj = await irepo.DeleteWorkExp(id);
            return Ok(obj);
        }

        [HttpGet("All-WorkExp")]
        public async Task<ActionResult<List<PositionWorkExpT>>> GetAllWorkExp([FromQuery] string poscode)
        {
            var obj = await irepo.GetAllWorkExp(poscode);
            return Ok(obj);
        }

        [HttpGet("Exist-WorkExp")]
        public async Task<ActionResult<int>> GetExistWorkExp([FromQuery] string vercode)
        {
            var obj = await irepo.GetExistWorkExp(vercode);
            return Ok(obj);
        }

        #endregion WORK EXP

        //===========================================================================================================================================================================

        #region TECH

        [HttpPost("Create-Tech")]
        public async Task<ActionResult> CreateTech(PositionTechSkillT model)
        {
            await irepo.CreateTech(model);
            return Ok();
        }

        [HttpPut("Update-Tech")]
        public async Task<ActionResult<PositionTechSkillT>> UpdateTech(PositionTechSkillT model)
        {
            var obj = await irepo.UpdateTech(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Tech")]
        public async Task<ActionResult<PositionTechSkillT>> DeleteTech([FromQuery] int id)
        {
            var obj = await irepo.DeleteTech(id);
            return Ok(obj);
        }

        [HttpGet("All-Tech")]
        public async Task<ActionResult<List<PositionTechSkillT>>> GetAllTech([FromQuery] string poscode)
        {
            var obj = await irepo.GetAllTech(poscode);
            return Ok(obj);
        }

        [HttpGet("Exist-Tech")]
        public async Task<ActionResult<int>> GetExistTech([FromQuery] string vercode)
        {
            var obj = await irepo.GetExistTech(vercode);
            return Ok(obj);
        }

        #endregion TECH

        //===========================================================================================================================================================================

        #region KNOW

        [HttpPost("Create-Know")]
        public async Task<ActionResult> CreateKnow(PositionKnowledgeT model)
        {
            await irepo.CreateKnow(model);
            return Ok();
        }

        [HttpPut("Update-Know")]
        public async Task<ActionResult<PositionKnowledgeT>> UpdateKnow(PositionKnowledgeT model)
        {
            var obj = await irepo.UpdateKnow(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Know")]
        public async Task<ActionResult<PositionKnowledgeT>> DeleteKnow([FromQuery] int id)
        {
            var obj = await irepo.DeleteKnow(id);
            return Ok(obj);
        }

        [HttpGet("All-Know")]
        public async Task<ActionResult<List<PositionKnowledgeT>>> GetAllKnow([FromQuery] string poscode)
        {
            var obj = await irepo.GetAllKnow(poscode);
            return Ok(obj);
        }

        [HttpGet("Exist-Know")]
        public async Task<ActionResult<int>> GetExistKnow([FromQuery] string vercode)
        {
            var obj = await irepo.GetExistKnow(vercode);
            return Ok(obj);
        }

        #endregion KNOW

        //===========================================================================================================================================================================

        #region APP

        [HttpPost("Create-App")]
        public async Task<ActionResult> CreateApp(PositionComAppT model)
        {
            await irepo.CreateApp(model);
            return Ok();
        }

        [HttpPut("Update-App")]
        public async Task<ActionResult<PositionComAppT>> UpdateApp(PositionComAppT model)
        {
            var obj = await irepo.UpdateApp(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-App")]
        public async Task<ActionResult<PositionComAppT>> DeleteApp([FromQuery] int id)
        {
            var obj = await irepo.DeleteApp(id);
            return Ok(obj);
        }

        [HttpGet("All-App")]
        public async Task<ActionResult<List<PositionComAppT>>> GetAllApp([FromQuery] string poscode)
        {
            var obj = await irepo.GetAllApp(poscode);
            return Ok(obj);
        }

        [HttpGet("Exist-App")]
        public async Task<ActionResult<int>> GetExistApp([FromQuery] string vercode)
        {
            var obj = await irepo.GetExistApp(vercode);
            return Ok(obj);
        }

        #endregion APP

        //===========================================================================================================================================================================

        #region SUBPOSITION

        [HttpPost("Create-SubPos")]
        public async Task<ActionResult> CreateSubPos(SubPositionT model)
        {
            await irepo.CreateSubPos(model);
            return Ok();
        }

        [HttpPut("Update-SubPos")]
        public async Task<ActionResult<SubPositionT>> UpdateSubPos(SubPositionT model)
        {
            var obj = await irepo.UpdateSubPos(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-SubPos")]
        public async Task<ActionResult<SubPositionT>> DeleteSubPos([FromQuery] int id)
        {
            var obj = await irepo.DeleteSubPos(id);
            return Ok(obj);
        }

        [HttpGet("All-SubPos")]
        public async Task<ActionResult<List<SubPositionT>>> GetAllSubPos()
        {
            var obj = await irepo.GetAllSubPos();
            return Ok(obj);
        }

        [HttpGet("All-SubPos-ByPos")]
        public async Task<ActionResult<List<SubPositionT>>> GetAllSubPosByPos([FromQuery] string code)
        {
            var obj = await irepo.GetAllSubPosByPos(code);
            return Ok(obj);
        }

        [HttpGet("GetExistingSubPosCount")]
        public async Task<ActionResult<int>> GetExistingSubPosCount([FromQuery] int posid)
        {
            var obj = await irepo.GetExistingSubPosCount(posid);
            return Ok(obj);
        }

        [HttpGet("Single-SubPos")]
        public async Task<ActionResult<SubPositionT>> GetSingleSubPos([FromQuery] int id)
        {
            var obj = await irepo.GetSingleSubPos(id);
            return Ok(obj);
        }

        #endregion SUBPOSITION
    }
}