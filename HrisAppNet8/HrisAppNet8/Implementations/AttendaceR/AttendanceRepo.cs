namespace HrisAppNet8.Implementations.AttendaceR
{
    public class AttendanceRepo(DataContext context) : IAttendanceM
    {
        private readonly DataContext context = context;

        #region ATTENDANCE

        public async Task CreateObj(BioModelT model)
        {
            var _getexistdata = await context.BioModelT.Where(a => a.DateOnlyRecord.Date == model.DateOnlyRecord.Date).ToListAsync();
            var _getcountexist = _getexistdata.Where(b => b.IndRegID == model.IndRegID && b.TimeOnlyRecord.ToString("hh:mm tt") == model.TimeOnlyRecord.ToString("hh:mm tt")).Count();
            if (_getcountexist == 0)
            {
                context.BioModelT.Add(model);
                await context.SaveChangesAsync();
            }
            else
            {
                return;
            }
        }

        public async Task<BioModelT> DeleteObj(int id)
        {
            var obj = await context.BioModelT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.BioModelT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<BioModelT>> GetAllObj() => await context.BioModelT.OrderByDescending(x => x.DateOnlyRecord).ThenByDescending(x => x.TimeOnlyRecord).ToListAsync();

        public async Task<BioModelT> GetSingleObj(int id)
        {
            var obj = await context.BioModelT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<BioModelT> UpdateObj(BioModelT model)
        {
            var obj = await context.BioModelT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            //obj.Name = model.Name;

            await context.SaveChangesAsync();
            var returnobj = await context.BioModelT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }
        public async Task<int> CleanAttendance()
        {
            try
            {
                var threeMonthsAgo = DateTime.Now.AddMonths(-3);

                // Retrieve logs older than three months
                var oldLogs = await context.BioModelT
                                            .Where(log => log.DateOnlyRecord < threeMonthsAgo)
                                            .ToListAsync();

                if (oldLogs.Count == 0)
                {
                    return 1;
                }

                foreach (var item in oldLogs)
                {
                    BioModelArchiveT archive = new()
                    {
                        Id = 0,
                        MachineNumber = item.MachineNumber,
                        IndRegID = item.IndRegID,
                        DateTimeRecord = item.DateTimeRecord,
                        DateOnlyRecord = item.DateOnlyRecord,
                        TimeOnlyRecord = item.TimeOnlyRecord,
                        AttendanceType = item.AttendanceType,
                        IPAddress = item.IPAddress,
                        Remarks = item.Remarks,
                    };

                    // Insert old logs into ExtractLogsModelArchive
                    context.BioModelArchiveT.Add(archive);

                    // remove old logs from ExtractLogsModel
                    context.BioModelT.Remove(item);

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

        #endregion ATTENDANCE

        #region LEAVE TYPES

        public async Task<List<LeaveTypesT>> GetAllLeaveTypes() => await context.LeaveTypesT.ToListAsync();

        public async Task<LeaveTypesT> UpdateLeaveTypes(LeaveTypesT model)
        {
            var obj = await context.LeaveTypesT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Name = model.Name;
            obj.Unit = model.Unit;
            obj.Description = model.Description;

            await context.SaveChangesAsync();
            var returnobj = await context.LeaveTypesT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        #endregion LEAVE TYPES

        //====================================================================================================================================================================

        #region TIMETABLE

        public async Task CreateTimeTable(ShiftTimetableT model)
        {
            context.ShiftTimetableT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<ShiftTimetableT> DeleteTimeTable(int id)
        {
            var obj = await context.ShiftTimetableT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.ShiftTimetableT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<ShiftTimetableT>> GetAllTimeTable() => await context.ShiftTimetableT.ToListAsync();

        public async Task<ShiftTimetableT> GetSingleTimeTable(int id)
        {
            var obj = await context.ShiftTimetableT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<ShiftTimetableT> UpdateTimeTable(ShiftTimetableT model)
        {
            var obj = await context.ShiftTimetableT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Timetable_Name = model.Timetable_Name;
            obj.OnDuty_Time = model.OnDuty_Time;
            obj.OffDuty_Time = model.OffDuty_Time;
            obj.Begin_C_In = model.Begin_C_In;
            obj.Ending_C_In = model.Ending_C_In;
            obj.Begin_C_Out = model.Begin_C_Out;
            obj.Ending_C_Out = model.Ending_C_Out;
            obj.Workday_Count = obj.Workday_Count;
            obj.Minute_Count = model.Minute_Count;
            obj.Late_Time = model.Late_Time;
            obj.LeaveEarly_Time = model.LeaveEarly_Time;
            obj.Must_C_In = model.Must_C_In;
            obj.Must_C_Out = model.Must_C_Out;

            await context.SaveChangesAsync();
            var returnobj = await context.ShiftTimetableT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        #endregion TIMETABLE
    }
}