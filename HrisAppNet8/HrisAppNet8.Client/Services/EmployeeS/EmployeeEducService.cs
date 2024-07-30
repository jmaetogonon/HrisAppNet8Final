using ShareLibrary.Interfaces.IEmployee;
using ShareLibrary.Models.EmployeeM.EducationM;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.EmployeeS
{
    public class EmployeeEducService(HttpClient http) : IEmployeeEduc
    {
        private readonly HttpClient http = http;

        public async Task CreatePrimary(Emp_PrimaryT model)
        {
            await http.PostAsJsonAsync("api/EmployeeEduc/CreatePrimary", model);
        }

        public async Task<Emp_PrimaryT> DeletePrimary(int id)
        {
            var obj = await http.DeleteAsync($"api/EmployeeEduc/DeletePrimary?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_PrimaryT>();
            return response!;
        }

        public async Task<List<Emp_PrimaryT>> GetPrimaryByEmp(string verid)
        {
            var obj = await http.GetAsync($"api/EmployeeEduc/GetPrimaryByEmp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_PrimaryT>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateSecondary(Emp_SecondaryT model)
        {
            await http.PostAsJsonAsync("api/EmployeeEduc/CreateSecondary", model);
        }

        public async Task<Emp_SecondaryT> DeleteSecondary(int id)
        {
            var obj = await http.DeleteAsync($"api/EmployeeEduc/DeleteSecondary?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_SecondaryT>();
            return response!;
        }

        public async Task<List<Emp_SecondaryT>> GetSecondaryByEmp(string verid)
        {
            var obj = await http.GetAsync($"api/EmployeeEduc/GetSecondaryByEmp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_SecondaryT>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateSenior(Emp_SeniorHST model)
        {
            await http.PostAsJsonAsync("api/EmployeeEduc/CreateSenior", model);
        }

        public async Task<Emp_SeniorHST> DeleteSenior(int id)
        {
            var obj = await http.DeleteAsync($"api/EmployeeEduc/DeleteSenior?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_SeniorHST>();
            return response!;
        }

        public async Task<List<Emp_SeniorHST>> GetSeniorByEmp(string verid)
        {
            var obj = await http.GetAsync($"api/EmployeeEduc/GetSeniorByEmp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_SeniorHST>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateCollege(Emp_CollegeT model)
        {
            await http.PostAsJsonAsync("api/EmployeeEduc/CreateCollege", model);
        }

        public async Task<Emp_CollegeT> DeleteCollege(int id)
        {
            var obj = await http.DeleteAsync($"api/EmployeeEduc/DeleteCollege?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_CollegeT>();
            return response!;
        }

        public async Task<List<Emp_CollegeT>> GetCollegeByEmp(string verid)
        {
            var obj = await http.GetAsync($"api/EmployeeEduc/GetCollegeByEmp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_CollegeT>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateMasteral(Emp_MasteralT model)
        {
            await http.PostAsJsonAsync("api/EmployeeEduc/CreateMasteral", model);
        }

        public async Task<Emp_MasteralT> DeleteMasteral(int id)
        {
            var obj = await http.DeleteAsync($"api/EmployeeEduc/DeleteMasteral?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_MasteralT>();
            return response!;
        }

        public async Task<List<Emp_MasteralT>> GetMasteralByEmp(string verid)
        {
            var obj = await http.GetAsync($"api/EmployeeEduc/GetMasteralByEmp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_MasteralT>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateDoctorate(Emp_DoctorateT model)
        {
            await http.PostAsJsonAsync("api/EmployeeEduc/CreateDoctorate", model);
        }

        public async Task<Emp_DoctorateT> DeleteDoctorate(int id)
        {
            var obj = await http.DeleteAsync($"api/EmployeeEduc/DeleteDoctorate?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_DoctorateT>();
            return response!;
        }

        public async Task<List<Emp_DoctorateT>> GetDoctorateByEmp(string verid)
        {
            var obj = await http.GetAsync($"api/EmployeeEduc/GetDoctorateByEmp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_DoctorateT>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateUndergraduate(Emp_UndergraduateT model)
        {
            await http.PostAsJsonAsync("api/EmployeeEduc/CreateUndergraduate", model);
        }

        public async Task<Emp_UndergraduateT> DeleteUndergraduate(int id)
        {
            var obj = await http.DeleteAsync($"api/EmployeeEduc/DeleteUndergraduate?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_UndergraduateT>();
            return response!;
        }

        public async Task<List<Emp_UndergraduateT>> GetUndergraduateByEmp(string verid)
        {
            var obj = await http.GetAsync($"api/EmployeeEduc/GetUndergraduateByEmp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_UndergraduateT>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateOtherEduc(Emp_OtherEducT model)
        {
            await http.PostAsJsonAsync("api/EmployeeEduc/CreateOtherEduc", model);
        }

        public async Task<Emp_OtherEducT> DeleteOtherEduc(int id)
        {
            var obj = await http.DeleteAsync($"api/EmployeeEduc/DeleteOtherEduc?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_OtherEducT>();
            return response!;
        }

        public async Task<List<Emp_OtherEducT>> GetOtherEducByEmp(string verid)
        {
            var obj = await http.GetAsync($"api/EmployeeEduc/GetOtherEducByEmp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_OtherEducT>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateTraining(Emp_TrainingT model)
        {
            await http.PostAsJsonAsync("api/EmployeeEduc/CreateTraining", model);
        }

        public async Task<Emp_TrainingT> DeleteTraining(int id)
        {
            var obj = await http.DeleteAsync($"api/EmployeeEduc/DeleteTraining?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_TrainingT>();
            return response!;
        }

        public async Task<List<Emp_TrainingT>> GetTrainingByEmp(string verid)
        {
            var obj = await http.GetAsync($"api/EmployeeEduc/GetTrainingByEmp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_TrainingT>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateProfBg(Emp_ProfBackgroundT model)
        {
            await http.PostAsJsonAsync("api/EmployeeEduc/CreateProfBg", model);
        }

        public async Task<Emp_ProfBackgroundT> DeleteProfBg(int id)
        {
            var obj = await http.DeleteAsync($"api/EmployeeEduc/DeleteProfBg?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_ProfBackgroundT>();
            return response!;
        }

        public async Task<List<Emp_ProfBackgroundT>> GetProfBgByEmp(string verid)
        {
            var obj = await http.GetAsync($"api/EmployeeEduc/GetProfBgByEmp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_ProfBackgroundT>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateLicense(Emp_LicenseT model)
        {
            await http.PostAsJsonAsync("api/EmployeeEduc/CreateLicense", model);
        }

        public async Task<Emp_LicenseT> DeleteLicense(int id)
        {
            var obj = await http.DeleteAsync($"api/EmployeeEduc/DeleteLicense?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Emp_LicenseT>();
            return response!;
        }

        public async Task<List<Emp_LicenseT>> GetLicenseByEmp(string verid)
        {
            var obj = await http.GetAsync($"api/EmployeeEduc/GetLicenseByEmp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<Emp_LicenseT>>();
            return response!;
        }
    }
}