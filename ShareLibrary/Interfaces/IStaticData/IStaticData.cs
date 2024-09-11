using ShareLibrary.Models.MasterDataM;
using ShareLibrary.Models.StaticDataM;
using ShareLibrary.Models.UserM;

namespace ShareLibrary.Interfaces.IStaticData
{
    public interface IStaticData
    {
        Task<List<StatusT>> GetAllEmpStatus();
        Task<List<GenderT>> GetAllGender();
        Task<List<CivilStatusT>> GetAllCivilStatus();
        Task<List<EmerRelationshipT>> GetAllEmerRelationship();
        Task<List<EmploymentStatusT>> GetAllEmploymentStatus();
        Task<List<RateTypeT>> GetAllRateTypes();
        Task<List<CashBondT>> GetAllCashbond();

        Task<List<AssetStatusT>> GetAllAssetStatus();
        Task<List<UOMT>> GetAllUOM();

        Task<List<UserRoleT>> GetAllUserRoles();
    }
}
