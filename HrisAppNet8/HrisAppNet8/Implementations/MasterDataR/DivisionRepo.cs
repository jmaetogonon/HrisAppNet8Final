namespace HrisAppNet8.Implementations.MasterDataR
{
    public class DivisionRepo(DataContext context) : IDivision
    {
        private readonly DataContext context = context;

        public async Task CreateObj(DivisionT model)
        {
            context.DivisionT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<DivisionT> DeleteObj(int id)
        {
            var obj = await context.DivisionT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.DivisionT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<DivisionT>> GetAllObj() => await context.DivisionT.ToListAsync();
        public async Task<List<string>> GetAllDivisionName()
        {
          var masterlist =  await context.DivisionT.ToListAsync();
            List<string> returnlist = [];
            foreach (var master in masterlist) { 
                returnlist.Add(master.Name);
            }
            return returnlist;
        }

        public async Task<DivisionT> GetSingleObj(int id)
        {
            var obj = await context.DivisionT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<DivisionT> UpdateObj(DivisionT model)
        {
            var obj = await context.DivisionT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Name = model.Name;

            await context.SaveChangesAsync();
            var returnobj = await context.DivisionT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<int> GetNextInsertId()
        {
            var obj = await context.DivisionT.ToListAsync();

            return (obj.Count + 1);
        }
    }
}