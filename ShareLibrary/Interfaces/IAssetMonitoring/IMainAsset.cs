using ShareLibrary.Models.AssetMonitoringM.Accessory;
using ShareLibrary.Models.AssetMonitoringM.MainAss;
using ShareLibrary.Models.Dummy;

namespace ShareLibrary.Interfaces.IAssetMonitoring
{
    public interface IMainAsset
    {
        #region MAIN ASSET

        Task CreateObj(AssetMasterT model);

        Task<AssetMasterT> UpdateObj(AssetMasterT model);

        Task<AssetMasterT> DeleteObj(int id);

        Task<List<AssetMasterT>> GetAllObj();
        Task<List<AssetMasterT>> GetAssetsByEmployee(int empid);

        Task<AssetMasterT> GetSingleObj(int id);

        Task<int> GetLastCode(int type, int cat, int subcat);

        Task<int> GetNextNavObjId(int currentId);

        Task<int> GetPreviousNavObjId(int currentId);

        #endregion MAIN ASSET

        #region REMARKS

        Task CreateRemark(MainRemarksT model);

        Task<MainRemarksT> UpdateRemark(MainRemarksT model);

        Task<MainRemarksT> DeleteRemark(int id);

        Task<List<MainRemarksT>> GetAllRemark(string code);
        Task<List<MainRemarksT>> GetAllRemarkNoFilter();

        Task<int> GetExistRemark(string vercode);

        #endregion REMARKS

        #region HISTORY

        Task CreateHistory(AssetMasterHistoryT model);
        Task UpdateHistoryDateReturned(int? empid, int mainid, DateTime? released, DateTime? ended);

        Task<AssetMasterHistoryT> UpdateHistory(AssetMasterHistoryT model);

        Task<AssetMasterHistoryT> DeleteHistory(int id);

        Task<List<AssetMasterHistoryT>> GetAllHistory();

        Task<List<AssetMasterHistoryT>> GetHistoryById(int id);

        Task<AssetMasterHistoryT> GetSingleHistory(int id);

        #endregion HISTORY

        #region IMAGES

        Task<int> IsFileNameExist(string jmcode, string fileName);

        Task<AssetImageT> GetImageProfileModel(string jmcode);

        Task<List<AssetImageT>> GetImagesModelByAsset(string jmcode);

        Task<byte[]> GetImageByte(string jmcode);

        Task<byte[]> GetImageProfileByte(string jmcode);

        Task<byte[]> GetImageByteByFilename(string jmcode, string filename);

        Task<string> CreateAssetImage(AssetImageT model);

        Task<AssetImageT> UpdateAssetImage(AssetImageT model);

        Task<AssetImageT> DeleteAssetImage(int id);

        #endregion IMAGES

        #region ASSET IMAGES / LOGS

        Task<int> IsLogFileNameExist(string jmcode, string fileName, string remark);

        Task<List<MainAssetImgLogT>> GetLogImagesModelByAsset(string jmcode);

        Task<byte[]> GetLogImageByteByVerId(string jmcode, string verid);

        Task<string> CreateAssetLogImage(MainAssetImgLogT model);

        #endregion ASSET IMAGES / LOGS

        #region LAST CHECK

        Task CreateLastCheck(AssetLastCheckT model);

        Task<List<AssetLastCheckT>> GetAllLastCheckByMainId(int id);

        #endregion LAST CHECK

        #region MyACCESSORIES

        Task<List<MainAssetAccessoriesT>> GetAllMainAccessById(int id);

        Task CreateMainAccess(MainAssetAccessoriesT model);

        Task DeleteMainAccess(int mainid, int objid);

        #endregion MyACCESSORIES

        #region MyLICENSES

        Task<List<MainAssetLicensesT>> GetAllMainLicenseById(int id);

        Task CreateMainLicense(MainAssetLicensesT model);

        Task DeleteMainLicense(int mainid, int objid);

        #endregion MyLICENSES

        #region REPORT
        Task<byte[]> GenerateAssetReport(int id);

        #endregion
    }
}