using Microsoft.AspNetCore.Mvc;
using ShareLibrary.Models.EmployeeM.DTOs;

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
        public async Task<ActionResult<string>> CreateObj(EmployeeT model)
        {
            var obj = await irepo.CreateObj(model);
            return Ok(obj);
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<EmployeeT>> UpdateObj(EmployeeT model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpPut("Update-PersonalDetail")]
        public async Task<ActionResult<EmployeeT>> UpdatePersonalDetails(Emp_PersonalDetailsDTO model)
        {
            var obj = await irepo.UpdatePersonalDetails(model);
            return Ok(obj);
        }
        [HttpPut("Update-WorkInfo")]
        public async Task<ActionResult<EmployeeT>> UpdateWorkInfo(Emp_WorkDetailsDTO model)
        {
            var obj = await irepo.UpdateWorkInfo(model);
            return Ok(obj);
        }
        
        [HttpPut("Update-Compensation")]
        public async Task<ActionResult<EmployeeT>> UpdateCompensation(Emp_WorkDetailsDTO model)
        {
            var obj = await irepo.UpdateCompensation(model);
            return Ok(obj);
        }

        [HttpPut("Update-Address")]
        public async Task<ActionResult<EmployeeT>> UpdateAddress(Emp_AddressDTO model)
        {
            var obj = await irepo.UpdateAddress(model);
            return Ok(obj);
        }

        [HttpPut("Update-EmerContact")]
        public async Task<ActionResult<EmployeeT>> UpdateEmerContact(Emp_AddressDTO model)
        {
            var obj = await irepo.UpdateEmerContact(model);
            return Ok(obj);
        }

        [HttpPut("Update-RateHistoryDTO")]
        public async Task<ActionResult<EmployeeT>> UpdateRateHistoryDTO(Emp_RateHistoryDTO model)
        {
            var obj = await irepo.UpdateRateHistoryDTO(model);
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
        

        [HttpGet("GetAllActiveEmployees")]
        public async Task<ActionResult<List<EmployeeT>>> GetAllActiveEmployees()
        {
            var obj = await irepo.GetAllActiveEmployees();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<EmployeeT>> GetSingleObj([FromQuery] int id)
        {
            var obj = await irepo.GetSingleObj(id);
            return Ok(obj);
        }

        [HttpGet("GetSingleObjByVerify")]
        public async Task<ActionResult<EmployeeT>> GetSingleObjByVerify([FromQuery] string verid)
        {
            var obj = await irepo.GetSingleObjByVerify(verid);
            return Ok(obj);
        }

        #endregion EMPLOYEE

        //====================================================================================================================================================================

        #region ADDRESS

        [HttpPost("CreateAddress")]
        public async Task<ActionResult> CreateAddress(Emp_AddressT model)
        {
            await irepo.CreateAddress(model);
            return Ok();
        }

        [HttpPut("UpdateAddress")]
        public async Task<ActionResult<Emp_AddressT>> UpdateAddress(Emp_AddressT model)
        {
            var obj = await irepo.UpdateAddress(model);
            return Ok(obj);
        }

        [HttpDelete("DeleteAddress")]
        public async Task<ActionResult<Emp_AddressT>> DeleteAddress([FromQuery] int id)
        {
            var obj = await irepo.DeleteAddress(id);
            return Ok(obj);
        }

        [HttpGet("GetAllAddressByEmp")]
        public async Task<ActionResult<Emp_AddressT>> GetAllAddressByEmp([FromQuery] string verid)
        {
            var obj = await irepo.GetAllAddressByEmp(verid);
            return Ok(obj);
        }

        [HttpGet("GetSingleAddress")]
        public async Task<ActionResult<Emp_AddressT>> GetSingleAddress([FromQuery] int id)
        {
            var obj = await irepo.GetSingleAddress(id);
            return Ok(obj);
        }

        #endregion ADDRESS

        //====================================================================================================================================================================

        #region EMPLOYMENT DATE

        [HttpPost("CreateEmploymentDate")]
        public async Task<ActionResult> CreateEmploymentDate(Emp_EmploymentDateT model)
        {
            await irepo.CreateEmploymentDate(model);
            return Ok();
        }

        [HttpPut("UpdateEmploymentDate")]
        public async Task<ActionResult<Emp_EmploymentDateT>> UpdateEmploymentDate(Emp_EmploymentDateT model)
        {
            var obj = await irepo.UpdateEmploymentDate(model);
            return Ok(obj);
        }

        [HttpDelete("DeleteEmploymentDate")]
        public async Task<ActionResult<Emp_EmploymentDateT>> DeleteEmploymentDate([FromQuery] int id)
        {
            var obj = await irepo.DeleteEmploymentDate(id);
            return Ok(obj);
        }

        [HttpGet("GetAllEmploymentDateByEmp")]
        public async Task<ActionResult<Emp_EmploymentDateT>> GetAllEmploymentDateByEmp([FromQuery] string verid)
        {
            var obj = await irepo.GetAllEmploymentDateByEmp(verid);
            return Ok(obj);
        }


        [HttpGet("GetAllEmploymentDateList")]
        public async Task<ActionResult<List<Emp_EmploymentDateT>>> GetAllEmploymentDateList()
        {
            var obj = await irepo.GetAllEmploymentDateList();
            return Ok(obj);
        }

        [HttpGet("GetSingleEmploymentDate")]
        public async Task<ActionResult<Emp_EmploymentDateT>> GetSingleEmploymentDate([FromQuery] int id)
        {
            var obj = await irepo.GetSingleEmploymentDate(id);
            return Ok(obj);
        }

        #endregion EMPLOYMENT DATE

        //====================================================================================================================================================================

        #region PAYROLL

        [HttpPost("CreatePayroll")]
        public async Task<ActionResult> CreatePayroll(Emp_PayrollT model)
        {
            await irepo.CreatePayroll(model);
            return Ok();
        }

        [HttpPut("UpdatePayroll")]
        public async Task<ActionResult<Emp_PayrollT>> UpdatePayroll(Emp_PayrollT model)
        {
            var obj = await irepo.UpdatePayroll(model);
            return Ok(obj);
        }

        [HttpDelete("DeletePayroll")]
        public async Task<ActionResult<Emp_PayrollT>> DeletePayroll([FromQuery] int id)
        {
            var obj = await irepo.DeletePayroll(id);
            return Ok(obj);
        }

        [HttpGet("GetAllPayrollByEmp")]
        public async Task<ActionResult<Emp_PayrollT>> GetAllPayrollByEmp([FromQuery] string verid)
        {
            var obj = await irepo.GetAllPayrollByEmp(verid);
            return Ok(obj);
        }

        [HttpGet("GetAllPayrollList")]
        public async Task<ActionResult<List<Emp_PayrollT>>> GetAllPayrollList()
        {
            var obj = await irepo.GetAllPayrollList();
            return Ok(obj);
        }

        [HttpGet("GetSinglePayroll")]
        public async Task<ActionResult<Emp_PayrollT>> GetSinglePayroll([FromQuery] int id)
        {
            var obj = await irepo.GetSinglePayroll(id);
            return Ok(obj);
        }

        #endregion PAYROLL

        //====================================================================================================================================================================

        #region POS HISTORY

        [HttpPost("CreatePosHistory")]
        public async Task<ActionResult> CreatePosHistory(Emp_PosHistoryT model)
        {
            await irepo.CreatePosHistory(model);
            return Ok();
        }

        [HttpPut("UpdatePosHistory")]
        public async Task<ActionResult<Emp_PosHistoryT>> UpdatePosHistory(Emp_PosHistoryT model)
        {
            var obj = await irepo.UpdatePosHistory(model);
            return Ok(obj);
        }

        [HttpDelete("DeletePosHistory")]
        public async Task<ActionResult<Emp_PosHistoryT>> DeletePosHistory([FromQuery] int id)
        {
            var obj = await irepo.DeletePosHistory(id);
            return Ok(obj);
        }

        [HttpGet("GetAllPosHistoryByEmp")]
        public async Task<ActionResult<List<Emp_PosHistoryT>>> GetAllPosHistoryByEmp([FromQuery] string verid)
        {
            var obj = await irepo.GetAllPosHistoryByEmp(verid);
            return Ok(obj);
        }

        [HttpGet("GetSinglePosHistory")]
        public async Task<ActionResult<Emp_PosHistoryT>> GetSinglePosHistory([FromQuery] int id)
        {
            var obj = await irepo.GetSinglePosHistory(id);
            return Ok(obj);
        }
        [HttpGet("GetLastEmpPosHistory")]
        public async Task<ActionResult<Emp_PosHistoryT>> GetLastEmpPosHistory([FromQuery]string verid)
        {
            var obj = await irepo.GetLastEmpPosHistory(verid);
            return Ok(obj);
        }

        #endregion POS HISTORY

        //====================================================================================================================================================================

        #region RATE HISTORY

        [HttpPost("CreateRateHistory")]
        public async Task<ActionResult> CreateRateHistory(Emp_RateHistoryT model)
        {
            await irepo.CreateRateHistory(model);
            return Ok();
        }

        [HttpPut("UpdateRateHistory")]
        public async Task<ActionResult<Emp_RateHistoryT>> UpdateRateHistory(Emp_RateHistoryT model)
        {
            var obj = await irepo.UpdateRateHistory(model);
            return Ok(obj);
        }

        [HttpDelete("DeleteRateHistory")]
        public async Task<ActionResult<Emp_RateHistoryT>> DeleteRateHistory([FromQuery] int id)
        {
            var obj = await irepo.DeleteRateHistory(id);
            return Ok(obj);
        }

        [HttpGet("GetAllRateHistoryByEmp")]
        public async Task<ActionResult<List<Emp_RateHistoryT>>> GetAllRateHistoryByEmp([FromQuery] int id)
        {
            var obj = await irepo.GetAllRateHistoryByEmp(id);
            return Ok(obj);
        }

        [HttpGet("GetSingleRateHistory")]
        public async Task<ActionResult<Emp_RateHistoryT>> GetSingleRateHistory([FromQuery] int id)
        {
            var obj = await irepo.GetSingleRateHistory(id);
            return Ok(obj);
        }

        [HttpGet("GetLastHistoryWithoutDateEnded")]
        public async Task<ActionResult<Emp_RateHistoryT>> GetLastHistoryWithoutDateEnded([FromQuery] int empid)
        {
            var obj = await irepo.GetLastHistoryWithoutDateEnded(empid);
            return Ok(obj);
        }

        #endregion RATE HISTORY

        //====================================================================================================================================================================

        #region FOR EVAL

        [HttpPost("CreateForEval")]
        public async Task<ActionResult> CreateForEval(Emp_EvaluationT model)
        {
            await irepo.CreateForEval(model);
            return Ok();
        }

        [HttpPut("UpdateForEval")]
        public async Task<ActionResult<Emp_EvaluationT>> UpdateForEval(Emp_EvaluationT model)
        {
            var obj = await irepo.UpdateForEval(model);
            return Ok(obj);
        }

        [HttpDelete("DeleteForEval")]
        public async Task<ActionResult<Emp_EvaluationT>> DeleteForEval([FromQuery] int id)
        {
            var obj = await irepo.DeleteForEval(id);
            return Ok(obj);
        }

        [HttpGet("GetAllForEval")]
        public async Task<ActionResult<List<Emp_EvaluationT>>> GetAllForEval()
        {
            var obj = await irepo.GetAllForEval();
            return Ok(obj);
        }

        [HttpGet("GetSingleForEval")]
        public async Task<ActionResult<Emp_EvaluationT>> GetSingleForEval([FromQuery] int id)
        {
            var obj = await irepo.GetSingleForEval(id);
            return Ok(obj);
        }

        [HttpGet("GenerateStatus")]
        public async Task<ActionResult<Emp_EvaluationT>> GenerateStatus([FromQuery] string verifyId, [FromQuery] DateTime datehired, [FromQuery] string _evalStatus)
        {
            var obj = await irepo.GenerateStatus(verifyId, datehired, _evalStatus);
            return Ok(obj);
        }

        #endregion FOR EVAL

        //====================================================================================================================================================================
        #region LEAVE CREDITS

        [HttpPost("CreateLeaveCredit")]
        public async Task<ActionResult> CreateLeaveCredit(Emp_LeaveCreditT model)
        {
            await irepo.CreateLeaveCredit(model);
            return Ok();
        }
        [HttpPut("UpdateLeaveCredit")]
        public async Task<ActionResult<Emp_LeaveCreditT>> UpdateLeaveCredit(Emp_LeaveCreditT model)
        {
            var obj = await irepo.UpdateLeaveCredit(model);
            return Ok(obj);
        }


        [HttpGet("GetAllLeaveCreditByEmp")]
        public async Task<ActionResult<Emp_LeaveCreditT>> GetAllLeaveCreditByEmp([FromQuery] int empid)
        {
            var obj = await irepo.GetAllLeaveCreditByEmp(empid);
            return Ok(obj);
        }
        
        [HttpGet("GetCountExistLeaveCred")]
        public async Task<ActionResult<double>> GetCountExistLeaveCred([FromQuery] int empid,[FromQuery] string type)
        {
            var obj = await irepo.GetCountExistLeaveCred(empid, type);
            return Ok(obj);
        }

        [HttpPost("CreateLeaveHistory")]
        public async Task<ActionResult> CreateLeaveHistory(Emp_LeaveHistoryT model)
        {
            await irepo.CreateLeaveHistory(model);
            return Ok();
        }

        [HttpPut("UpdateLeaveStatus")]
        public async Task<ActionResult<Emp_LeaveHistoryT>> UpdateLeaveStatus(Emp_LeaveHistoryT model)
        {
            var obj = await irepo.UpdateLeaveStatus(model);
            return Ok(obj);
        }


        [HttpGet("GetAllLeaveHistoryByEmpForThisYear")]
        public async Task<ActionResult<List<Emp_LeaveHistoryT>>> GetAllLeaveHistoryByEmpForThisYear([FromQuery] int empid)
        {
            var obj = await irepo.GetAllLeaveHistoryByEmpForThisYear(empid);
            return Ok(obj);
        }

        [HttpGet("GetAllLeaveHistoryForThisYear()")]
        public async Task<ActionResult<List<Emp_LeaveHistoryT>>> GetAllLeaveHistoryForThisYear()
        {
            var obj = await irepo.GetAllLeaveHistoryForThisYear();
            return Ok(obj);
        }

        #endregion FOR EVAL

        //====================================================================================================================================================================

        #region IMAGE

        [HttpGet("GetImageProfileModel")]
        public async Task<ActionResult<EmpPictureT>> GetImageProfileModel([FromQuery] string verCode)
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

        [HttpPost("CreateEmpImage")]
        public async Task<ActionResult<string>> CreateEmpImage(EmpPictureT model)
        {
            var filePath = Path.Combine(_evs.ContentRootPath, "EmployeeImages", model.Verify_Id + "_" + model.LastName);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            EmpPictureT _Model = new()
            {
                EmployeeNo = model.EmployeeNo,
                Img_Filename = model.Img_Filename,
                Img_Contenttype = model.Img_Contenttype,
                Img_URL = filePath,
                DivisionId = model.DivisionId,
                LastName = model.LastName,
                DepartmentId = model.DepartmentId,
                Img_Data = null,
                Img_Date = DateTime.Now.Date,
                Verify_Id = model.Verify_Id,
            };
            var obj = await irepo.CreateEmpImage(_Model);
            return Ok(obj);
        }


        [HttpPut("UpdateEmpImage")]
        public async Task<ActionResult<EmpPictureT>> UpdateEmpImage(EmpPictureT model)
        {
            var filePath = Path.Combine(_evs.ContentRootPath, "EmployeeImages", model.Verify_Id + "_" + model.LastName);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            var obj = await irepo.UpdateEmpImage(model);
            return Ok(obj);
        }
        #endregion IMAGE

        //====================================================================================================================================================================

        #region DOCUMENTS


        [HttpPost("CreateEmpDocument")]
        public async Task<ActionResult<string>> CreateEmpDocument(DocumentT model)
        {
            var filePath = Path.Combine(_evs.ContentRootPath, "EmployeeImages", model.Verify_Id + "_" + model.LastName);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            DocumentT _Model = new()
            {
                EmployeeNo = model.EmployeeNo,
                Img_Filename = model.Img_Filename,
                Img_Contenttype = model.Img_Contenttype,
                Img_URL = filePath,
                DivisionId = model.DivisionId,
                LastName = model.LastName,
                DepartmentId = model.DepartmentId,
                Img_Data = null,
                Img_Date = DateTime.Now.Date,
                Verify_Id = model.Verify_Id,
            };
            var obj = await irepo.CreateEmpDocument(_Model);
            return Ok(obj);
        }


        [HttpGet("GetAllDocuments")]
        public async Task<ActionResult<List<DocumentT>>> GetAllDocuments([FromQuery] string verifyid)
        {
            var obj = await irepo.GetAllDocuments(verifyid);
            return Ok(obj);
        }


        [HttpGet("GetDocumentByte")]
        public async Task<ActionResult<byte[]>> GetDocumentByte([FromQuery] string verCode, string filename)
        {
            var obj = await irepo.GetDocumentByte(verCode, filename);
            return Ok(obj);
        }


        [HttpGet("IsDocuFileNameExist")]
        public async Task<ActionResult<int>> IsDocuFileNameExist([FromQuery] string verCode, [FromQuery] string fileName)
        {
            return await irepo.IsDocuFileNameExist(verCode, fileName);
        }
        #endregion
        //====================================================================================================================================================================

        #region EMP_POSHISTORY

        [HttpGet("GetEmpPosHistoryDateEndedIsNotNullByPosCode")]
        public async Task<ActionResult<List<Emp_PosHistoryT>>> GetEmpPosHistoryDateEndedIsNotNullByPosCode([FromQuery] string poscode)
        {
            var obj = await irepo.GetEmpPosHistoryDateEndedIsNotNullByPosCode(poscode);
            return Ok(obj);
        }

        #endregion EMP_POSHISTORY
    }
}