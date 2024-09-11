using ShareLibrary.Models.UserM;
using ShareLibrary.Models.UserM.AuditLogM;
using ShareLibrary.Models.UserM.DTO;

namespace ShareLibrary.Interfaces.IUser
{
    public interface IUserM
    {
        #region USER

        Task CreateObj(UserMasterT model);

        Task<UserMasterT> UpdateObj(UserMasterT model);

        Task<UserMasterT> UpdateLoginStatus(UserMasterT model);
        Task<int> UpdatePassword(ChangePasswordDTO model);
        Task<bool> IsPasswordMatched(int userid, string password);

        Task<UserMasterT> DeleteObj(int id);

        Task<List<UserMasterT>> GetAllObj();

        Task<List<string>> GetAllExistingEmployeeId();

        Task<UserMasterT> GetSingleObj(int id);

        Task<bool> IsUsernameexist(string username);

        #endregion USER

        //====================================================================================================================================================================

        #region AUDITLOGS

        Task CreateAuditlog(int userId, string action, string type, string module);

        Task<List<AuditlogsT>> GetAllAuditlog();
        Task<List<AuditlogsT>> GetAllAuditlogDateRange(DateTime? start, DateTime? end);
        Task<List<AuditlogsT>> GetAllAuditlogDateRangeByUser(DateTime? start, DateTime? end, int empid);

        Task<List<AuditlogsT>> GetAllAuditlogByEmp(int id);
        Task<int> CleanAuditLogs();

        #endregion AUDITLOGS
    }
}