using ShareLibrary.Interfaces.IApplicantM;
using ShareLibrary.Models.ApplicantM.AppFamily;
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

        //====================================================================================================================================================================

        #region DOCUMENT

        public async Task<string> CreateAppDocument(App_DocumentT model)
        {
            var obj = await http.PostAsJsonAsync("api/Applicant/CreateAppDocument", model);
            var response = await obj.Content.ReadFromJsonAsync<string>();
            return response!;
        }

        public async Task<List<App_DocumentT>> GetAllDocuments(string verifyid)
        {
            var obj = await http.GetAsync($"api/Applicant/GetAllDocuments?verifyid={verifyid}");
            var response = await obj.Content.ReadFromJsonAsync<List<App_DocumentT>>();
            return response!;
        }

        public async Task<byte[]> GetDocumentByte(string verCode, string filename)
        {
            var obj = await http.GetAsync($"api/Applicant/GetDocumentByte?verCode={verCode}&filename={filename}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        public async Task<int> IsDocuFileNameExist(string verCode, string fileName)
        {
            var obj = await http.GetAsync($"api/Applicant/IsDocuFileNameExist?verCode={verCode}&fileName={fileName}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        #endregion DOCUMENT

        //====================================================================================================================================================================

        #region SIBLING

        public async Task CreateSibling(App_SiblingT model)
        {
            await http.PostAsJsonAsync("api/Applicant/CreateSibling", model);
        }

        public async Task<App_SiblingT> DeleteSibling(int id)
        {
            var obj = await http.DeleteAsync($"api/Applicant/DeleteSibling?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<App_SiblingT>();
            return response!;
        }

        public async Task<List<App_SiblingT>> GetSiblingByApp(string verid)
        {
            var obj = await http.GetAsync($"api/Applicant/GetSiblingByApp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<App_SiblingT>>();
            return response!;
        }

        #endregion SIBLING

        //====================================================================================================================================================================

        #region CHILDREN

        public async Task CreateChildren(App_ChildrenT model)
        {
            await http.PostAsJsonAsync("api/Applicant/CreateChildren", model);
        }

        public async Task<App_ChildrenT> DeleteChildren(int id)
        {
            var obj = await http.DeleteAsync($"api/Applicant/DeleteChildren?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<App_ChildrenT>();
            return response!;
        }

        public async Task<List<App_ChildrenT>> GetChildrenByApp(string verid)
        {
            var obj = await http.GetAsync($"api/Applicant/GetChildrenByApp?verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<List<App_ChildrenT>>();
            return response!;
        }

        #endregion CHILDREN
    }
}