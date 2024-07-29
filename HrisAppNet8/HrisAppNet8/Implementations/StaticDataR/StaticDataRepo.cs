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

    }
}
