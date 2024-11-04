namespace HrisAppNet8.Implementations.MasterDataR
{
    public class PositionRepo(DataContext context) : IPosition
    {
        private readonly DataContext context = context;

        #region POSITION/JOB INFO

        public async Task CreateObj(PositionT model)
        {
            context.PositionT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<PositionT> DeleteObj(int id)
        {
            var obj = await context.PositionT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.PositionT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<PositionT>> GetAllObj() => await context.PositionT
            .Include(e => e.Division)
            .Include(e => e.Department)
            .Include(e => e.Area)
            //.Include(x=>x.PosMPExternal)
            .ToListAsync();

        public async Task<PositionT> GetSingleObj(int id)
        {
            var obj = await context.PositionT
            .Include(e => e.Division)
            .Include(e => e.Department)
            .Include(e => e.Area)
            //.Include(x => x.PosMPExternal)
            .FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }
        
        public async Task<PositionT> GetSingleObjByEmpId(int id)
        {
            var emp = await context.EmployeeT.FindAsync(id);
            var subpos = await context.SubPositionT.FindAsync(emp!.SubPositionId);
            var obj = await context.PositionT.FirstOrDefaultAsync(e=>e.Id == subpos!.PositionId);

            if (obj is null) return null!;

            return obj;
        }

        public async Task<PositionT> UpdateObj(PositionT model)
        {
            var obj = await context.PositionT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Name = model.Name;
            obj.JobSummary = model.JobSummary;
            obj.OtherCompetencies = model.OtherCompetencies;
            obj.Restrictions = model.Restrictions;
            obj.PositionType = model.PositionType;
            obj.TemporaryDuration = model.TemporaryDuration;
            obj.PosMPExternalId = model.PosMPExternalId;
            obj.Manpower = model.Manpower;
            obj.Supervisory = model.Supervisory;

            await context.SaveChangesAsync();
            var returnobj = await context.PositionT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        #endregion POSITION/JOB INFO

        #region MP EXTERNAL

        public async Task CreateMPExternal(PosMPExternalT model)
        {
            context.PosMPExternalT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<PosMPExternalT> DeleteMPExternal(int id)
        {
            var obj = await context.PosMPExternalT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.PosMPExternalT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<PosMPExternalT>> GetAllMPExternal() => await context.PosMPExternalT.ToListAsync();

        public async Task<PosMPExternalT> GetSingleMPExternal(int id)
        {
            var obj = await context.PosMPExternalT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<PosMPExternalT> UpdateMPExternal(PosMPExternalT model)
        {
            var obj = await context.PosMPExternalT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.External_Name = model.External_Name;

            await context.SaveChangesAsync();
            var returnobj = await context.PosMPExternalT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        #endregion MP EXTERNAL

        #region EDUC

        public async Task CreateEduc(PositionEducT model)
        {
            context.PositionEducT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<PositionEducT> DeleteEduc(int id)
        {
            var obj = await context.PositionEducT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.PositionEducT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<PositionEducT>> GetAllEduc(string poscode) => await context.PositionEducT.Where(x => x.PosCode.Equals(poscode))
            .ToListAsync();

        public async Task<PositionEducT> UpdateEduc(PositionEducT model)
        {
            var obj = await context.PositionEducT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.EducName = model.EducName;

            await context.SaveChangesAsync();
            var returnobj = await context.PositionEducT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<int> GetExistEduc(string vercode)
        {
            var obj = await context.PositionEducT.Where(x => x.VerifyId == vercode).ToListAsync();
            if (obj is null) return 0;
            return obj.Count;
        }

        #endregion EDUC

        #region WORK EXP

        public async Task CreateWorkExp(PositionWorkExpT model)
        {
            context.PositionWorkExpT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<PositionWorkExpT> DeleteWorkExp(int id)
        {
            var obj = await context.PositionWorkExpT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.PositionWorkExpT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<PositionWorkExpT>> GetAllWorkExp(string poscode) => await context.PositionWorkExpT.Where(x => x.PosCode.Equals(poscode))
            .ToListAsync();

        public async Task<PositionWorkExpT> UpdateWorkExp(PositionWorkExpT model)
        {
            var obj = await context.PositionWorkExpT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.ExpName = model.ExpName;

            await context.SaveChangesAsync();
            var returnobj = await context.PositionWorkExpT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<int> GetExistWorkExp(string vercode)
        {
            var obj = await context.PositionWorkExpT.Where(x => x.VerifyId == vercode).ToListAsync();
            if (obj is null) return 0;
            return obj.Count;
        }

        #endregion WORK EXP

        #region TECH

        public async Task CreateTech(PositionTechSkillT model)
        {
            context.PositionTechSkillT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<PositionTechSkillT> DeleteTech(int id)
        {
            var obj = await context.PositionTechSkillT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.PositionTechSkillT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<PositionTechSkillT>> GetAllTech(string poscode) => await context.PositionTechSkillT.Where(x => x.PosCode.Equals(poscode))
            .ToListAsync();

        public async Task<PositionTechSkillT> UpdateTech(PositionTechSkillT model)
        {
            var obj = await context.PositionTechSkillT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.SkillName = model.SkillName;

            await context.SaveChangesAsync();
            var returnobj = await context.PositionTechSkillT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<int> GetExistTech(string vercode)
        {
            var obj = await context.PositionTechSkillT.Where(x => x.VerifyId == vercode).ToListAsync();
            if (obj is null) return 0;
            return obj.Count;
        }

        #endregion TECH

        #region KNOWLEDGE

        public async Task CreateKnow(PositionKnowledgeT model)
        {
            context.PositionKnowledgeT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<PositionKnowledgeT> DeleteKnow(int id)
        {
            var obj = await context.PositionKnowledgeT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.PositionKnowledgeT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<PositionKnowledgeT>> GetAllKnow(string poscode) => await context.PositionKnowledgeT.Where(x => x.PosCode.Equals(poscode))
            .ToListAsync();

        public async Task<PositionKnowledgeT> UpdateKnow(PositionKnowledgeT model)
        {
            var obj = await context.PositionKnowledgeT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.KnowName = model.KnowName;

            await context.SaveChangesAsync();
            var returnobj = await context.PositionKnowledgeT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<int> GetExistKnow(string vercode)
        {
            var obj = await context.PositionKnowledgeT.Where(x => x.VerifyId == vercode).ToListAsync();
            if (obj is null) return 0;
            return obj.Count;
        }

        #endregion KNOWLEDGE

        #region APP

        public async Task CreateApp(PositionComAppT model)
        {
            context.PositionComAppT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<PositionComAppT> DeleteApp(int id)
        {
            var obj = await context.PositionComAppT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.PositionComAppT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<PositionComAppT>> GetAllApp(string poscode) => await context.PositionComAppT.Where(x => x.PosCode.Equals(poscode))
            .ToListAsync();

        public async Task<PositionComAppT> UpdateApp(PositionComAppT model)
        {
            var obj = await context.PositionComAppT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.ComName = model.ComName;

            await context.SaveChangesAsync();
            var returnobj = await context.PositionComAppT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<int> GetExistApp(string vercode)
        {
            var obj = await context.PositionComAppT.Where(x => x.VerifyId == vercode).ToListAsync();
            if (obj is null) return 0;
            return obj.Count;
        }

        #endregion APP

        #region SUB POSITION

        public async Task CreateSubPos(SubPositionT model)
        {
            context.SubPositionT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<SubPositionT> DeleteSubPos(int id)
        {
            var obj = await context.SubPositionT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.SubPositionT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<SubPositionT>> GetAllSubPos() => await context.SubPositionT
            .Include(e=>e.Division)
            .Include(e=>e.Department)
            .Include(e=>e.Area)
            .Include(e=>e.Position)
            .ToListAsync();

        public async Task<List<SubPositionT>> GetAllSubPosByPos(string code) => await context.SubPositionT
            .Include(e => e.Division)
            .Include(e => e.Department)
            .Include(e => e.Area)
            .Include(e => e.Position)
            .Where(x => x.Position!.PosCode == code)
            .ToListAsync();

        public async Task<int> GetExistingSubPosCount(int posid)
        {
            var list = await context.SubPositionT.Where(x => x.PositionId == posid)
            .ToListAsync();

            return list.Count;
        }

        public async Task<SubPositionT> GetSingleSubPos(int id)
        {
            await Task.Delay(0);
            var obj = context.SubPositionT
            .Include(e => e.Division)
            .Include(e => e.Department)
            .Include(e => e.Area)
            .Include(e => e.Position)
            .FirstOrDefault(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<SubPositionT> UpdateSubPos(SubPositionT model)
        {
            var obj = await context.SubPositionT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Emp_VerifyId = model.Emp_VerifyId;
            obj.ReportingToId = model.ReportingToId;
            obj.Status = model.Status;
            obj.ActiveDate = model.ActiveDate;
            obj.VacantDate = model.VacantDate;
            obj.DivisionId = model.DivisionId;
            obj.DepartmentId = model.DepartmentId;
            obj.SectionId = model.SectionId;
            obj.AreaId = model.AreaId;
            obj.DateInactive = model.DateInactive;
            obj.DateCreated = model.DateCreated;

            await context.SaveChangesAsync();
            var returnobj = await context.SubPositionT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        #endregion SUB POSITION
    }
}