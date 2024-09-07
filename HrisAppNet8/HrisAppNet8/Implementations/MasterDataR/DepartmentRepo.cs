namespace HrisAppNet8.Implementations.MasterDataR
{
    public class DepartmentRepo(DataContext context) : IDepartment
    {
        private readonly DataContext context = context;

        public async Task CreateObj(DepartmentT model)
        {
            context.DepartmentT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<DepartmentT> DeleteObj(int id)
        {
            var obj = await context.DepartmentT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.DepartmentT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<DepartmentT>> GetAllObj() => await context.DepartmentT.Include(x => x.Division).ToListAsync();


        public async Task<DepartmentT> GetSingleObj(int id)
        {
            var obj = await context.DepartmentT.Include(x => x.Division).FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<DepartmentT> UpdateObj(DepartmentT model)
        {
            var obj = await context.DepartmentT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Name = model.Name;
            obj.DivisionId = model.DivisionId;

            await context.SaveChangesAsync();
            var returnobj = await context.DepartmentT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<int> GetNextInsertId()
        {
            var obj = await context.DepartmentT.ToListAsync();

            return (obj.Count + 1);
        }
        public async Task<int> IsSharedExist(int divid)
        {
            var obj = await context.DepartmentT.Where(e => e.DivisionId == divid && e.Name == "Shared").ToListAsync();

            return (obj.Count);
        }
    }
}