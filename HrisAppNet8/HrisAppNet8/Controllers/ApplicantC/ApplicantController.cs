using Microsoft.AspNetCore.Mvc;

namespace HrisAppNet8.Controllers.ApplicantC
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicantController(IWebHostEnvironment evs, IApplicant irepo) : ControllerBase
    {
        private readonly IWebHostEnvironment _evs = evs ?? throw new ArgumentNullException(nameof(evs));
        private readonly IApplicant irepo = irepo;

        #region APPLICANT

        [HttpPost("Create-Obj")]
        public async Task<ActionResult<string>> CreateObj(ApplicantT model)
        {
            var obj = await irepo.CreateObj(model);
            return Ok(obj);
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<ApplicantT>> UpdateObj(ApplicantT model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<ApplicantT>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<ApplicantT>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<ApplicantT>> GetSingleObj([FromQuery] int id)
        {
            var obj = await irepo.GetSingleObj(id);
            return Ok(obj);
        }

        #endregion APPLICANT

        //====================================================================================================================================================================

        #region ADDRESS

        [HttpPost("CreateAddress")]
        public async Task<ActionResult> CreateAddress(App_AddressT model)
        {
            await irepo.CreateAddress(model);
            return Ok();
        }

        [HttpPut("UpdateAddress")]
        public async Task<ActionResult<App_AddressT>> UpdateAddress(App_AddressT model)
        {
            var obj = await irepo.UpdateAddress(model);
            return Ok(obj);
        }

        [HttpDelete("DeleteAddress")]
        public async Task<ActionResult<App_AddressT>> DeleteAddress([FromQuery] int id)
        {
            var obj = await irepo.DeleteAddress(id);
            return Ok(obj);
        }

        [HttpGet("GetAllAddressByEmp")]
        public async Task<ActionResult<App_AddressT>> GetAllAddressByEmp([FromQuery] string verid)
        {
            var obj = await irepo.GetAllAddressByEmp(verid);
            return Ok(obj);
        }

        [HttpGet("GetSingleAddress")]
        public async Task<ActionResult<App_AddressT>> GetSingleAddress([FromQuery] int id)
        {
            var obj = await irepo.GetSingleAddress(id);
            return Ok(obj);
        }

        #endregion ADDRESS

        //====================================================================================================================================================================

        #region IMAGE

        [HttpGet("GetImageProfileModel")]
        public async Task<ActionResult<App_PictureT>> GetImageProfileModel([FromQuery] string verCode)
        {
            var obj = await irepo.GetImageProfileModel(verCode);
            return Ok(obj);
        }

        [HttpGet("GetImageByte")]
        public async Task<ActionResult<byte[]>> GetImageByte([FromQuery] string verCode, [FromQuery] int gender)
        {
            var obj = await irepo.GetImageByte(verCode, gender);
            return Ok(obj);
        }

        [HttpPost("CreateAppImage")]
        public async Task<ActionResult<string>> CreateAppImage(App_PictureT model)
        {
            var filePath = Path.Combine(_evs.ContentRootPath, "ApplicantImages", model.Verify_Id + "_" + model.LastName);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            App_PictureT _Model = new()
            {
                Img_Filename = model.Img_Filename,
                Img_Contenttype = model.Img_Contenttype,
                Img_URL = filePath,
                LastName = model.LastName,
                Img_Data = null,
                Img_Date = DateTime.Now.Date,
                Verify_Id = model.Verify_Id,
            };
            var obj = await irepo.CreateAppImage(_Model);
            return Ok(obj);
        }

        [HttpPut("UpdateAppImage")]
        public async Task<ActionResult<App_PictureT>> UpdateAppImage(App_PictureT model)
        {
            var filePath = Path.Combine(_evs.ContentRootPath, "ApplicantImages", model.Verify_Id + "_" + model.LastName);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            var obj = await irepo.UpdateAppImage(model);
            return Ok(obj);
        }

        #endregion IMAGE
    }
}