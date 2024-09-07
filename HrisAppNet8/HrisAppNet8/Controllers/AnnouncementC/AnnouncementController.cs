using Microsoft.AspNetCore.Mvc;

namespace HrisAppNet8.Controllers.AnnouncementC
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnnouncementController(IAnnouncementM irepo) : ControllerBase
    {
        private readonly IAnnouncementM irepo = irepo;

        [HttpPost("Create-Obj")]
        public async Task<ActionResult> CreateObj(AnnouncementT model)
        {
            await irepo.CreateObj(model);
            return Ok();
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<AnnouncementT>> UpdateObj(AnnouncementT model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<AnnouncementT>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<AnnouncementT>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }
        
        [HttpGet("GetActiveObj")]
        public async Task<ActionResult<List<AnnouncementT>>> GetActiveObj()
        {
            var obj = await irepo.GetActiveObj();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<AnnouncementT>> GetSingleObj([FromQuery] int id)
        {
            var obj = await irepo.GetSingleObj(id);
            return Ok(obj);
        }
    }
}
