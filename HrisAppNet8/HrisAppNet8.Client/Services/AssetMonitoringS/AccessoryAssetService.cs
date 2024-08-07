using ShareLibrary.Interfaces.IAssetMonitoring;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.AssetMonitoringS
{
    public class AccessoryAssetService(HttpClient http) : IAccessoryAsset
    {
        private readonly HttpClient http = http;

        #region ACCESS

        public async Task CreateObj(AssetAccessoryT model)
        {
            await http.PostAsJsonAsync("api/AccessoryAsset/Create-Obj", model);
        }

        public async Task<AssetAccessoryT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/AccessoryAsset/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetAccessoryT>();
            return response!;
        }

        public async Task<List<AssetAccessoryT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/AccessoryAsset/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetAccessoryT>>();
            return response!;
        }

        public async Task<AssetAccessoryT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetAccessoryT>();
            return response!;
        }

        public async Task<int> GetLastCode(int cat, int subcat)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/GetLastCode?cat={cat}&subcat={subcat}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<AssetAccessoryT> UpdateObj(AssetAccessoryT model)
        {
            var obj = await http.PutAsJsonAsync($"api/AccessoryAsset/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<AssetAccessoryT>();
            return response!;
        }

        #endregion ACCESS

        #region IMAGE

        public async Task<int> IsFileNameExist(string jmcode, string fileName)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/IsFileNameExist?jmcode={jmcode}&fileName={fileName}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<AssetAccessImageT> GetImageProfileModel(string jmcode)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/GetImageProfileModel?jmcode={jmcode}");
            var response = await obj.Content.ReadFromJsonAsync<AssetAccessImageT>();
            return response!;
        }

        public async Task<List<AssetAccessImageT>> GetImagesModelByAsset(string jmcode)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/GetImagesModelByAsset?jmcode={jmcode}");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetAccessImageT>>();
            return response!;
        }

        public async Task<byte[]> GetImageByte(string jmcode)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/GetImageByte?jmcode={jmcode}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        public async Task<byte[]> GetImageProfileByte(string jmcode)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/GetImageProfileByte?jmcode={jmcode}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        public async Task<byte[]> GetImageByteByFilename(string jmcode, string filename)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/GetImageByteByFilename?jmcode={jmcode}&filename={filename}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        public async Task<string> CreateAssetImage(AssetAccessImageT model)
        {
            var obj = await http.PostAsJsonAsync("api/AccessoryAsset/CreateAssetImage", model);
            var response = await obj.Content.ReadFromJsonAsync<string>();
            return response!;
        }

        public async Task<AssetAccessImageT> UpdateAssetImage(AssetAccessImageT model)
        {
            var obj = await http.PutAsJsonAsync($"api/AccessoryAsset/UpdateAssetImage", model);
            var response = await obj.Content.ReadFromJsonAsync<AssetAccessImageT>();
            return response!;
        }

        public async Task<AssetAccessImageT> DeleteAssetImage(int id)
        {
            var obj = await http.DeleteAsync($"api/AccessoryAsset/DeleteAssetImage?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetAccessImageT>();
            return response!;
        }

        #endregion IMAGE

        #region REMARKS

        public async Task CreateRemark(AccessoryRemarksT model)
        {
            await http.PostAsJsonAsync("api/AccessoryAsset/Create-Remark", model);
        }

        public async Task<AccessoryRemarksT> DeleteRemark(int id)
        {
            var obj = await http.DeleteAsync($"api/AccessoryAsset/Delete-Remark?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AccessoryRemarksT>();
            return response!;
        }

        public async Task<List<AccessoryRemarksT>> GetAllRemark(string poscode)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/All-Remark?poscode={poscode}");
            var response = await obj.Content.ReadFromJsonAsync<List<AccessoryRemarksT>>();
            return response!;
        }

        public async Task<int> GetExistRemark(string vercode)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/Exist-Remark?vercode={vercode}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<AccessoryRemarksT> UpdateRemark(AccessoryRemarksT model)
        {
            var obj = await http.PutAsJsonAsync($"api/AccessoryAsset/Update-Remark", model);
            var response = await obj.Content.ReadFromJsonAsync<AccessoryRemarksT>();
            return response!;
        }

        #endregion REMARKS

        #region HISTORY

        public async Task CreateHistory(AssetAccessHistoryT model)
        {
            await http.PostAsJsonAsync("api/AccessoryAsset/Create-History", model);
        }

        public async Task<AssetAccessHistoryT> DeleteHistory(int id)
        {
            var obj = await http.DeleteAsync($"api/AccessoryAsset/Delete-History?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetAccessHistoryT>();
            return response!;
        }

        public async Task<List<AssetAccessHistoryT>> GetAllHistory()
        {
            var obj = await http.GetAsync("api/AccessoryAsset/All-History");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetAccessHistoryT>>();
            return response!;
        }

        public async Task<List<AssetAccessHistoryT>> GetHistoryById(int id)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/GetHistoryById?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetAccessHistoryT>>();
            return response!;
        }

        public async Task<AssetAccessHistoryT> GetHistoryByMAINandACCId(int mainid, int accid)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/GetHistoryByMAINandACCId?mainid={mainid}&accid={accid}");
            var response = await obj.Content.ReadFromJsonAsync<AssetAccessHistoryT>();
            return response!;
        }

        public async Task<AssetAccessHistoryT> GetSingleHistory(int id)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/Single-History?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetAccessHistoryT>();
            return response!;
        }

        public async Task<AssetAccessHistoryT> UpdateHistory(AssetAccessHistoryT model)
        {
            var obj = await http.PutAsJsonAsync($"api/AccessoryAsset/Update-History", model);
            var response = await obj.Content.ReadFromJsonAsync<AssetAccessHistoryT>();
            return response!;
        }

        public async Task<AssetAccessHistoryT> UpdateHistoryDateUnassigned(AssetAccessHistoryT model)
        {
            var obj = await http.PutAsJsonAsync($"api/AccessoryAsset/UpdateHistoryDateUnassigned", model);
            var response = await obj.Content.ReadFromJsonAsync<AssetAccessHistoryT>();
            return response!;
        }

        #endregion HISTORY

        #region IMAGE / LOGS

        public async Task<int> IsLogFileNameExist(string jmcode, string fileName, string remark)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/IsLogFileNameExist?jmcode={jmcode}&fileName={fileName}&remark={remark}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<List<AccessImgLogT>> GetLogImagesModelByAsset(string jmcode)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/GetLogImagesModelByAsset?jmcode={jmcode}");
            var response = await obj.Content.ReadFromJsonAsync<List<AccessImgLogT>>();
            return response!;
        }

        public async Task<byte[]> GetLogImageByteByVerId(string jmcode, string verid)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/GetLogImageByteByVerId?jmcode={jmcode}&verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        public async Task<string> CreateAssetLogImage(AccessImgLogT model)
        {
            var obj = await http.PostAsJsonAsync("api/AccessoryAsset/CreateAssetLogImage", model);
            var response = await obj.Content.ReadFromJsonAsync<string>();
            return response!;
        }

        #endregion IMAGE / LOGS
    }
}