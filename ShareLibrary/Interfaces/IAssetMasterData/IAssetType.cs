using ShareLibrary.Models.AssetMasterDataM;

namespace ShareLibrary.Interfaces.IAssetMasterData
{
    public interface IAssetType
    {
        Task CreateObj(AssetTypesT model);
        Task<AssetTypesT> UpdateObj(AssetTypesT model);
        Task<AssetTypesT> DeleteObj(int id);
        Task<List<AssetTypesT>> GetAllObj();
        Task<AssetTypesT> GetSingleObj(int id);
        Task<int> GetLastCode();
    }
}
