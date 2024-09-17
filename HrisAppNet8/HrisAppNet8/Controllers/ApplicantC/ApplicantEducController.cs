using Microsoft.AspNetCore.Mvc;
using ShareLibrary.Models.ApplicantM.AppEduc;

namespace HrisAppNet8.Controllers.ApplicantC
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicantEducController(IApplicantEduc irepo) : ControllerBase
    {
        private readonly IApplicantEduc irepo = irepo;

        [HttpPost("CreatePrimary")]
        public async Task<ActionResult> CreatePrimary(App_PrimaryT model)
        {
            await irepo.CreatePrimary(model);
            return Ok();
        }

        [HttpDelete("DeletePrimary")]
        public async Task<ActionResult<App_PrimaryT>> DeletePrimary([FromQuery] int id)
        {
            var obj = await irepo.DeletePrimary(id);
            return Ok(obj);
        }

        [HttpGet("GetPrimaryByApp")]
        public async Task<ActionResult<List<App_PrimaryT>>> GetPrimaryByApp([FromQuery] string verid)
        {
            var obj = await irepo.GetPrimaryByApp(verid);
            return Ok(obj);
        }

        //===========================================================================================================================================================================
        [HttpPost("CreateSecondary")]
        public async Task<ActionResult> CreateSecondary(App_SecondaryT model)
        {
            await irepo.CreateSecondary(model);
            return Ok();
        }

        [HttpDelete("DeleteSecondary")]
        public async Task<ActionResult<App_SecondaryT>> DeleteSecondary([FromQuery] int id)
        {
            var obj = await irepo.DeleteSecondary(id);
            return Ok(obj);
        }

        [HttpGet("GetSecondaryByApp")]
        public async Task<ActionResult<List<App_SecondaryT>>> GetSecondaryByApp([FromQuery] string verid)
        {
            var obj = await irepo.GetSecondaryByApp(verid);
            return Ok(obj);
        }

        //===========================================================================================================================================================================

        [HttpPost("CreateSenior")]
        public async Task<ActionResult> CreateSenior(App_SeniorHST model)
        {
            await irepo.CreateSenior(model);
            return Ok();
        }

        [HttpDelete("DeleteSenior")]
        public async Task<ActionResult<App_SeniorHST>> DeleteSenior([FromQuery] int id)
        {
            var obj = await irepo.DeleteSenior(id);
            return Ok(obj);
        }

        [HttpGet("GetSeniorByApp")]
        public async Task<ActionResult<List<App_SeniorHST>>> GetSeniorByApp([FromQuery] string verid)
        {
            var obj = await irepo.GetSeniorByApp(verid);
            return Ok(obj);
        }

        //===========================================================================================================================================================================

        [HttpPost("CreateCollege")]
        public async Task<ActionResult> CreateCollege(App_CollegeT model)
        {
            await irepo.CreateCollege(model);
            return Ok();
        }

        [HttpDelete("DeleteCollege")]
        public async Task<ActionResult<App_CollegeT>> DeleteCollege([FromQuery] int id)
        {
            var obj = await irepo.DeleteCollege(id);
            return Ok(obj);
        }

        [HttpGet("GetCollegeByApp")]
        public async Task<ActionResult<List<App_CollegeT>>> GetCollegeByApp([FromQuery] string verid)
        {
            var obj = await irepo.GetCollegeByApp(verid);
            return Ok(obj);
        }

        //===========================================================================================================================================================================

        [HttpPost("CreateMasteral")]
        public async Task<ActionResult> CreateMasteral(App_MasteralT model)
        {
            await irepo.CreateMasteral(model);
            return Ok();
        }

        [HttpDelete("DeleteMasteral")]
        public async Task<ActionResult<App_MasteralT>> DeleteMasteral([FromQuery] int id)
        {
            var obj = await irepo.DeleteMasteral(id);
            return Ok(obj);
        }

        [HttpGet("GetMasteralByApp")]
        public async Task<ActionResult<List<App_MasteralT>>> GetMasteralByApp([FromQuery] string verid)
        {
            var obj = await irepo.GetMasteralByApp(verid);
            return Ok(obj);
        }

        //===========================================================================================================================================================================

        [HttpPost("CreateDoctorate")]
        public async Task<ActionResult> CreateDoctorate(App_DoctorateT model)
        {
            await irepo.CreateDoctorate(model);
            return Ok();
        }

        [HttpDelete("DeleteDoctorate")]
        public async Task<ActionResult<App_DoctorateT>> DeleteDoctorate([FromQuery] int id)
        {
            var obj = await irepo.DeleteDoctorate(id);
            return Ok(obj);
        }

        [HttpGet("GetDoctorateByApp")]
        public async Task<ActionResult<List<App_DoctorateT>>> GetDoctorateByApp([FromQuery] string verid)
        {
            var obj = await irepo.GetDoctorateByApp(verid);
            return Ok(obj);
        }

        //===========================================================================================================================================================================

        [HttpPost("CreateUndergraduate")]
        public async Task<ActionResult> CreateUndergraduate(App_UndergraduateT model)
        {
            await irepo.CreateUndergraduate(model);
            return Ok();
        }

        [HttpDelete("DeleteUndergraduate")]
        public async Task<ActionResult<App_UndergraduateT>> DeleteUndergraduate([FromQuery] int id)
        {
            var obj = await irepo.DeleteUndergraduate(id);
            return Ok(obj);
        }

        [HttpGet("GetUndergraduateByApp")]
        public async Task<ActionResult<List<App_UndergraduateT>>> GetUndergraduateByApp([FromQuery] string verid)
        {
            var obj = await irepo.GetUndergraduateByApp(verid);
            return Ok(obj);
        }

        //===========================================================================================================================================================================

        [HttpPost("CreateOtherEduc")]
        public async Task<ActionResult> CreateOtherEduc(App_OtherEducT model)
        {
            await irepo.CreateOtherEduc(model);
            return Ok();
        }

        [HttpDelete("DeleteOtherEduc")]
        public async Task<ActionResult<App_OtherEducT>> DeleteOtherEduc([FromQuery] int id)
        {
            var obj = await irepo.DeleteOtherEduc(id);
            return Ok(obj);
        }

        [HttpGet("GetOtherEducByApp")]
        public async Task<ActionResult<List<App_OtherEducT>>> GetOtherEducByApp([FromQuery] string verid)
        {
            var obj = await irepo.GetOtherEducByApp(verid);
            return Ok(obj);
        }
        //===========================================================================================================================================================================

        [HttpPost("CreateTraining")]
        public async Task<ActionResult> CreateTraining(App_TrainingT model)
        {
            await irepo.CreateTraining(model);
            return Ok();
        }

        [HttpDelete("DeleteTraining")]
        public async Task<ActionResult<App_TrainingT>> DeleteTraining([FromQuery] int id)
        {
            var obj = await irepo.DeleteTraining(id);
            return Ok(obj);
        }

        [HttpGet("GetTrainingByApp")]
        public async Task<ActionResult<List<App_TrainingT>>> GetTrainingByApp([FromQuery] string verid)
        {
            var obj = await irepo.GetTrainingByApp(verid);
            return Ok(obj);
        }
        //===========================================================================================================================================================================

        [HttpPost("CreateProfBg")]
        public async Task<ActionResult> CreateProfBg(App_ProfBackgroundT model)
        {
            await irepo.CreateProfBg(model);
            return Ok();
        }

        [HttpDelete("DeleteProfBg")]
        public async Task<ActionResult<App_ProfBackgroundT>> DeleteProfBg([FromQuery] int id)
        {
            var obj = await irepo.DeleteProfBg(id);
            return Ok(obj);
        }

        [HttpGet("GetProfBgByApp")]
        public async Task<ActionResult<List<App_ProfBackgroundT>>> GetProfBgByApp([FromQuery] string verid)
        {
            var obj = await irepo.GetProfBgByApp(verid);
            return Ok(obj);
        }
        //===========================================================================================================================================================================

        [HttpPost("CreateLicense")]
        public async Task<ActionResult> CreateLicense(App_LicenseT model)
        {
            await irepo.CreateLicense(model);
            return Ok();
        }

        [HttpDelete("DeleteLicense")]
        public async Task<ActionResult<App_LicenseT>> DeleteLicense([FromQuery] int id)
        {
            var obj = await irepo.DeleteLicense(id);
            return Ok(obj);
        }

        [HttpGet("GetLicenseByApp")]
        public async Task<ActionResult<List<App_LicenseT>>> GetLicenseByApp([FromQuery] string verid)
        {
            var obj = await irepo.GetLicenseByApp(verid);
            return Ok(obj);
        }
    }
}
