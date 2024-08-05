using ShareLibrary.Models.AssetMasterDataM;

namespace ShareLibrary.Interfaces.IAssetMasterData
{
    public interface IAssetSubCategory2
    {
        Task CreateObj(AssetSubCategory2T model);
        Task<AssetSubCategory2T> UpdateObj(AssetSubCategory2T model);
        Task<AssetSubCategory2T> DeleteObj(int id);
        Task<List<AssetSubCategory2T>> GetAllObj();
        Task<AssetSubCategory2T> GetSingleObj(int id);
        Task<int> GetLastCode();
    }
}
