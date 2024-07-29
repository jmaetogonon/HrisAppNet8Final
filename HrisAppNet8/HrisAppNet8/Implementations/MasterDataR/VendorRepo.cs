namespace HrisAppNet8.Implementations.MasterDataR
{
    public class VendorRepo(DataContext context) : IVendor
    {
        private readonly DataContext context = context;

        public async Task<int> CreateObj(VendorT model)
        {
            var isexist = await context.VendorT.Where(e => e.Code.ToLower() == model.Code.ToLower()).ToListAsync();
            if (isexist.Any()) return 0;

            context.VendorT.Add(model);
            await context.SaveChangesAsync();
            return 1;
        }

        public async Task<VendorT> DeleteObj(int id)
        {
            var obj = await context.VendorT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.VendorT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<VendorT>> GetAllObj() => await context.VendorT.ToListAsync();

        public async Task<VendorT> GetSingleObj(int id)
        {
            var obj = await context.VendorT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<VendorT> UpdateObj(VendorT model)
        {
            var obj = await context.VendorT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Code = model.Code;
            obj.Name = model.Name;

            await context.SaveChangesAsync();
            var returnobj = await context.VendorT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }
    }
}
