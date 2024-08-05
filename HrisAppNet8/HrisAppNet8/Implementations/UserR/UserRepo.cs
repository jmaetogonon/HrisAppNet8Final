namespace HrisAppNet8.Implementations.UserR
{
    public class UserRepo(DataContext context) : IUserM
    {
        private readonly DataContext context = context;


        #region AUDITLOGS
        public async Task CreateAuditlog(int userId, string action, string type)
        {
            var _model = new AuditlogsT()
            {
                EmployeeUserId = userId,
                Action = action,
                Type = type,
                Date = DateTime.Now,
            };

            context.AuditlogsT.Add(_model);
            await context.SaveChangesAsync();
        }

        public async Task<List<AuditlogsT>> GetAllAuditlog() => await context.AuditlogsT.ToListAsync();

        public async Task<List<AuditlogsT>> GetAllAuditlogByEmp(int id) => await context.AuditlogsT.Where(e => e.Id == id).ToListAsync();
        #endregion

    }
}