using ShareLibrary.Models.ApplicantM.AppEduc;

namespace ShareLibrary.Interfaces.IApplicantM
{
    public interface IApplicantEduc
    {
        Task CreatePrimary(App_PrimaryT model);
        Task<App_PrimaryT> DeletePrimary(int id);
        Task<List<App_PrimaryT>> GetPrimaryByApp(string verid);


        Task CreateSecondary(App_SecondaryT model);
        Task<App_SecondaryT> DeleteSecondary(int id);
        Task<List<App_SecondaryT>> GetSecondaryByApp(string verid);

        Task CreateSenior(App_SeniorHST model);
        Task<App_SeniorHST> DeleteSenior(int id);
        Task<List<App_SeniorHST>> GetSeniorByApp(string verid);

        Task CreateCollege(App_CollegeT model);
        Task<App_CollegeT> DeleteCollege(int id);
        Task<List<App_CollegeT>> GetCollegeByApp(string verid);

        Task CreateMasteral(App_MasteralT model);
        Task<App_MasteralT> DeleteMasteral(int id);
        Task<List<App_MasteralT>> GetMasteralByApp(string verid);

        Task CreateDoctorate(App_DoctorateT model);
        Task<App_DoctorateT> DeleteDoctorate(int id);
        Task<List<App_DoctorateT>> GetDoctorateByApp(string verid);

        Task CreateUndergraduate(App_UndergraduateT model);
        Task<App_UndergraduateT> DeleteUndergraduate(int id);
        Task<List<App_UndergraduateT>> GetUndergraduateByApp(string verid);

        Task CreateOtherEduc(App_OtherEducT model);
        Task<App_OtherEducT> DeleteOtherEduc(int id);
        Task<List<App_OtherEducT>> GetOtherEducByApp(string verid);


        Task CreateTraining(App_TrainingT model);
        Task<App_TrainingT> DeleteTraining(int id);
        Task<List<App_TrainingT>> GetTrainingByApp(string verid);


        Task CreateProfBg(App_ProfBackgroundT model);
        Task<App_ProfBackgroundT> DeleteProfBg(int id);
        Task<List<App_ProfBackgroundT>> GetProfBgByApp(string verid);


        Task CreateLicense(App_LicenseT model);
        Task<App_LicenseT> DeleteLicense(int id);
        Task<List<App_LicenseT>> GetLicenseByApp(string verid);
    }
}
