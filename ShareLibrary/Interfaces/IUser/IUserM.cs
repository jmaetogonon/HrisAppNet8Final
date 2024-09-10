using ShareLibrary.Models.MasterDataM;
using ShareLibrary.Models.UserM;
using ShareLibrary.Models.UserM.AuditLogM;

namespace ShareLibrary.Interfaces.IUser
{
    public interface IUserM
    {
        #region USER

        Task CreateObj(UserMasterT model);

        Task<UserMasterT> UpdateObj(UserMasterT model);
        Task<UserMasterT> UpdateLoginStatus(UserMasterT model);

        Task<UserMasterT> DeleteObj(int id);

        Task<List<UserMasterT>> GetAllObj();

        Task<UserMasterT> GetSingleObj(int id);

        #endregion USER

        //====================================================================================================================================================================

        #region AUDITLOGS

        Task CreateAuditlog(int userId, string action, string type, string module);

        Task<List<AuditlogsT>> GetAllAuditlog();

        Task<List<AuditlogsT>> GetAllAuditlogByEmp(int id);

        #endregion AUDITLOGS
    }
}