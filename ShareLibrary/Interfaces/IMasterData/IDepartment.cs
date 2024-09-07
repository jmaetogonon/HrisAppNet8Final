using ShareLibrary.Models.MasterDataM;

namespace ShareLibrary.Interfaces.IMasterData
{
    public interface IDepartment
    {
        Task CreateObj(DepartmentT model);
        Task<DepartmentT> UpdateObj(DepartmentT model);
        Task<DepartmentT> DeleteObj(int id);
        Task<List<DepartmentT>> GetAllObj();
        Task<DepartmentT> GetSingleObj(int id); 
        Task<int> GetNextInsertId();
        Task<int> IsSharedExist(int divid);
    }
}
