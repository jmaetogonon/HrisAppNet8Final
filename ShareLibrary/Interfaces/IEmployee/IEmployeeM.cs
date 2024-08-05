using ShareLibrary.Models.EmployeeM;

namespace ShareLibrary.Interfaces.IEmployee
{
    public interface IEmployeeM
    {
        #region EMPLOYEE

        Task<string> CreateObj(EmployeeT model);

        Task<EmployeeT> UpdateObj(EmployeeT model);

        Task<EmployeeT> DeleteObj(int id);

        Task<List<EmployeeT>> GetAllObj();

        Task<EmployeeT> GetSingleObj(int id);

        Task<EmployeeT> GetSingleObjByVerify(string verid);

        #endregion EMPLOYEE

        //====================================================================================================================================================================

        #region ADDRESS

        Task CreateAddress(Emp_AddressT model);

        Task<Emp_AddressT> UpdateAddress(Emp_AddressT model);

        Task<Emp_AddressT> DeleteAddress(int id);

        Task<Emp_AddressT> GetAllAddressByEmp(string verid);

        Task<Emp_AddressT> GetSingleAddress(int id);

        #endregion ADDRESS

        //====================================================================================================================================================================

        #region EMPLOYMENT DATE

        Task CreateEmploymentDate(Emp_EmploymentDateT model);

        Task<Emp_EmploymentDateT> UpdateEmploymentDate(Emp_EmploymentDateT model);

        Task<Emp_EmploymentDateT> DeleteEmploymentDate(int id);

        Task<Emp_EmploymentDateT> GetAllEmploymentDateByEmp(string verid);

        Task<Emp_EmploymentDateT> GetSingleEmploymentDate(int id);

        #endregion EMPLOYMENT DATE

        //====================================================================================================================================================================

        #region PAYROLL

        Task CreatePayroll(Emp_PayrollT model);

        Task<Emp_PayrollT> UpdatePayroll(Emp_PayrollT model);

        Task<Emp_PayrollT> DeletePayroll(int id);

        Task<Emp_PayrollT> GetAllPayrollByEmp(string verid);

        Task<Emp_PayrollT> GetSinglePayroll(int id);

        #endregion PAYROLL

        //====================================================================================================================================================================

        #region POS HISOTRY

        Task CreatePosHistory(Emp_PosHistoryT model);

        Task<Emp_PosHistoryT> UpdatePosHistory(Emp_PosHistoryT model);

        Task<Emp_PosHistoryT> DeletePosHistory(int id);

        Task<Emp_PosHistoryT> GetAllPosHistoryByEmp(string verid);

        Task<Emp_PosHistoryT> GetSinglePosHistory(int id);

        Task<List<Emp_PosHistoryT>> GetEmpPosHistoryDateEndedIsNotNullByPosCode(string poscode);

        #endregion POS HISOTRY

        //====================================================================================================================================================================

        #region RATE HISTORY

        Task CreateRateHistory(Emp_RateHistoryT model);

        Task<Emp_RateHistoryT> UpdateRateHistory(Emp_RateHistoryT model);

        Task<Emp_RateHistoryT> DeleteRateHistory(int id);

        Task<Emp_RateHistoryT> GetAllRateHistoryByEmp(int id);

        Task<Emp_RateHistoryT> GetSingleRateHistory(int id);
        Task<Emp_RateHistoryT> GetLastHistoryWithoutDateEnded(int empid);

        #endregion RATE HISTORY

        //====================================================================================================================================================================
        #region LEAVE CREDITS
        Task CreateLeaveCredit(Emp_LeaveCreditT model);

        Task<Emp_LeaveCreditT> UpdateLeaveCredit(Emp_LeaveCreditT model);

        Task<Emp_LeaveCreditT> GetAllLeaveCreditByEmp(string verid);

        #endregion
        //====================================================================================================================================================================

        #region FOR EVAL

        Task CreateForEval(Emp_EvaluationT model);

        Task<Emp_EvaluationT> UpdateForEval(Emp_EvaluationT model);

        Task<Emp_EvaluationT> DeleteForEval(int id);

        Task<List<Emp_EvaluationT>> GetAllForEval();

        Task<Emp_EvaluationT> GetSingleForEval(int id);

        Task<Emp_EvaluationT> GenerateStatus(string verifyId, DateTime datehired, string _evalStatus);

        #endregion FOR EVAL

        //====================================================================================================================================================================

        #region EMP IMAGE

        Task<byte[]> GetImageByte(string verCode, int gender);
        Task<string> CreateEmpImage(EmpPictureT model);
        #endregion EMP IMAGE

        //====================================================================================================================================================================


        #region EMP PDFS
        Task<string> CreateEmpDocument(DocumentT model);

        #endregion
    }
}