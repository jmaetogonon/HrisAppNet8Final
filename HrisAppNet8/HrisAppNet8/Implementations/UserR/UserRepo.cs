using ShareLibrary.Models.UserM.DTO;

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

        public async Task<List<UserMasterT>> GetAllObj() => await context.UserMasterT.Include(e => e.Employee).Include(e => e.Employee!.Department).Include(e => e.Employee!.SubPosition).Include(e => e.Employee!.SubPosition!.Position).Include(e => e.Employee!.Department)
                .OrderBy(em => em.EmployeeId).ToListAsync();

        public async Task<List<string>> GetAllExistingEmployeeId()
        {
            var users = await context.UserMasterT.ToListAsync();

            var employeeIds = users.Select(user => user.EmployeeId.ToString()).ToList();
            return employeeIds;
        }

        public async Task<UserMasterT> GetSingleObj(int id)
        {
            var obj = await context.UserMasterT.Include(e => e.Employee).Include(e => e.Employee!.SubPosition).Include(e => e.Employee!.SubPosition!.Position).Include(e => e.Employee!.Department).FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<bool> IsUsernameexist(string username)
        {
            if (await context.UserMasterT.AnyAsync(user => user.Username.ToLower()
                 .Equals(username.ToLower())))
            {
                return true;
            }
            return false;
        }

        public async Task<UserMasterT> UpdateObj(UserMasterT model)
        {
            var obj = await context.UserMasterT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Username = model.Username;
            obj.Password = model.Password;
            obj.Role = model.Role;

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
        public async Task<int> UpdatePassword(ChangePasswordDTO model)
        {
            var obj = await context.UserMasterT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return 0;

            if (obj.Password != model.CurrentPassword)
            {
                return 0; //password dont match
            }

            obj.Password = model.NewPassword;

            await context.SaveChangesAsync();
            return 1;
        }
        
        public async Task<bool> IsPasswordMatched(int userid, string password)
        {
            var obj = await context.UserMasterT.FirstOrDefaultAsync(x => x.Id == userid);
            if (obj is null) return false;

            if (obj.Password == password)
            {
                return true; //password dont match
            }

            return false;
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

        public async Task<List<AuditlogsT>> GetAllAuditlog() => await context.AuditlogsT.Include(e => e.EmployeeUSer).OrderByDescending(e => e.Date).ToListAsync();

        //public async Task<List<AuditlogsT>> GetAllAuditlog() => await context.AuditlogsT.Where(e => e.Date >= DateTime.Now.AddDays(-5).Date && e.Date <= DateTime.Now.Date).Include(e=>e.EmployeeUSer).OrderByDescending(e=>e.Date).ToListAsync();
        public async Task<List<AuditlogsT>> GetAllAuditlogDateRange(DateTime? start, DateTime? end)
        {
            if (end.HasValue)
            {
                end = end.Value.Date.AddDays(1).AddTicks(-1); // Set to the last moment of the end day
            }
            return await context.AuditlogsT
                .Where(e => e.Date >= start!.Value.Date && e.Date <= end)
                .Include(e => e.EmployeeUSer)
                .OrderByDescending(e => e.Date)
                .ToListAsync();
        }
        public async Task<List<AuditlogsT>> GetAllAuditlogDateRangeByUser(DateTime? start, DateTime? end, int empid)
        {
            if (end.HasValue)
            {
                end = end.Value.Date.AddDays(1).AddTicks(-1); // Set to the last moment of the end day
            }
           return await context.AuditlogsT.Where(e => e.Date >= start!.Value.Date && e.Date <= end!.Value.Date && e.EmployeeUserId == empid).Include(e => e.EmployeeUSer).OrderByDescending(e => e.Date).ToListAsync();
        }

        public async Task<List<AuditlogsT>> GetAllAuditlogByEmp(int id) => await context.AuditlogsT.Where(e => e.EmployeeUserId == id).Include(e => e.EmployeeUSer).OrderByDescending(e => e.Date).ToListAsync();

        public async Task<int> CleanAuditLogs()
        {
            try
            {
                var threeMonthsAgo = DateTime.Now.AddMonths(-3);

                // Retrieve logs older than three months
                var oldLogs = await context.AuditlogsT
                                            .Where(log => log.Date < threeMonthsAgo)
                                            .ToListAsync();

                if (oldLogs.Count == 0)
                {
                    return 1;
                }

                foreach (var item in oldLogs)
                {
                    AuditLogsArchiveT archive = new()
                    {
                        Id = 0,
                        EmployeeUserId = item.EmployeeUserId,
                        Action = item.Action,
                        Type = item.Type,
                        Module = item.Module,
                        Date = item.Date,
                    };
                    // Insert old logs into ExtractLogsModelArchive
                    context.AuditLogsArchiveT.Add(archive);

                    // remove old logs from ExtractLogsModel
                    context.AuditlogsT.Remove(item);

                    // Save changes to both contexts
                    await context.SaveChangesAsync();
                }
                return 1;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        #endregion AUDITLOGS
    }
}