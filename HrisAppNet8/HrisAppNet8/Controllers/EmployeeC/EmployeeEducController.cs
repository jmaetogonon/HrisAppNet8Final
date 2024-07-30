using Microsoft.AspNetCore.Mvc;

namespace HrisAppNet8.Controllers.EmployeeC
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeEducController(IEmployeeEduc irepo) : ControllerBase
    {
        private readonly IEmployeeEduc irepo = irepo;

        [HttpPost("CreatePrimary")]
        public async Task<ActionResult> CreatePrimary(Emp_PrimaryT model)
        {
            await irepo.CreatePrimary(model);
            return Ok();
        }

        [HttpDelete("DeletePrimary")]
        public async Task<ActionResult<Emp_PrimaryT>> DeletePrimary([FromQuery] int id)
        {
            var obj = await irepo.DeletePrimary(id);
            return Ok(obj);
        }

        [HttpGet("GetPrimaryByEmp")]
        public async Task<ActionResult<List<Emp_PrimaryT>>> GetPrimaryByEmp([FromQuery] string verid)
        {
            var obj = await irepo.GetPrimaryByEmp(verid);
            return Ok(obj);
        }

        //===========================================================================================================================================================================
        [HttpPost("CreateSecondary")]
        public async Task<ActionResult> CreateSecondary(Emp_SecondaryT model)
        {
            await irepo.CreateSecondary(model);
            return Ok();
        }

        [HttpDelete("DeleteSecondary")]
        public async Task<ActionResult<Emp_SecondaryT>> DeleteSecondary([FromQuery] int id)
        {
            var obj = await irepo.DeleteSecondary(id);
            return Ok(obj);
        }

        [HttpGet("GetSecondaryByEmp")]
        public async Task<ActionResult<List<Emp_SecondaryT>>> GetSecondaryByEmp([FromQuery] string verid)
        {
            var obj = await irepo.GetSecondaryByEmp(verid);
            return Ok(obj);
        }

        //===========================================================================================================================================================================

        [HttpPost("CreateSenior")]
        public async Task<ActionResult> CreateSenior(Emp_SeniorHST model)
        {
            await irepo.CreateSenior(model);
            return Ok();
        }

        [HttpDelete("DeleteSenior")]
        public async Task<ActionResult<Emp_SeniorHST>> DeleteSenior([FromQuery] int id)
        {
            var obj = await irepo.DeleteSenior(id);
            return Ok(obj);
        }

        [HttpGet("GetSeniorByEmp")]
        public async Task<ActionResult<List<Emp_SeniorHST>>> GetSeniorByEmp([FromQuery] string verid)
        {
            var obj = await irepo.GetSeniorByEmp(verid);
            return Ok(obj);
        }

        //===========================================================================================================================================================================

        [HttpPost("CreateCollege")]
        public async Task<ActionResult> CreateCollege(Emp_CollegeT model)
        {
            await irepo.CreateCollege(model);
            return Ok();
        }

        [HttpDelete("DeleteCollege")]
        public async Task<ActionResult<Emp_CollegeT>> DeleteCollege([FromQuery] int id)
        {
            var obj = await irepo.DeleteCollege(id);
            return Ok(obj);
        }

        [HttpGet("GetCollegeByEmp")]
        public async Task<ActionResult<List<Emp_CollegeT>>> GetCollegeByEmp([FromQuery] string verid)
        {
            var obj = await irepo.GetCollegeByEmp(verid);
            return Ok(obj);
        }

        //===========================================================================================================================================================================

        [HttpPost("CreateMasteral")]
        public async Task<ActionResult> CreateMasteral(Emp_MasteralT model)
        {
            await irepo.CreateMasteral(model);
            return Ok();
        }

        [HttpDelete("DeleteMasteral")]
        public async Task<ActionResult<Emp_MasteralT>> DeleteMasteral([FromQuery] int id)
        {
            var obj = await irepo.DeleteMasteral(id);
            return Ok(obj);
        }

        [HttpGet("GetMasteralByEmp")]
        public async Task<ActionResult<List<Emp_MasteralT>>> GetMasteralByEmp([FromQuery] string verid)
        {
            var obj = await irepo.GetMasteralByEmp(verid);
            return Ok(obj);
        }

        //===========================================================================================================================================================================

        [HttpPost("CreateDoctorate")]
        public async Task<ActionResult> CreateDoctorate(Emp_DoctorateT model)
        {
            await irepo.CreateDoctorate(model);
            return Ok();
        }

        [HttpDelete("DeleteDoctorate")]
        public async Task<ActionResult<Emp_DoctorateT>> DeleteDoctorate([FromQuery] int id)
        {
            var obj = await irepo.DeleteDoctorate(id);
            return Ok(obj);
        }

        [HttpGet("GetDoctorateByEmp")]
        public async Task<ActionResult<List<Emp_DoctorateT>>> GetDoctorateByEmp([FromQuery] string verid)
        {
            var obj = await irepo.GetDoctorateByEmp(verid);
            return Ok(obj);
        }

        //===========================================================================================================================================================================

        [HttpPost("CreateUndergraduate")]
        public async Task<ActionResult> CreateUndergraduate(Emp_UndergraduateT model)
        {
            await irepo.CreateUndergraduate(model);
            return Ok();
        }

        [HttpDelete("DeleteUndergraduate")]
        public async Task<ActionResult<Emp_UndergraduateT>> DeleteUndergraduate([FromQuery] int id)
        {
            var obj = await irepo.DeleteUndergraduate(id);
            return Ok(obj);
        }

        [HttpGet("GetUndergraduateByEmp")]
        public async Task<ActionResult<List<Emp_UndergraduateT>>> GetUndergraduateByEmp([FromQuery] string verid)
        {
            var obj = await irepo.GetUndergraduateByEmp(verid);
            return Ok(obj);
        }

        //===========================================================================================================================================================================

        [HttpPost("CreateOtherEduc")]
        public async Task<ActionResult> CreateOtherEduc(Emp_OtherEducT model)
        {
            await irepo.CreateOtherEduc(model);
            return Ok();
        }

        [HttpDelete("DeleteOtherEduc")]
        public async Task<ActionResult<Emp_OtherEducT>> DeleteOtherEduc([FromQuery] int id)
        {
            var obj = await irepo.DeleteOtherEduc(id);
            return Ok(obj);
        }

        [HttpGet("GetOtherEducByEmp")]
        public async Task<ActionResult<List<Emp_OtherEducT>>> GetOtherEducByEmp([FromQuery] string verid)
        {
            var obj = await irepo.GetOtherEducByEmp(verid);
            return Ok(obj);
        }
        //===========================================================================================================================================================================

        [HttpPost("CreateTraining")]
        public async Task<ActionResult> CreateTraining(Emp_TrainingT model)
        {
            await irepo.CreateTraining(model);
            return Ok();
        }

        [HttpDelete("DeleteTraining")]
        public async Task<ActionResult<Emp_TrainingT>> DeleteTraining([FromQuery] int id)
        {
            var obj = await irepo.DeleteTraining(id);
            return Ok(obj);
        }

        [HttpGet("GetTrainingByEmp")]
        public async Task<ActionResult<List<Emp_TrainingT>>> GetTrainingByEmp([FromQuery] string verid)
        {
            var obj = await irepo.GetTrainingByEmp(verid);
            return Ok(obj);
        }
        //===========================================================================================================================================================================

        [HttpPost("CreateProfBg")]
        public async Task<ActionResult> CreateProfBg(Emp_ProfBackgroundT model)
        {
            await irepo.CreateProfBg(model);
            return Ok();
        }

        [HttpDelete("DeleteProfBg")]
        public async Task<ActionResult<Emp_ProfBackgroundT>> DeleteProfBg([FromQuery] int id)
        {
            var obj = await irepo.DeleteProfBg(id);
            return Ok(obj);
        }

        [HttpGet("GetProfBgByEmp")]
        public async Task<ActionResult<List<Emp_ProfBackgroundT>>> GetProfBgByEmp([FromQuery] string verid)
        {
            var obj = await irepo.GetProfBgByEmp(verid);
            return Ok(obj);
        }
        //===========================================================================================================================================================================

        [HttpPost("CreateLicense")]
        public async Task<ActionResult> CreateLicense(Emp_LicenseT model)
        {
            await irepo.CreateLicense(model);
            return Ok();
        }

        [HttpDelete("DeleteLicense")]
        public async Task<ActionResult<Emp_LicenseT>> DeleteLicense([FromQuery] int id)
        {
            var obj = await irepo.DeleteLicense(id);
            return Ok(obj);
        }

        [HttpGet("GetLicenseByEmp")]
        public async Task<ActionResult<List<Emp_LicenseT>>> GetLicenseByEmp([FromQuery] string verid)
        {
            var obj = await irepo.GetLicenseByEmp(verid);
            return Ok(obj);
        }
    }
}