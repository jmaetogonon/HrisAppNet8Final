namespace HrisAppNet8.Implementations.EmployeeR
{
    public class EmployeeEducRepo(DataContext context) : IEmployeeEduc
    {
        private readonly DataContext context = context;

        public async Task CreatePrimary(Emp_PrimaryT model)
        {
            context.Emp_PrimaryT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_PrimaryT> DeletePrimary(int id)
        {
            var obj = await context.Emp_PrimaryT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.Emp_PrimaryT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<Emp_PrimaryT>> GetPrimaryByEmp(string verid) => await context.Emp_PrimaryT.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateSecondary(Emp_SecondaryT model)
        {
            context.Emp_SecondaryT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_SecondaryT> DeleteSecondary(int id)
        {
            var obj = await context.Emp_SecondaryT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.Emp_SecondaryT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<Emp_SecondaryT>> GetSecondaryByEmp(string verid) => await context.Emp_SecondaryT.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateSenior(Emp_SeniorHST model)
        {
            context.Emp_SeniorHST.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_SeniorHST> DeleteSenior(int id)
        {
            var obj = await context.Emp_SeniorHST.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.Emp_SeniorHST.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<Emp_SeniorHST>> GetSeniorByEmp(string verid) => await context.Emp_SeniorHST.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateCollege(Emp_CollegeT model)
        {
            context.Emp_CollegeT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_CollegeT> DeleteCollege(int id)
        {
            var obj = await context.Emp_CollegeT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.Emp_CollegeT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<Emp_CollegeT>> GetCollegeByEmp(string verid) => await context.Emp_CollegeT.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateMasteral(Emp_MasteralT model)
        {
            context.Emp_MasteralT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_MasteralT> DeleteMasteral(int id)
        {
            var obj = await context.Emp_MasteralT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.Emp_MasteralT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<Emp_MasteralT>> GetMasteralByEmp(string verid) => await context.Emp_MasteralT.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateDoctorate(Emp_DoctorateT model)
        {
            context.Emp_DoctorateT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_DoctorateT> DeleteDoctorate(int id)
        {
            var obj = await context.Emp_DoctorateT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.Emp_DoctorateT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<Emp_DoctorateT>> GetDoctorateByEmp(string verid) => await context.Emp_DoctorateT.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateUndergraduate(Emp_UndergraduateT model)
        {
            context.Emp_UndergraduateT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_UndergraduateT> DeleteUndergraduate(int id)
        {
            var obj = await context.Emp_UndergraduateT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.Emp_UndergraduateT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<Emp_UndergraduateT>> GetUndergraduateByEmp(string verid) => await context.Emp_UndergraduateT.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateOtherEduc(Emp_OtherEducT model)
        {
            context.Emp_OtherEducT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_OtherEducT> DeleteOtherEduc(int id)
        {
            var obj = await context.Emp_OtherEducT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.Emp_OtherEducT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<Emp_OtherEducT>> GetOtherEducByEmp(string verid) => await context.Emp_OtherEducT.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateTraining(Emp_TrainingT model)
        {
            context.Emp_TrainingT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_TrainingT> DeleteTraining(int id)
        {
            var obj = await context.Emp_TrainingT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.Emp_TrainingT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<Emp_TrainingT>> GetTrainingByEmp(string verid) => await context.Emp_TrainingT.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateProfBg(Emp_ProfBackgroundT model)
        {
            context.Emp_ProfBackgroundT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_ProfBackgroundT> DeleteProfBg(int id)
        {
            var obj = await context.Emp_ProfBackgroundT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.Emp_ProfBackgroundT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<Emp_ProfBackgroundT>> GetProfBgByEmp(string verid) => await context.Emp_ProfBackgroundT.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateLicense(Emp_LicenseT model)
        {
            context.Emp_LicenseT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_LicenseT> DeleteLicense(int id)
        {
            var obj = await context.Emp_LicenseT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.Emp_LicenseT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<Emp_LicenseT>> GetLicenseByEmp(string verid) => await context.Emp_LicenseT.Where(e => e.Verify_Id == verid).ToListAsync();
    }
}