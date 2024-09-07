namespace HrisAppNet8.Implementations.MasterDataR
{
    public class SectionRepo(DataContext context) : ISection
    {
        private readonly DataContext context = context;

        public async Task CreateObj(SectionT model)
        {
            context.SectionT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<SectionT> DeleteObj(int id)
        {
            var obj = await context.SectionT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.SectionT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<SectionT>> GetAllObj() => await context.SectionT
            .Include(x => x.Division)
            .Include(x => x.Department)
            .ToListAsync();

        public async Task<SectionT> GetSingleObj(int id)
        {
            var obj = await context.SectionT
            .Include(x => x.Division)
            .Include(x => x.Department)
            .FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<SectionT> UpdateObj(SectionT model)
        {
            var obj = await context.SectionT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Name = model.Name;
            obj.DivisionId = model.DivisionId;
            obj.DepartmentId = model.DepartmentId;

            await context.SaveChangesAsync();
            var returnobj = await context.SectionT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }


        public async Task<int> GetNextInsertId()
        {
            var obj = await context.SectionT.ToListAsync();

            return (obj.Count + 1);
        }
        public async Task<int> IsSharedExist(int divid, int deptid)
        {
            var obj = await context.SectionT.Where(e => e.DivisionId == divid && e.DepartmentId == deptid && e.Name == "Shared").ToListAsync();

            return (obj.Count);
        }
    }
}
