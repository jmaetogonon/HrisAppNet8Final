using ShareLibrary.Models.EmployeeM;

namespace ShareLibrary.Interfaces.IEmployee
{
    public interface IEmployeeM
    {
        Task CreateObj(EmployeeT model);
        Task<EmployeeT> UpdateObj(EmployeeT model);
        Task<EmployeeT> DeleteObj(int id);
        Task<List<EmployeeT>> GetAllObj();
        Task<EmployeeT> GetSingleObj(int id);



        Task<byte[]> GetImageByte(string verCode, int gender);


        Task<List<Emp_PosHistoryT>> GetEmpPosHistoryDateEndedIsNotNullByPosCode(string poscode);
    }
}