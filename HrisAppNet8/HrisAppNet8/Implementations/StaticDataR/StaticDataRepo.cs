namespace HrisAppNet8.Implementations.StaticDataR
{
    public class StaticDataRepo(DataContext context) : IStaticData
    {
        private readonly DataContext context = context;
        public async Task<List<StatusT>> GetAllEmpStatus() => await context.StatusT.ToListAsync();
        public async Task<List<GenderT>> GetAllGender() => await context.GenderT.ToListAsync();
        public async Task<List<CivilStatusT>> GetAllCivilStatus() => await context.CivilStatusT.ToListAsync();
        public async Task<List<EmerRelationshipT>> GetAllEmerRelationship() => await context.EmerRelationshipT.ToListAsync();
        public async Task<List<EmploymentStatusT>> GetAllEmploymentStatus() => await context.EmploymentStatusT.ToListAsync();
        public async Task<List<RateTypeT>> GetAllRateTypes() => await context.RateTypeT.ToListAsync();
        public async Task<List<CashBondT>> GetAllCashbond() => await context.CashBondT.ToListAsync();
        public async Task<List<AssetStatusT>> GetAllAssetStatus() => await context.AssetStatusT.ToListAsync();
        public async Task<List<UOMT>> GetAllUOM() => await context.UOMT.ToListAsync();
        public async Task<List<UserRoleT>> GetAllUserRoles() => await context.UserRoleT.ToListAsync();

    }
}
