using ShareLibrary.Interfaces.IAssetMonitoring;
using ShareLibrary.Models.Dummy;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.AssetMonitoringS
{
    public class MainAssetService(HttpClient http) : IMainAsset
    {
        private readonly HttpClient http = http;

        #region ACCESS

        public async Task CreateObj(AssetMasterT model)
        {
            await http.PostAsJsonAsync("api/MainAsset/Create-Obj", model);
        }

        public async Task<AssetMasterT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/MainAsset/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetMasterT>();
            return response!;
        }

        public async Task<List<AssetMasterT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/MainAsset/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetMasterT>>();
            return response!;
        }

        public async Task<List<AssetMasterT>> GetAssetsByEmployee(int empid)
        {
            var obj = await http.GetAsync($"api/MainAsset/GetAssetsByEmployee?empid={empid}");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetMasterT>>();
            return response!;
        }

        public async Task<AssetMasterT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/MainAsset/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetMasterT>();
            return response!;
        }

        public async Task<int> GetLastCode(int type, int cat, int subcat)
        {
            var obj = await http.GetAsync($"api/MainAsset/GetLastCode?type={type}&cat={cat}&subcat={subcat}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<AssetMasterT> UpdateObj(AssetMasterT model)
        {
            var obj = await http.PutAsJsonAsync($"api/MainAsset/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<AssetMasterT>();
            return response!;
        }

        public async Task<int> GetNextNavObjId(int currentId)
        {
            var obj = await http.GetAsync($"api/MainAsset/GetNextNavObjId?currentId={currentId}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<int> GetPreviousNavObjId(int currentId)
        {
            var obj = await http.GetAsync($"api/MainAsset/GetPreviousNavObjId?currentId={currentId}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        #endregion ACCESS

        //===========================================================================================================================================================================

        #region REMARKS

        public async Task CreateRemark(MainRemarksT model)
        {
            await http.PostAsJsonAsync("api/MainAsset/Create-Remark", model);
        }

        public async Task<MainRemarksT> DeleteRemark(int id)
        {
            var obj = await http.DeleteAsync($"api/MainAsset/Delete-Remark?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<MainRemarksT>();
            return response!;
        }

        public async Task<List<MainRemarksT>> GetAllRemark(string poscode)
        {
            var obj = await http.GetAsync($"api/MainAsset/All-Remark?poscode={poscode}");
            var response = await obj.Content.ReadFromJsonAsync<List<MainRemarksT>>();
            return response!;
        }
        
        public async Task<List<MainRemarksT>> GetAllRemarkNoFilter()
        {
            var obj = await http.GetAsync($"api/MainAsset/GetAllRemarkNoFilter");
            var response = await obj.Content.ReadFromJsonAsync<List<MainRemarksT>>();
            return response!;
        }

        public async Task<int> GetExistRemark(string vercode)
        {
            var obj = await http.GetAsync($"api/MainAsset/Exist-Remark?vercode={vercode}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<MainRemarksT> UpdateRemark(MainRemarksT model)
        {
            var obj = await http.PutAsJsonAsync($"api/MainAsset/Update-Remark", model);
            var response = await obj.Content.ReadFromJsonAsync<MainRemarksT>();
            return response!;
        }

        #endregion REMARKS

        //===========================================================================================================================================================================

        #region HISTORY

        public async Task CreateHistory(AssetMasterHistoryT model)
        {
            await http.PostAsJsonAsync("api/MainAsset/Create-History", model);
        }

        public async Task<AssetMasterHistoryT> DeleteHistory(int id)
        {
            var obj = await http.DeleteAsync($"api/MainAsset/Delete-History?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetMasterHistoryT>();
            return response!;
        }

        public async Task<List<AssetMasterHistoryT>> GetAllHistory()
        {
            var obj = await http.GetAsync("api/MainAsset/All-History");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetMasterHistoryT>>();
            return response!;
        }

        public async Task<List<AssetMasterHistoryT>> GetHistoryById(int id)
        {
            var obj = await http.GetAsync($"api/MainAsset/GetHistoryById?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetMasterHistoryT>>();
            return response!;
        }

        public async Task<AssetMasterHistoryT> GetSingleHistory(int id)
        {
            var obj = await http.GetAsync($"api/MainAsset/Single-History?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetMasterHistoryT>();
            return response!;
        }

        public async Task<AssetMasterHistoryT> UpdateHistory(AssetMasterHistoryT model)
        {
            var obj = await http.PutAsJsonAsync($"api/MainAsset/Update-History", model);
            var response = await obj.Content.ReadFromJsonAsync<AssetMasterHistoryT>();
            return response!;
        }

        public async Task UpdateHistoryDateReturned(int? empid, int mainid, DateTime? released, DateTime? ended)
        {
            AssetMasterHistoryT model = new()
            {
                EmployeeId = (int)empid!,
                MainAssetId = mainid,
                AssignedDateReleased = released,
                EndDate = ended
            };
            await http.PutAsJsonAsync($"api/MainAsset/UpdateHistoryDateReturned?empid={empid}&mainid={mainid}&released={released}&ended={ended}", model);
        }

        #endregion HISTORY

        //===========================================================================================================================================================================

        #region IMAGE

        public async Task<int> IsFileNameExist(string jmcode, string fileName)
        {
            var obj = await http.GetAsync($"api/MainAsset/IsFileNameExist?jmcode={jmcode}&fileName={fileName}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<AssetImageT> GetImageProfileModel(string jmcode)
        {
            var obj = await http.GetAsync($"api/MainAsset/GetImageProfileModel?jmcode={jmcode}");
            var response = await obj.Content.ReadFromJsonAsync<AssetImageT>();
            return response!;
        }

        public async Task<List<AssetImageT>> GetImagesModelByAsset(string jmcode)
        {
            var obj = await http.GetAsync($"api/MainAsset/GetImagesModelByAsset?jmcode={jmcode}");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetImageT>>();
            return response!;
        }

        public async Task<byte[]> GetImageByte(string jmcode)
        {
            var obj = await http.GetAsync($"api/MainAsset/GetImageByte?jmcode={jmcode}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        public async Task<byte[]> GetImageProfileByte(string jmcode)
        {
            var obj = await http.GetAsync($"api/MainAsset/GetImageProfileByte?jmcode={jmcode}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        public async Task<byte[]> GetImageByteByFilename(string jmcode, string filename)
        {
            var obj = await http.GetAsync($"api/MainAsset/GetImageByteByFilename?jmcode={jmcode}&filename={filename}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        public async Task<string> CreateAssetImage(AssetImageT model)
        {
            var obj = await http.PostAsJsonAsync("api/MainAsset/CreateAssetImage", model);
            var response = await obj.Content.ReadFromJsonAsync<string>();
            return response!;
        }

        public async Task<AssetImageT> UpdateAssetImage(AssetImageT model)
        {
            var obj = await http.PutAsJsonAsync($"api/MainAsset/UpdateAssetImage", model);
            var response = await obj.Content.ReadFromJsonAsync<AssetImageT>();
            return response!;
        }

        public async Task<AssetImageT> DeleteAssetImage(int id)
        {
            var obj = await http.DeleteAsync($"api/MainAsset/DeleteAssetImage?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AssetImageT>();
            return response!;
        }

        #endregion IMAGE

        //===========================================================================================================================================================================

        #region IMAGE / LOGS

        public async Task<int> IsLogFileNameExist(string jmcode, string fileName, string remark)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/IsLogFileNameExist?jmcode={jmcode}&fileName={fileName}&remark={remark}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<List<MainAssetImgLogT>> GetLogImagesModelByAsset(string jmcode)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/GetLogImagesModelByAsset?jmcode={jmcode}");
            var response = await obj.Content.ReadFromJsonAsync<List<MainAssetImgLogT>>();
            return response!;
        }

        public async Task<byte[]> GetLogImageByteByVerId(string jmcode, string verid)
        {
            var obj = await http.GetAsync($"api/AccessoryAsset/GetLogImageByteByVerId?jmcode={jmcode}&verid={verid}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        public async Task<string> CreateAssetLogImage(MainAssetImgLogT model)
        {
            var obj = await http.PostAsJsonAsync("api/AccessoryAsset/CreateAssetLogImage", model);
            var response = await obj.Content.ReadFromJsonAsync<string>();
            return response!;
        }

        #endregion IMAGE / LOGS

        //===========================================================================================================================================================================

        #region LAST CHECK

        public async Task CreateLastCheck(AssetLastCheckT model)
        {
            await http.PostAsJsonAsync("api/MainAsset/CreateLastCheck", model);
        }

        public async Task<List<AssetLastCheckT>> GetAllLastCheckByMainId(int id)
        {
            var obj = await http.GetAsync($"api/MainAsset/GetAllLastCheckByMainId?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<List<AssetLastCheckT>>();
            return response!;
        }

        #endregion LAST CHECK

        //===========================================================================================================================================================================

        #region MyACCESSORIES

        public async Task<List<MainAssetAccessoriesT>> GetAllMainAccessById(int id)
        {
            var obj = await http.GetAsync($"api/MainAsset/GetAllMainAccessById?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<List<MainAssetAccessoriesT>>();
            return response!;
        }

        public async Task CreateMainAccess(MainAssetAccessoriesT model)
        {
            await http.PostAsJsonAsync("api/MainAsset/CreateMainAccess", model);
        }

        public async Task DeleteMainAccess(int mainid, int objid)
        {
            await http.DeleteAsync($"api/MainAsset/DeleteMainAccess?mainid={mainid}&objid={objid}");
        }

        #endregion MyACCESSORIES

        //===========================================================================================================================================================================

        #region MyLICENSES

        public async Task<List<MainAssetLicensesT>> GetAllMainLicenseById(int id)
        {
            var obj = await http.GetAsync($"api/MainAsset/GetAllMainLicenseById?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<List<MainAssetLicensesT>>();
            return response!;
        }

        public async Task CreateMainLicense(MainAssetLicensesT model)
        {
            await http.PostAsJsonAsync("api/MainAsset/CreateMainLicense", model);
        }

        public async Task DeleteMainLicense(int mainid, int objid)
        {
            await http.DeleteAsync($"api/MainAsset/DeleteMainLicense?mainid={mainid}&objid={objid}");
        }

        #endregion MyLICENSES

        //===========================================================================================================================================================================

        #region REPORT

        public async Task<byte[]> GenerateAssetReport(int id)
        {
            var obj = await http.GetAsync($"api/MainAsset/GenerateAssetReport?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        #endregion REPORT
    }
}