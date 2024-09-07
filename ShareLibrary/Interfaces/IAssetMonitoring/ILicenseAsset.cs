using ShareLibrary.Models.AssetMonitoringM.License;

namespace ShareLibrary.Interfaces.IAssetMonitoring
{
    public interface ILicenseAsset
    {
        #region LICENSE

        Task CreateObj(AssetLicenseT model);

        Task<AssetLicenseT> UpdateObj(AssetLicenseT model);

        Task<AssetLicenseT> DeleteObj(int id);

        Task<List<AssetLicenseT>> GetAllObj();
        Task<List<AssetLicenseT>> GetAssetsByEmployee(int empid);

        Task<AssetLicenseT> GetSingleObj(int id);

        Task<int> GetLastCode(int cat, int subcat);

        #endregion LICENSE

        #region REMARKS

        Task CreateRemark(AssetLicenseRemarksT model);

        Task<AssetLicenseRemarksT> UpdateRemark(AssetLicenseRemarksT model);

        Task<AssetLicenseRemarksT> DeleteRemark(int id);

        Task<List<AssetLicenseRemarksT>> GetAllRemark(string code);

        Task<int> GetExistRemark(string vercode);

        #endregion REMARKS

        #region HISTORY

        Task CreateHistory(AssetLicenseHistoryT model);

        Task<AssetLicenseHistoryT> UpdateHistory(AssetLicenseHistoryT model);

        Task<AssetLicenseHistoryT> UpdateHistoryDateUnassigned(AssetLicenseHistoryT model);

        Task<AssetLicenseHistoryT> DeleteHistory(int id);

        Task<List<AssetLicenseHistoryT>> GetAllHistory();

        Task<List<AssetLicenseHistoryT>> GetHistoryById(int id);

        Task<AssetLicenseHistoryT> GetHistoryByMAINandACCId(int mainid, int accid);

        Task<AssetLicenseHistoryT> GetSingleHistory(int id);

        #endregion HISTORY

        #region IMAGES

        Task<int> IsFileNameExist(string jmcode, string fileName);

        Task<AssLicenseImageT> GetImageProfileModel(string jmcode);

        Task<List<AssLicenseImageT>> GetImagesModelByAsset(string jmcode);

        Task<byte[]> GetImageByte(string jmcode);

        Task<byte[]> GetImageProfileByte(string jmcode);

        Task<byte[]> GetImageByteByFilename(string jmcode, string filename);

        Task<string> CreateAssetImage(AssLicenseImageT model);

        Task<AssLicenseImageT> UpdateAssetImage(AssLicenseImageT model);

        Task<AssLicenseImageT> DeleteAssetImage(int id);

        #endregion IMAGES
    }
}