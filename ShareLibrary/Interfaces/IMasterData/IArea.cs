using ShareLibrary.Models.MasterDataM;

namespace ShareLibrary.Interfaces.IMasterData
{
    public interface IArea
    {
        Task CreateObj(AreaT model);
        Task<AreaT> UpdateObj(AreaT model);
        Task<AreaT> DeleteObj(int id);
        Task<List<AreaT>> GetAllObj();
        Task<AreaT> GetSingleObj(int id);
    }
}
