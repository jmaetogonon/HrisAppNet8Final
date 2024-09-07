using ShareLibrary.Interfaces.IAssetMonitoring;
using ShareLibrary.Models.AssetMonitoringM.License;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.AssetMonitoringS
{
    public class LicenseAssetService(HttpClient http) : ILicenseAsset
    {
        private readonly HttpClient http = http;


        #region ACCESS

        public async Task CreateObj(AssetLicenseT model)
        {
            await http.PostAsJsonAsync("api/LicenseAsset/Create-Obj", model);
        }

        public async Task<AssetLicenseT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/LicenseAsset/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetLicenseT>();
            return response!;
        }

        public async Task<List<AssetLicenseT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/LicenseAsset/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetLicenseT>>();
            return response!;
        }

        public async Task<List<AssetLicenseT>> GetAssetsByEmployee(int empid)
        {
            var obj = await http.GetAsync($"api/LicenseAsset/GetAssetsByEmployee?empid={empid}");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetLicenseT>>();
            return response!;
        }


        public async Task<AssetLicenseT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/LicenseAsset/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetLicenseT>();
            return response!;
        }

        public async Task<int> GetLastCode(int cat, int subcat)
        {
            var obj = await http.GetAsync($"api/LicenseAsset/GetLastCode?cat={cat}&subcat={subcat}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<AssetLicenseT> UpdateObj(AssetLicenseT model)
        {
            var obj = await http.PutAsJsonAsync($"api/LicenseAsset/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<AssetLicenseT>();
            return response!;
        }

        #endregion ACCESS

        #region IMAGE

        public async Task<int> IsFileNameExist(string jmcode, string fileName)
        {
            var obj = await http.GetAsync($"api/LicenseAsset/IsFileNameExist?jmcode={jmcode}&fileName={fileName}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<AssLicenseImageT> GetImageProfileModel(string jmcode)
        {
            var obj = await http.GetAsync($"api/LicenseAsset/GetImageProfileModel?jmcode={jmcode}");
            var response = await obj.Content.ReadFromJsonAsync<AssLicenseImageT>();
            return response!;
        }

        public async Task<List<AssLicenseImageT>> GetImagesModelByAsset(string jmcode)
        {
            var obj = await http.GetAsync($"api/LicenseAsset/GetImagesModelByAsset?jmcode={jmcode}");
            var response = await obj.Content.ReadFromJsonAsync<List<AssLicenseImageT>>();
            return response!;
        }

        public async Task<byte[]> GetImageByte(string jmcode)
        {
            var obj = await http.GetAsync($"api/LicenseAsset/GetImageByte?jmcode={jmcode}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        public async Task<byte[]> GetImageProfileByte(string jmcode)
        {
            var obj = await http.GetAsync($"api/LicenseAsset/GetImageProfileByte?jmcode={jmcode}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        public async Task<byte[]> GetImageByteByFilename(string jmcode, string filename)
        {
            var obj = await http.GetAsync($"api/LicenseAsset/GetImageByteByFilename?jmcode={jmcode}&filename={filename}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        public async Task<string> CreateAssetImage(AssLicenseImageT model)
        {
            var obj = await http.PostAsJsonAsync("api/LicenseAsset/CreateAssetImage", model);
            var response = await obj.Content.ReadFromJsonAsync<string>();
            return response!;
        }

        public async Task<AssLicenseImageT> UpdateAssetImage(AssLicenseImageT model)
        {
            var obj = await http.PutAsJsonAsync($"api/LicenseAsset/UpdateAssetImage", model);
            var response = await obj.Content.ReadFromJsonAsync<AssLicenseImageT>();
            return response!;
        }

        public async Task<AssLicenseImageT> DeleteAssetImage(int id)
        {
            var obj = await http.DeleteAsync($"api/LicenseAsset/DeleteAssetImage?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssLicenseImageT>();
            return response!;
        }

        #endregion IMAGE

        #region REMARKS

        public async Task CreateRemark(AssetLicenseRemarksT model)
        {
            await http.PostAsJsonAsync("api/LicenseAsset/Create-Remark", model);
        }

        public async Task<AssetLicenseRemarksT> DeleteRemark(int id)
        {
            var obj = await http.DeleteAsync($"api/LicenseAsset/Delete-Remark?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetLicenseRemarksT>();
            return response!;
        }

        public async Task<List<AssetLicenseRemarksT>> GetAllRemark(string poscode)
        {
            var obj = await http.GetAsync($"api/LicenseAsset/All-Remark?poscode={poscode}");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetLicenseRemarksT>>();
            return response!;
        }

        public async Task<int> GetExistRemark(string vercode)
        {
            var obj = await http.GetAsync($"api/LicenseAsset/Exist-Remark?vercode={vercode}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<AssetLicenseRemarksT> UpdateRemark(AssetLicenseRemarksT model)
        {
            var obj = await http.PutAsJsonAsync($"api/LicenseAsset/Update-Remark", model);
            var response = await obj.Content.ReadFromJsonAsync<AssetLicenseRemarksT>();
            return response!;
        }

        #endregion REMARKS

        #region HISTORY

        public async Task CreateHistory(AssetLicenseHistoryT model)
        {
            await http.PostAsJsonAsync("api/LicenseAsset/Create-History", model);
        }

        public async Task<AssetLicenseHistoryT> DeleteHistory(int id)
        {
            var obj = await http.DeleteAsync($"api/LicenseAsset/Delete-History?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetLicenseHistoryT>();
            return response!;
        }

        public async Task<List<AssetLicenseHistoryT>> GetAllHistory()
        {
            var obj = await http.GetAsync("api/LicenseAsset/All-History");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetLicenseHistoryT>>();
            return response!;
        }

        public async Task<List<AssetLicenseHistoryT>> GetHistoryById(int id)
        {
            var obj = await http.GetAsync($"api/LicenseAsset/GetHistoryById?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetLicenseHistoryT>>();
            return response!;
        }

        public async Task<AssetLicenseHistoryT> GetHistoryByMAINandACCId(int mainid, int accid)
        {
            var obj = await http.GetAsync($"api/LicenseAsset/GetHistoryByMAINandACCId?mainid={mainid}&accid={accid}");
            var response = await obj.Content.ReadFromJsonAsync<AssetLicenseHistoryT>();
            return response!;
        }

        public async Task<AssetLicenseHistoryT> GetSingleHistory(int id)
        {
            var obj = await http.GetAsync($"api/LicenseAsset/Single-History?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetLicenseHistoryT>();
            return response!;
        }

        public async Task<AssetLicenseHistoryT> UpdateHistory(AssetLicenseHistoryT model)
        {
            var obj = await http.PutAsJsonAsync($"api/LicenseAsset/Update-History", model);
            var response = await obj.Content.ReadFromJsonAsync<AssetLicenseHistoryT>();
            return response!;
        }

        public async Task<AssetLicenseHistoryT> UpdateHistoryDateUnassigned(AssetLicenseHistoryT model)
        {
            var obj = await http.PutAsJsonAsync($"api/LicenseAsset/UpdateHistoryDateUnassigned", model);
            var response = await obj.Content.ReadFromJsonAsync<AssetLicenseHistoryT>();
            return response!;
        }

        #endregion HISTORY

    }
}
