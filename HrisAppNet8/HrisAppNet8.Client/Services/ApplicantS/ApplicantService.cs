using ShareLibrary.Interfaces.IApplicantM;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.ApplicantS
{
    public class ApplicantService(HttpClient http) : IApplicant
    {
        private readonly HttpClient http = http;

        #region APPLICANT

        public async Task<string> CreateObj(ApplicantT model)
        {
            await http.PostAsJsonAsync("api/Applicant/Create-Obj", model);
            return model.Verify_Id;
        }

        public async Task<ApplicantT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/Applicant/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<ApplicantT>();
            return response!;
        }

        public async Task<List<ApplicantT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/Applicant/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<ApplicantT>>();
            return response!;
        }

        public async Task<ApplicantT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/Applicant/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<ApplicantT>();
            return response!;
        }

        public async Task<ApplicantT> UpdateObj(ApplicantT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Applicant/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<ApplicantT>();
            return response!;
        }

        #endregion APPLICANT

        //====================================================================================================================================================================

        #region ADDRESS

        public async Task CreateAddress(App_AddressT model)
        {
            await http.PostAsJsonAsync("api/Applicant/CreateAddress", model);
        }

        public async Task<App_AddressT> DeleteAddress(int id)
        {
            var obj = await http.DeleteAsync($"api/Applicant/DeleteAddress?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<App_AddressT>();
            return response!;
        }

        public async Task<App_AddressT> GetAllAddressByEmp(string verid)
        {
            var obj = await http.GetAsync($"api/Applicant/GetAllAddressByEmp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<App_AddressT>();
            return response!;
        }

        public async Task<App_AddressT> GetSingleAddress(int id)
        {
            var obj = await http.GetAsync($"api/Applicant/GetSingleAddress?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<App_AddressT>();
            return response!;
        }

        public async Task<App_AddressT> UpdateAddress(App_AddressT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Applicant/UpdateAddress", model);
            var response = await obj.Content.ReadFromJsonAsync<App_AddressT>();
            return response!;
        }

        #endregion ADDRESS

        //====================================================================================================================================================================

        #region IMAGE

        public async Task<App_PictureT> GetImageProfileModel(string verCode)
        {
            var obj = await http.GetAsync($"api/Applicant/GetImageProfileModel?verCode={verCode}");
            var response = await obj.Content.ReadFromJsonAsync<App_PictureT>();
            return response!;
        }

        public async Task<byte[]> GetImageByte(string verCode, int gender)
        {
            var obj = await http.GetAsync($"api/Applicant/GetImageByte?verCode={verCode}&gender={gender}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        public async Task<string> CreateAppImage(App_PictureT model)
        {
            var obj = await http.PostAsJsonAsync("api/Applicant/CreateAppImage", model);
            var response = await obj.Content.ReadFromJsonAsync<string>();
            return response!;
        }

        public async Task<App_PictureT> UpdateAppImage(App_PictureT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Applicant/UpdateAppImage", model);
            var response = await obj.Content.ReadFromJsonAsync<App_PictureT>();
            return response!;
        }

        #endregion IMAGE
    }
}