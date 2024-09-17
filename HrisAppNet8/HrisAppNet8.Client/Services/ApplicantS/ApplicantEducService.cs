using ShareLibrary.Interfaces.IApplicantM;
using ShareLibrary.Models.ApplicantM.AppEduc;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.ApplicantS
{
    public class ApplicantEducService(HttpClient http) : IApplicantEduc
    {
        private readonly HttpClient http = http;

        public async Task CreatePrimary(App_PrimaryT model)
        {
            await http.PostAsJsonAsync("api/ApplicantEduc/CreatePrimary", model);
        }

        public async Task<App_PrimaryT> DeletePrimary(int id)
        {
            var obj = await http.DeleteAsync($"api/ApplicantEduc/DeletePrimary?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<App_PrimaryT>();
            return response!;
        }

        public async Task<List<App_PrimaryT>> GetPrimaryByApp(string verid)
        {
            var obj = await http.GetAsync($"api/ApplicantEduc/GetPrimaryByApp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<App_PrimaryT>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateSecondary(App_SecondaryT model)
        {
            await http.PostAsJsonAsync("api/ApplicantEduc/CreateSecondary", model);
        }

        public async Task<App_SecondaryT> DeleteSecondary(int id)
        {
            var obj = await http.DeleteAsync($"api/ApplicantEduc/DeleteSecondary?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<App_SecondaryT>();
            return response!;
        }

        public async Task<List<App_SecondaryT>> GetSecondaryByApp(string verid)
        {
            var obj = await http.GetAsync($"api/ApplicantEduc/GetSecondaryByApp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<App_SecondaryT>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateSenior(App_SeniorHST model)
        {
            await http.PostAsJsonAsync("api/ApplicantEduc/CreateSenior", model);
        }

        public async Task<App_SeniorHST> DeleteSenior(int id)
        {
            var obj = await http.DeleteAsync($"api/ApplicantEduc/DeleteSenior?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<App_SeniorHST>();
            return response!;
        }

        public async Task<List<App_SeniorHST>> GetSeniorByApp(string verid)
        {
            var obj = await http.GetAsync($"api/ApplicantEduc/GetSeniorByApp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<App_SeniorHST>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateCollege(App_CollegeT model)
        {
            await http.PostAsJsonAsync("api/ApplicantEduc/CreateCollege", model);
        }

        public async Task<App_CollegeT> DeleteCollege(int id)
        {
            var obj = await http.DeleteAsync($"api/ApplicantEduc/DeleteCollege?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<App_CollegeT>();
            return response!;
        }

        public async Task<List<App_CollegeT>> GetCollegeByApp(string verid)
        {
            var obj = await http.GetAsync($"api/ApplicantEduc/GetCollegeByApp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<App_CollegeT>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateMasteral(App_MasteralT model)
        {
            await http.PostAsJsonAsync("api/ApplicantEduc/CreateMasteral", model);
        }

        public async Task<App_MasteralT> DeleteMasteral(int id)
        {
            var obj = await http.DeleteAsync($"api/ApplicantEduc/DeleteMasteral?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<App_MasteralT>();
            return response!;
        }

        public async Task<List<App_MasteralT>> GetMasteralByApp(string verid)
        {
            var obj = await http.GetAsync($"api/ApplicantEduc/GetMasteralByApp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<App_MasteralT>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateDoctorate(App_DoctorateT model)
        {
            await http.PostAsJsonAsync("api/ApplicantEduc/CreateDoctorate", model);
        }

        public async Task<App_DoctorateT> DeleteDoctorate(int id)
        {
            var obj = await http.DeleteAsync($"api/ApplicantEduc/DeleteDoctorate?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<App_DoctorateT>();
            return response!;
        }

        public async Task<List<App_DoctorateT>> GetDoctorateByApp(string verid)
        {
            var obj = await http.GetAsync($"api/ApplicantEduc/GetDoctorateByApp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<App_DoctorateT>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateUndergraduate(App_UndergraduateT model)
        {
            await http.PostAsJsonAsync("api/ApplicantEduc/CreateUndergraduate", model);
        }

        public async Task<App_UndergraduateT> DeleteUndergraduate(int id)
        {
            var obj = await http.DeleteAsync($"api/ApplicantEduc/DeleteUndergraduate?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<App_UndergraduateT>();
            return response!;
        }

        public async Task<List<App_UndergraduateT>> GetUndergraduateByApp(string verid)
        {
            var obj = await http.GetAsync($"api/ApplicantEduc/GetUndergraduateByApp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<App_UndergraduateT>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateOtherEduc(App_OtherEducT model)
        {
            await http.PostAsJsonAsync("api/ApplicantEduc/CreateOtherEduc", model);
        }

        public async Task<App_OtherEducT> DeleteOtherEduc(int id)
        {
            var obj = await http.DeleteAsync($"api/ApplicantEduc/DeleteOtherEduc?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<App_OtherEducT>();
            return response!;
        }

        public async Task<List<App_OtherEducT>> GetOtherEducByApp(string verid)
        {
            var obj = await http.GetAsync($"api/ApplicantEduc/GetOtherEducByApp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<App_OtherEducT>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateTraining(App_TrainingT model)
        {
            await http.PostAsJsonAsync("api/ApplicantEduc/CreateTraining", model);
        }

        public async Task<App_TrainingT> DeleteTraining(int id)
        {
            var obj = await http.DeleteAsync($"api/ApplicantEduc/DeleteTraining?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<App_TrainingT>();
            return response!;
        }

        public async Task<List<App_TrainingT>> GetTrainingByApp(string verid)
        {
            var obj = await http.GetAsync($"api/ApplicantEduc/GetTrainingByApp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<App_TrainingT>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateProfBg(App_ProfBackgroundT model)
        {
            await http.PostAsJsonAsync("api/ApplicantEduc/CreateProfBg", model);
        }

        public async Task<App_ProfBackgroundT> DeleteProfBg(int id)
        {
            var obj = await http.DeleteAsync($"api/ApplicantEduc/DeleteProfBg?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<App_ProfBackgroundT>();
            return response!;
        }

        public async Task<List<App_ProfBackgroundT>> GetProfBgByApp(string verid)
        {
            var obj = await http.GetAsync($"api/ApplicantEduc/GetProfBgByApp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<App_ProfBackgroundT>>();
            return response!;
        }

        //===========================================================================================================================================================================

        public async Task CreateLicense(App_LicenseT model)
        {
            await http.PostAsJsonAsync("api/ApplicantEduc/CreateLicense", model);
        }

        public async Task<App_LicenseT> DeleteLicense(int id)
        {
            var obj = await http.DeleteAsync($"api/ApplicantEduc/DeleteLicense?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<App_LicenseT>();
            return response!;
        }

        public async Task<List<App_LicenseT>> GetLicenseByApp(string verid)
        {
            var obj = await http.GetAsync($"api/ApplicantEduc/GetLicenseByApp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<App_LicenseT>>();
            return response!;
        }
    }
}
