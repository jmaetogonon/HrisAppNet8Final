using ShareLibrary.Models.AssetMasterDataM;

namespace ShareLibrary.Interfaces.IAssetMasterData
{
    public interface IAssetSubCategory
    {
        Task CreateObj(AssetSubCategoryT model);
        Task<AssetSubCategoryT> UpdateObj(AssetSubCategoryT model);
        Task<AssetSubCategoryT> DeleteObj(int id);
        Task<List<AssetSubCategoryT>> GetAllObj();
        Task<AssetSubCategoryT> GetSingleObj(int id);
        Task<int> GetLastCode();
    }
}
