using ShareLibrary.Models.MasterDataM;

namespace ShareLibrary.Interfaces.IMasterData
{
    public interface IDivision
    {
        Task CreateObj(DivisionT model);
        Task<DivisionT> UpdateObj(DivisionT model);
        Task<DivisionT> DeleteObj(int id);
        Task<List<DivisionT>> GetAllObj();
        Task<List<string>> GetAllDivisionName();
        Task<DivisionT> GetSingleObj(int id);
        Task<int> GetNextInsertId();
    }
}
