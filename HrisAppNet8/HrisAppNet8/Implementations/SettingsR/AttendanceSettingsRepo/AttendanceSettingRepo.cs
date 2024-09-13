namespace HrisAppNet8.Implementations.SettingsR.AttendanceSettingsRepo
{
    public class AttendanceSettingRepo(DataContext context) : IAttendanceSettings
    {
        private readonly DataContext context = context;

        #region BIO IP

        public async Task CreateObj(BioIPModel model)
        {
            context.BioIPModel.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<BioIPModel> DeleteObj(int id)
        {
            var obj = await context.BioIPModel.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.BioIPModel.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<BioIPModel>> GetAllObj() => await context.BioIPModel.ToListAsync();

        public async Task<BioIPModel> GetSingleObj(int id)
        {
            var obj = await context.BioIPModel.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<BioIPModel> UpdateObj(BioIPModel model)
        {
            var obj = await context.BioIPModel.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj!.Location = model.Location;
            obj!.IP_Address = model.IP_Address;
            obj!.Port = model.Port;
            obj!.Device_Info = model.Device_Info;
            obj!.Machine = model.Machine;
            obj!.Machine_Reg = model.Machine_Reg;
            obj!.Is_AM = model.Is_AM;
            obj!.Is_PM = model.Is_PM;
            obj!.Status = model.Status;
            obj!.Res_Status = model.Res_Status;
            obj!.AreaId = model.AreaId;

            await context.SaveChangesAsync();
            var returnobj = await context.BioIPModel.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        #endregion BIO IP

        //====================================================================================================================================================================

        #region EXTRACT LOGS

        public async Task CreateExtractLog(ExtractLogsModel model)
        {
            context.ExtractLogsModel.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<ExtractLogsModel> DeleteExtractLog(int id)
        {
            var obj = await context.ExtractLogsModel.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.ExtractLogsModel.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<ExtractLogsModel> UpdateExtractLog(ExtractLogsModel model)
        {
            var obj = await context.ExtractLogsModel.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.EmployeeUserId = model.EmployeeUserId;
            obj.Action = model.Action;
            obj.Type = model.Type;
            obj.Description = model.Description;
            obj.Is_Start = model.Is_Start;
            obj.Date_Start = model.Date_Start;
            obj.Date_Stop = model.Date_Stop;
            obj.Date_Create = model.Date_Create;
            obj.Status = model.Status;
            obj.Date_Extract = model.Date_Extract;
            obj.Is_Active = model.Is_Active;
            obj.BioId = model.BioId;

            await context.SaveChangesAsync();
            var returnobj = await context.ExtractLogsModel.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<List<ExtractLogsModel>> GetAllExtractLog() => await context.ExtractLogsModel.OrderByDescending(e => e.Date_Create).ToListAsync();

        public async Task<ExtractLogsModel> GetSingleExtractLog(int id)
        {
            var obj = await context.ExtractLogsModel.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<ExtractLogsModel> GetExtractingCheckingModel()
        {
            var datetoday = DateTime.Now;

            var obj = await context.ExtractLogsModel.FirstOrDefaultAsync(e => e.Is_Start == true && e.Date_Create.Date == datetoday.Date && e.Status.Equals("Checking"));
            if (obj is null) return null!;

            return obj;
        }

        public async Task<int> GetExistExtract(string status)
        {
            var datetoday = DateTime.Now;
            var obj = await context.ExtractLogsModel.Where(e => e.Is_Start == true && e.Date_Create.Date == datetoday.Date && e.Status.Equals(status)).CountAsync();
            return obj;
        }
        public async Task<int> CleanExtractLog()
        {
            try
            {
                var threeMonthsAgo = DateTime.Now.AddMonths(-3);

                // Retrieve logs older than three months
                var oldLogs = await context.ExtractLogsModel
                                            .Where(log => log.Date_Create < threeMonthsAgo)
                                            .ToListAsync();

                if (oldLogs.Count == 0)
                {
                    return 1;
                }

                foreach (var item in oldLogs)
                {
                    ExtractLogsModelArchive archive = new()
                    {
                        Id = 0,
                        EmployeeUserId = item.EmployeeUserId,
                        Action = item.Action,
                        Type = item.Type,
                        Description = item.Description,
                        Is_Start = item.Is_Start,
                        Date_Start = item.Date_Start,
                        Date_Stop = item.Date_Stop,
                        Date_Create = item.Date_Create,
                        Status = item.Status,
                        Date_Extract = item.Date_Extract,
                        Is_Active = item.Is_Active,
                        BioId = item.BioId,
                    };

                    // Insert old logs into ExtractLogsModelArchive
                    context.ExtractLogsModelArchive.Add(archive);

                    // remove old logs from ExtractLogsModel
                    context.ExtractLogsModel.Remove(item);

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

        #endregion EXTRACT LOGS
    }
}