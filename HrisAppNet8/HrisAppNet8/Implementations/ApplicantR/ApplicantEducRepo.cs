using ShareLibrary.Models.ApplicantM.AppEduc;

namespace HrisAppNet8.Implementations.ApplicantR
{
    public class ApplicantEducRepo(DataContext context) : IApplicantEduc
    {
        private readonly DataContext context = context;

        public async Task CreatePrimary(App_PrimaryT model)
        {
            context.App_PrimaryT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<App_PrimaryT> DeletePrimary(int id)
        {
            var obj = await context.App_PrimaryT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.App_PrimaryT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<App_PrimaryT>> GetPrimaryByApp(string verid) => await context.App_PrimaryT.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateSecondary(App_SecondaryT model)
        {
            context.App_SecondaryT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<App_SecondaryT> DeleteSecondary(int id)
        {
            var obj = await context.App_SecondaryT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.App_SecondaryT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<App_SecondaryT>> GetSecondaryByApp(string verid) => await context.App_SecondaryT.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateSenior(App_SeniorHST model)
        {
            context.App_SeniorHST.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<App_SeniorHST> DeleteSenior(int id)
        {
            var obj = await context.App_SeniorHST.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.App_SeniorHST.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<App_SeniorHST>> GetSeniorByApp(string verid) => await context.App_SeniorHST.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateCollege(App_CollegeT model)
        {
            context.App_CollegeT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<App_CollegeT> DeleteCollege(int id)
        {
            var obj = await context.App_CollegeT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.App_CollegeT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<App_CollegeT>> GetCollegeByApp(string verid) => await context.App_CollegeT.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateMasteral(App_MasteralT model)
        {
            context.App_MasteralT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<App_MasteralT> DeleteMasteral(int id)
        {
            var obj = await context.App_MasteralT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.App_MasteralT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<App_MasteralT>> GetMasteralByApp(string verid) => await context.App_MasteralT.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateDoctorate(App_DoctorateT model)
        {
            context.App_DoctorateT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<App_DoctorateT> DeleteDoctorate(int id)
        {
            var obj = await context.App_DoctorateT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.App_DoctorateT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<App_DoctorateT>> GetDoctorateByApp(string verid) => await context.App_DoctorateT.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateUndergraduate(App_UndergraduateT model)
        {
            context.App_UndergraduateT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<App_UndergraduateT> DeleteUndergraduate(int id)
        {
            var obj = await context.App_UndergraduateT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.App_UndergraduateT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<App_UndergraduateT>> GetUndergraduateByApp(string verid) => await context.App_UndergraduateT.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateOtherEduc(App_OtherEducT model)
        {
            context.App_OtherEducT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<App_OtherEducT> DeleteOtherEduc(int id)
        {
            var obj = await context.App_OtherEducT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.App_OtherEducT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<App_OtherEducT>> GetOtherEducByApp(string verid) => await context.App_OtherEducT.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateTraining(App_TrainingT model)
        {
            context.App_TrainingT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<App_TrainingT> DeleteTraining(int id)
        {
            var obj = await context.App_TrainingT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.App_TrainingT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<App_TrainingT>> GetTrainingByApp(string verid) => await context.App_TrainingT.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateProfBg(App_ProfBackgroundT model)
        {
            context.App_ProfBackgroundT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<App_ProfBackgroundT> DeleteProfBg(int id)
        {
            var obj = await context.App_ProfBackgroundT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.App_ProfBackgroundT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<App_ProfBackgroundT>> GetProfBgByApp(string verid) => await context.App_ProfBackgroundT.Where(e => e.Verify_Id == verid).ToListAsync();

        //===========================================================================================================================================================================

        public async Task CreateLicense(App_LicenseT model)
        {
            context.App_LicenseT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<App_LicenseT> DeleteLicense(int id)
        {
            var obj = await context.App_LicenseT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.App_LicenseT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<App_LicenseT>> GetLicenseByApp(string verid) => await context.App_LicenseT.Where(e => e.Verify_Id == verid).ToListAsync();
    }
}
