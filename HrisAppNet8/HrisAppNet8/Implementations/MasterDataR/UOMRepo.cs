namespace HrisAppNet8.Implementations.MasterDataR
{
    public class UOMRepo(DataContext context) : IUom
    {
        private readonly DataContext context = context;

        public async Task<int> CreateObj(UOMT model)
        {
            var isexist = await context.UOMT.Where(e => e.Code.ToLower() == model.Code.ToLower()).ToListAsync();
            if (isexist.Any()) return 0;

            context.UOMT.Add(model);
            await context.SaveChangesAsync();
            return 1;
        }

        public async Task<UOMT> DeleteObj(int id)
        {
            var obj = await context.UOMT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.UOMT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<UOMT>> GetAllObj() => await context.UOMT.ToListAsync();

        public async Task<UOMT> GetSingleObj(int id)
        {
            var obj = await context.UOMT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<UOMT> UpdateObj(UOMT model)
        {
            var obj = await context.UOMT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Code = model.Code;
            obj.Description = model.Description;

            await context.SaveChangesAsync();
            var returnobj = await context.UOMT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }
    }
}
