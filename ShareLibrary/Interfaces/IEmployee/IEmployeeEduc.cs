using ShareLibrary.Models.EmployeeM.EducationM;

namespace ShareLibrary.Interfaces.IEmployee
{
    public interface IEmployeeEduc
    {
        Task CreatePrimary(Emp_PrimaryT model);
        Task<Emp_PrimaryT> DeletePrimary(int id);
        Task<List<Emp_PrimaryT>> GetPrimaryByEmp(string verid);


        Task CreateSecondary(Emp_SecondaryT model);
        Task<Emp_SecondaryT> DeleteSecondary(int id);
        Task<List<Emp_SecondaryT>> GetSecondaryByEmp(string verid);

        Task CreateSenior(Emp_SeniorHST model);
        Task<Emp_SeniorHST> DeleteSenior(int id);
        Task<List<Emp_SeniorHST>> GetSeniorByEmp(string verid);

        Task CreateCollege(Emp_CollegeT model);
        Task<Emp_CollegeT> DeleteCollege(int id);
        Task<List<Emp_CollegeT>> GetCollegeByEmp(string verid);

        Task CreateMasteral(Emp_MasteralT model);
        Task<Emp_MasteralT> DeleteMasteral(int id);
        Task<List<Emp_MasteralT>> GetMasteralByEmp(string verid);

        Task CreateDoctorate(Emp_DoctorateT model);
        Task<Emp_DoctorateT> DeleteDoctorate(int id);
        Task<List<Emp_DoctorateT>> GetDoctorateByEmp(string verid);

        Task CreateUndergraduate(Emp_UndergraduateT model);
        Task<Emp_UndergraduateT> DeleteUndergraduate(int id);
        Task<List<Emp_UndergraduateT>> GetUndergraduateByEmp(string verid);

        Task CreateOtherEduc(Emp_OtherEducT model);
        Task<Emp_OtherEducT> DeleteOtherEduc(int id);
        Task<List<Emp_OtherEducT>> GetOtherEducByEmp(string verid);


        Task CreateTraining(Emp_TrainingT model);
        Task<Emp_TrainingT> DeleteTraining(int id);
        Task<List<Emp_TrainingT>> GetTrainingByEmp(string verid);


        Task CreateProfBg(Emp_ProfBackgroundT model);
        Task<Emp_ProfBackgroundT> DeleteProfBg(int id);
        Task<List<Emp_ProfBackgroundT>> GetProfBgByEmp(string verid);


        Task CreateLicense(Emp_LicenseT model);
        Task<Emp_LicenseT> DeleteLicense(int id);
        Task<List<Emp_LicenseT>> GetLicenseByEmp(string verid);
    }
}
