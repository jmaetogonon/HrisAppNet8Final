namespace HrisAppNet8.Implementations.MasterDataR
{
    public class AreaRepo(DataContext context) : IArea
    {
        private readonly DataContext context = context;

        public async Task CreateObj(AreaT model)
        {
            context.AreaT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<AreaT> DeleteObj(int id)
        {
            var obj = await context.AreaT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.AreaT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<AreaT>> GetAllObj() => await context.AreaT.ToListAsync();

        public async Task<AreaT> GetSingleObj(int id)
        {
            var obj = await context.AreaT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<AreaT> UpdateObj(AreaT model)
        {
            var obj = await context.AreaT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Name = model.Name;

            await context.SaveChangesAsync();
            var returnobj = await context.AreaT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }
    }
}
