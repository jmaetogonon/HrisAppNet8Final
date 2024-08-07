using ShareLibrary.Models.AssetMonitoringM.Accessory;

namespace ShareLibrary.Interfaces.IAssetMonitoring
{
    public interface IAccessoryAsset
    {
        #region ACCESSORY

        Task CreateObj(AssetAccessoryT model);

        Task<AssetAccessoryT> UpdateObj(AssetAccessoryT model);

        Task<AssetAccessoryT> DeleteObj(int id);

        Task<List<AssetAccessoryT>> GetAllObj();

        Task<AssetAccessoryT> GetSingleObj(int id);

        Task<int> GetLastCode(int cat, int subcat);

        #endregion ACCESSORY

        #region REMARKS

        Task CreateRemark(AccessoryRemarksT model);

        Task<AccessoryRemarksT> UpdateRemark(AccessoryRemarksT model);

        Task<AccessoryRemarksT> DeleteRemark(int id);

        Task<List<AccessoryRemarksT>> GetAllRemark(string code);

        Task<int> GetExistRemark(string vercode);

        #endregion REMARKS

        #region HISTORY

        Task CreateHistory(AssetAccessHistoryT model);

        Task<AssetAccessHistoryT> UpdateHistory(AssetAccessHistoryT model);
        Task<AssetAccessHistoryT> UpdateHistoryDateUnassigned(AssetAccessHistoryT model);

        Task<AssetAccessHistoryT> DeleteHistory(int id);

        Task<List<AssetAccessHistoryT>> GetAllHistory();

        Task<List<AssetAccessHistoryT>> GetHistoryById(int id);
        Task<AssetAccessHistoryT> GetHistoryByMAINandACCId(int mainid, int accid);

        Task<AssetAccessHistoryT> GetSingleHistory(int id);

        #endregion HISTORY

        #region IMAGES

        Task<int> IsFileNameExist(string jmcode, string fileName);

        Task<AssetAccessImageT> GetImageProfileModel(string jmcode);

        Task<List<AssetAccessImageT>> GetImagesModelByAsset(string jmcode);

        Task<byte[]> GetImageByte(string jmcode);

        Task<byte[]> GetImageProfileByte(string jmcode);

        Task<byte[]> GetImageByteByFilename(string jmcode, string filename);

        Task<string> CreateAssetImage(AssetAccessImageT model);

        Task<AssetAccessImageT> UpdateAssetImage(AssetAccessImageT model);

        Task<AssetAccessImageT> DeleteAssetImage(int id);

        #endregion IMAGES

        #region ASSET IMAGES / LOGS

        Task<int> IsLogFileNameExist(string jmcode, string fileName, string remark);

        Task<List<AccessImgLogT>> GetLogImagesModelByAsset(string jmcode);

        Task<byte[]> GetLogImageByteByVerId(string jmcode, string verid);

        Task<string> CreateAssetLogImage(AccessImgLogT model);

        #endregion ASSET IMAGES / LOGS
    }
}