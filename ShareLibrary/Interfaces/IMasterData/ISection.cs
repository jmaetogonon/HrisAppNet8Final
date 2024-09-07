using ShareLibrary.Models.MasterDataM;

namespace ShareLibrary.Interfaces.IMasterData
{
    public interface ISection
    {
        Task CreateObj(SectionT model);
        Task<SectionT> UpdateObj(SectionT model);
        Task<SectionT> DeleteObj(int id);
        Task<List<SectionT>> GetAllObj();
        Task<SectionT> GetSingleObj(int id);
        Task<int> GetNextInsertId();
        Task<int> IsSharedExist(int divid, int deptid);
    }
}
