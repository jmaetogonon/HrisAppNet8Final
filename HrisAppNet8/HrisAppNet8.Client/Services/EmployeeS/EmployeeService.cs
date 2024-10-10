using ShareLibrary.Interfaces.IEmployee;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.EmployeeS
{
    public class EmployeeService(HttpClient http) : IEmployeeM
    {
        private readonly HttpClient http = http;

        #region EMPLOYEE

        public async Task<string> CreateObj(EmployeeT model)
        {
            await http.PostAsJsonAsync("api/Employee/Create-Obj", model);
            return model.Verify_Id;
        }

        public async Task<EmployeeT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/Employee/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<EmployeeT>();
            return response!;
        }

        public async Task<List<EmployeeT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/Employee/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<EmployeeT>>();
            return response!;
        }

        public async Task<List<EmployeeT>> GetAllActiveEmployees()
        {
            var obj = await http.GetAsync("api/Employee/GetAllActiveEmployees");
            var response = await obj.Content.ReadFromJsonAsync<List<EmployeeT>>();
            return response!;
        }

        public async Task<EmployeeT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/Employee/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<EmployeeT>();
            return response!;
        }

        public async Task<EmployeeT> GetSingleObjByVerify(string verid)
        {
            var obj = await http.GetAsync($"api/Employee/GetSingleObjByVerify?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<EmployeeT>();
            return response!;
        }

        public async Task<EmployeeT> UpdateObj(EmployeeT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Employee/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<EmployeeT>();
            return response!;
        }

        public async Task<EmployeeT> UpdatePersonalDetails(Emp_PersonalDetailsDTO model)
        {
            var obj = await http.PutAsJsonAsync($"api/Employee/Update-PersonalDetail", model);
            var response = await obj.Content.ReadFromJsonAsync<EmployeeT>();
            return response!;
        }

        public async Task<EmployeeT> UpdateWorkInfo(Emp_WorkDetailsDTO model)
        {
            var obj = await http.PutAsJsonAsync($"api/Employee/Update-WorkInfo", model);
            var response = await obj.Content.ReadFromJsonAsync<EmployeeT>();
            return response!;
        }

        public async Task<EmployeeT> UpdateCompensation(Emp_WorkDetailsDTO model)
        {
            var obj = await http.PutAsJsonAsync($"api/Employee/Update-Compensation", model);
            var response = await obj.Content.ReadFromJsonAsync<EmployeeT>();
            return response!;
        }

        public async Task<EmployeeT> UpdateAddress(Emp_AddressDTO model)
        {
            var obj = await http.PutAsJsonAsync($"api/Employee/Update-Address", model);
            var response = await obj.Content.ReadFromJsonAsync<EmployeeT>();
            return response!;
        }

        public async Task<EmployeeT> UpdateEmerContact(Emp_AddressDTO model)
        {
            var obj = await http.PutAsJsonAsync($"api/Employee/Update-EmerContact", model);
            var response = await obj.Content.ReadFromJsonAsync<EmployeeT>();
            return response!;
        }

        public async Task<EmployeeT> UpdateRateHistoryDTO(Emp_RateHistoryDTO model)
        {
            var obj = await http.PutAsJsonAsync($"api/Employee/Update-RateHistoryDTO", model);
            var response = await obj.Content.ReadFromJsonAsync<EmployeeT>();
            return response!;
        }

        #endregion EMPLOYEE

        //====================================================================================================================================================================

        #region ADDRESS

        public async Task CreateAddress(Emp_AddressT model)
        {
            await http.PostAsJsonAsync("api/Employee/CreateAddress", model);
        }

        public async Task<Emp_AddressT> DeleteAddress(int id)
        {
            var obj = await http.DeleteAsync($"api/Employee/DeleteAddress?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_AddressT>();
            return response!;
        }

        public async Task<Emp_AddressT> GetAllAddressByEmp(string verid)
        {
            var obj = await http.GetAsync($"api/Employee/GetAllAddressByEmp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_AddressT>();
            return response!;
        }

        public async Task<Emp_AddressT> GetSingleAddress(int id)
        {
            var obj = await http.GetAsync($"api/Employee/GetSingleAddress?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_AddressT>();
            return response!;
        }

        public async Task<Emp_AddressT> UpdateAddress(Emp_AddressT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Employee/UpdateAddress", model);
            var response = await obj.Content.ReadFromJsonAsync<Emp_AddressT>();
            return response!;
        }

        #endregion ADDRESS

        //====================================================================================================================================================================

        #region EMPLOYMENT DATE

        public async Task CreateEmploymentDate(Emp_EmploymentDateT model)
        {
            await http.PostAsJsonAsync("api/Employee/CreateEmploymentDate", model);
        }

        public async Task<Emp_EmploymentDateT> DeleteEmploymentDate(int id)
        {
            var obj = await http.DeleteAsync($"api/Employee/DeleteEmploymentDate?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_EmploymentDateT>();
            return response!;
        }

        public async Task<Emp_EmploymentDateT> GetAllEmploymentDateByEmp(string verid)
        {
            var obj = await http.GetAsync($"api/Employee/GetAllEmploymentDateByEmp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_EmploymentDateT>();
            return response!;
        }

        public async Task<Emp_EmploymentDateT> GetSingleEmploymentDate(int id)
        {
            var obj = await http.GetAsync($"api/Employee/GetSingleEmploymentDate?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_EmploymentDateT>();
            return response!;
        }

        public async Task<List<Emp_EmploymentDateT>> GetAllEmploymentDateList()
        {
            var obj = await http.GetAsync("api/Employee/GetAllEmploymentDateList");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_EmploymentDateT>>();
            return response!;
        }

        public async Task<Emp_EmploymentDateT> UpdateEmploymentDate(Emp_EmploymentDateT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Employee/UpdateEmploymentDate", model);
            var response = await obj.Content.ReadFromJsonAsync<Emp_EmploymentDateT>();
            return response!;
        }

        #endregion EMPLOYMENT DATE

        //====================================================================================================================================================================

        #region PAYROLL

        public async Task CreatePayroll(Emp_PayrollT model)
        {
            await http.PostAsJsonAsync("api/Employee/CreatePayroll", model);
        }

        public async Task<Emp_PayrollT> DeletePayroll(int id)
        {
            var obj = await http.DeleteAsync($"api/Employee/DeletePayroll?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_PayrollT>();
            return response!;
        }

        public async Task<Emp_PayrollT> GetAllPayrollByEmp(string verid)
        {
            var obj = await http.GetAsync($"api/Employee/GetAllPayrollByEmp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_PayrollT>();
            return response!;
        }

        public async Task<List<Emp_PayrollT>> GetAllPayrollList()
        {
            var obj = await http.GetAsync("api/Employee/GetAllPayrollList");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_PayrollT>>();
            return response!;
        }

        public async Task<Emp_PayrollT> GetSinglePayroll(int id)
        {
            var obj = await http.GetAsync($"api/Employee/GetSinglePayroll?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_PayrollT>();
            return response!;
        }

        public async Task<Emp_PayrollT> UpdatePayroll(Emp_PayrollT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Employee/UpdatePayroll", model);
            var response = await obj.Content.ReadFromJsonAsync<Emp_PayrollT>();
            return response!;
        }

        #endregion PAYROLL

        //====================================================================================================================================================================

        #region POS HISTORY

        public async Task CreatePosHistory(Emp_PosHistoryT model)
        {
            await http.PostAsJsonAsync("api/Employee/CreatePosHistory", model);
        }

        public async Task<Emp_PosHistoryT> DeletePosHistory(int id)
        {
            var obj = await http.DeleteAsync($"api/Employee/DeletePosHistory?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_PosHistoryT>();
            return response!;
        }

        public async Task<List<Emp_PosHistoryT>> GetAllPosHistoryByEmp(string verid)
        {
            var obj = await http.GetAsync($"api/Employee/GetAllPosHistoryByEmp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_PosHistoryT>>();
            return response!;
        }

        public async Task<Emp_PosHistoryT> GetSinglePosHistory(int id)
        {
            var obj = await http.GetAsync($"api/Employee/GetSinglePosHistory?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_PosHistoryT>();
            return response!;
        }

        public async Task<Emp_PosHistoryT> GetLastEmpPosHistory(string verid)
        {
            var obj = await http.GetAsync($"api/Employee/GetLastEmpPosHistory?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_PosHistoryT>();
            return response!;
        }

        public async Task<Emp_PosHistoryT> UpdatePosHistory(Emp_PosHistoryT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Employee/OpenUpdatePosHistoryPanel", model);
            var response = await obj.Content.ReadFromJsonAsync<Emp_PosHistoryT>();
            return response!;
        }

        #endregion POS HISTORY

        //====================================================================================================================================================================

        #region RATE HISTORY

        public async Task CreateRateHistory(Emp_RateHistoryT model)
        {
            await http.PostAsJsonAsync("api/Employee/CreateRateHistory", model);
        }

        public async Task<Emp_RateHistoryT> DeleteRateHistory(int id)
        {
            var obj = await http.DeleteAsync($"api/Employee/DeleteRateHistory?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_RateHistoryT>();
            return response!;
        }

        public async Task<List<Emp_RateHistoryT>> GetAllRateHistoryByEmp(int id)
        {
            var obj = await http.GetAsync($"api/Employee/GetAllRateHistoryByEmp?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_RateHistoryT>>();
            return response!;
        }

        public async Task<Emp_RateHistoryT> GetSingleRateHistory(int id)
        {
            var obj = await http.GetAsync($"api/Employee/GetSingleRateHistory?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_RateHistoryT>();
            return response!;
        }

        public async Task<Emp_RateHistoryT> GetLastHistoryWithoutDateEnded(int empid)
        {
            var obj = await http.GetAsync($"api/Employee/GetLastHistoryWithoutDateEnded?empid={empid}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_RateHistoryT>();
            return response!;
        }

        public async Task<Emp_RateHistoryT> UpdateRateHistory(Emp_RateHistoryT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Employee/UpdateRateHistory", model);
            var response = await obj.Content.ReadFromJsonAsync<Emp_RateHistoryT>();
            return response!;
        }

        #endregion RATE HISTORY

        //====================================================================================================================================================================

        #region RATE HISTORY

        public async Task CreateForEval(Emp_EvaluationT model)
        {
            await http.PostAsJsonAsync("api/Employee/CreateForEval", model);
        }

        public async Task<Emp_EvaluationT> DeleteForEval(int id)
        {
            var obj = await http.DeleteAsync($"api/Employee/DeleteForEval?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_EvaluationT>();
            return response!;
        }

        public async Task<List<Emp_EvaluationT>> GetAllForEval()
        {
            var obj = await http.GetAsync($"api/Employee/GetAllForEval");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_EvaluationT>>();
            return response!;
        }

        public async Task<Emp_EvaluationT> GetSingleForEval(int id)
        {
            var obj = await http.GetAsync($"api/Employee/GetSingleForEval?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_EvaluationT>();
            return response!;
        }

        public async Task<Emp_EvaluationT> UpdateForEval(Emp_EvaluationT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Employee/UpdateForEval", model);
            var response = await obj.Content.ReadFromJsonAsync<Emp_EvaluationT>();
            return response!;
        }

        public async Task<Emp_EvaluationT> GenerateStatus(string verifyId, DateTime datehired, string _evalStatus)
        {
            var obj = await http.GetAsync($"api/Employee/GenerateStatus?verifyId={verifyId}&&datehired={datehired}&&_evalStatus={_evalStatus}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_EvaluationT>();
            return response!;
        }

        #endregion RATE HISTORY

        //====================================================================================================================================================================

        #region LEAVE CREDIT

        public async Task CreateLeaveCredit(Emp_LeaveCreditT model)
        {
            await http.PostAsJsonAsync("api/Employee/CreateLeaveCredit", model);
        }

        public async Task<Emp_LeaveCreditT> GetAllLeaveCreditByEmp(int empid)
        {
            var obj = await http.GetAsync($"api/Employee/GetAllLeaveCreditByEmp?empid={empid}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_LeaveCreditT>();
            return response!;
        }

        public async Task<double> GetCountExistLeaveCred(int empid, string type)
        {
            var obj = await http.GetAsync($"api/Employee/GetCountExistLeaveCred?empid={empid}&type={type}");
            var response = await obj.Content.ReadFromJsonAsync<double>();
            return response!;
        }

        public async Task<Emp_LeaveCreditT> UpdateLeaveCredit(Emp_LeaveCreditT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Employee/UpdateLeaveCredit", model);
            var response = await obj.Content.ReadFromJsonAsync<Emp_LeaveCreditT>();
            return response!;
        }

        public async Task CreateLeaveHistory(Emp_LeaveHistoryT model)
        {
            await http.PostAsJsonAsync("api/Employee/CreateLeaveHistory", model);
        }

        public async Task<Emp_LeaveHistoryT> UpdateLeaveStatus(Emp_LeaveHistoryT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Employee/UpdateLeaveStatus", model);
            var response = await obj.Content.ReadFromJsonAsync<Emp_LeaveHistoryT>();
            return response!;
        }
        public async Task<List<Emp_LeaveHistoryT>> GetAllLeaveHistoryByEmpForThisYear(int empid)
        {
            var obj = await http.GetAsync($"api/Employee/GetAllLeaveHistoryByEmpForThisYear?empid={empid}");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_LeaveHistoryT>>();
            return response!;
        }
        public async Task<List<Emp_LeaveHistoryT>> GetAllLeaveHistoryForThisYear()
        {
            var obj = await http.GetAsync($"api/Employee/GetAllLeaveHistoryForThisYear");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_LeaveHistoryT>>();
            return response!;
        }

        #endregion LEAVE CREDIT

        //====================================================================================================================================================================

        #region IMAGE

        public async Task<EmpPictureT> GetImageProfileModel(string verCode)
        {
            var obj = await http.GetAsync($"api/Employee/GetImageProfileModel?verCode={verCode}");
            var response = await obj.Content.ReadFromJsonAsync<EmpPictureT>();
            return response!;
        }

        public async Task<byte[]> GetImageByte(string verCode, int gender)
        {
            var obj = await http.GetAsync($"api/Employee/GetImageByte?verCode={verCode}&gender={gender}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        public async Task<string> CreateEmpImage(EmpPictureT model)
        {
            var obj = await http.PostAsJsonAsync("api/Employee/CreateEmpImage", model);
            var response = await obj.Content.ReadFromJsonAsync<string>();
            return response!;
        }

        public async Task<EmpPictureT> UpdateEmpImage(EmpPictureT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Employee/UpdateEmpImage", model);
            var response = await obj.Content.ReadFromJsonAsync<EmpPictureT>();
            return response!;
        }

        #endregion IMAGE

        //====================================================================================================================================================================

        #region DOCUMENT

        public async Task<string> CreateEmpDocument(DocumentT model)
        {
            var obj = await http.PostAsJsonAsync("api/Employee/CreateEmpDocument", model);
            var response = await obj.Content.ReadFromJsonAsync<string>();
            return response!;
        }

        public async Task<List<DocumentT>> GetAllDocuments(string verifyid)
        {
            var obj = await http.GetAsync($"api/Employee/GetAllDocuments?verifyid={verifyid}");
            var response = await obj.Content.ReadFromJsonAsync<List<DocumentT>>();
            return response!;
        }

        public async Task<byte[]> GetDocumentByte(string verCode, string filename)
        {
            var obj = await http.GetAsync($"api/Employee/GetDocumentByte?verCode={verCode}&filename={filename}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        public async Task<int> IsDocuFileNameExist(string verCode, string fileName)
        {
            var obj = await http.GetAsync($"api/Employee/IsDocuFileNameExist?verCode={verCode}&fileName={fileName}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        #endregion DOCUMENT

        //====================================================================================================================================================================

        #region EMP_POSHISTORY

        public async Task<List<Emp_PosHistoryT>> GetEmpPosHistoryDateEndedIsNotNullByPosCode(string poscode)
        {
            var obj = await http.GetAsync($"api/Employee/GetEmpPosHistoryDateEndedIsNotNullByPosCode?poscode={poscode}");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_PosHistoryT>>();
            return response!;
        }

        #endregion EMP_POSHISTORY
    }
}