namespace HrisAppNet8.Implementations.UserR
{
    public class UserRepo(DataContext context) : IUserM
    {
        private readonly DataContext context = context;

        #region USER

        public async Task CreateObj(UserMasterT model)
        {
            context.UserMasterT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<UserMasterT> DeleteObj(int id)
        {
            var obj = await context.UserMasterT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.UserMasterT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<UserMasterT>> GetAllObj() => await context.UserMasterT.ToListAsync();

        public async Task<UserMasterT> GetSingleObj(int id)
        {
            var obj = await context.UserMasterT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<UserMasterT> UpdateObj(UserMasterT model)
        {
            var obj = await context.UserMasterT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Username = model.Username;
            obj.Password = model.Password;

            await context.SaveChangesAsync();
            var returnobj = await context.UserMasterT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }
        public async Task<UserMasterT> UpdateLoginStatus(UserMasterT model)
        {
            var obj = await context.UserMasterT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.LoginStatus = model.LoginStatus;

            await context.SaveChangesAsync();
            var returnobj = await context.UserMasterT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        #endregion USER

        //====================================================================================================================================================================

        #region AUDITLOGS

        public async Task CreateAuditlog(int userId, string action, string type, string module)
        {
            var _model = new AuditlogsT()
            {
                EmployeeUserId = userId,
                Action = action,
                Type = type,
                Module = module,
                Date = DateTime.Now,
            };

            context.AuditlogsT.Add(_model);
            await context.SaveChangesAsync();
        }

        public async Task<List<AuditlogsT>> GetAllAuditlog() => await context.AuditlogsT.ToListAsync();

        public async Task<List<AuditlogsT>> GetAllAuditlogByEmp(int id) => await context.AuditlogsT.Where(e => e.Id == id).ToListAsync();

        #endregion AUDITLOGS
    }
}