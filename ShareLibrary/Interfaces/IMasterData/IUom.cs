using ShareLibrary.Models.MasterDataM;

namespace ShareLibrary.Interfaces.IMasterData
{
    public interface IUom
    {
        Task<int> CreateObj(UOMT model);
        Task<UOMT> UpdateObj(UOMT model);
        Task<UOMT> DeleteObj(int id);
        Task<List<UOMT>> GetAllObj();
        Task<UOMT> GetSingleObj(int id);
    }
}
