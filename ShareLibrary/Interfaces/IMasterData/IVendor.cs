using ShareLibrary.Models.MasterDataM;

namespace ShareLibrary.Interfaces.IMasterData
{
    public interface IVendor
    {
        Task<int> CreateObj(VendorT model);
        Task<VendorT> UpdateObj(VendorT model);
        Task<VendorT> DeleteObj(int id);
        Task<List<VendorT>> GetAllObj();
        Task<VendorT> GetSingleObj(int id);
    }
}
