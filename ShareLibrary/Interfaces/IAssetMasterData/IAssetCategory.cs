using ShareLibrary.Models.AssetMasterDataM;

namespace ShareLibrary.Interfaces.IAssetMasterData
{
    public interface IAssetCategory
    {
        Task CreateObj(AssetCategoryT model);
        Task<AssetCategoryT> UpdateObj(AssetCategoryT model);
        Task<AssetCategoryT> DeleteObj(int id);
        Task<List<AssetCategoryT>> GetAllObj();
        Task<AssetCategoryT> GetSingleObj(int id);
        Task<int> GetLastCode();
    }
}
