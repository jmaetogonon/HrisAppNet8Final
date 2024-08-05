using ShareLibrary.Models.UserM.AuditLogM;

namespace ShareLibrary.Interfaces.IUser
{
    public interface IUserM
    {
        Task CreateAuditlog(int userId, string action, string type);
        Task<List<AuditlogsT>> GetAllAuditlog();
        Task<List<AuditlogsT>> GetAllAuditlogByEmp(int id);
    }
}
