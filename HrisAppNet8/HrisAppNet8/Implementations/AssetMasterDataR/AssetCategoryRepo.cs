namespace HrisAppNet8.Implementations.AssetMasterDataR
{
    public class AssetCategoryRepo(DataContext context) : IAssetCategory
    {
        private readonly DataContext context = context;

        public async Task CreateObj(AssetCategoryT model)
        {
            context.AssetCategoryT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<AssetCategoryT> DeleteObj(int id)
        {
            var obj = await context.AssetCategoryT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.AssetCategoryT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<AssetCategoryT>> GetAllObj() => await context.AssetCategoryT.ToListAsync();

        public async Task<AssetCategoryT> GetSingleObj(int id)
        {
            var obj = await context.AssetCategoryT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<AssetCategoryT> UpdateObj(AssetCategoryT model)
        {
            var obj = await context.AssetCategoryT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.ACat_Name = model.ACat_Name;

            await context.SaveChangesAsync();
            var returnobj = await context.AssetCategoryT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<int> GetLastCode()
        {
            var lastitem = await context.AssetCategoryT.OrderByDescending(e => e.Id).FirstOrDefaultAsync();
            if (lastitem != null)
            {
                string code = lastitem.ACat_Code;
                string numericPart = code.Substring(3);
                return Convert.ToInt32(numericPart);
            }
            return 0;
        }
    }
}
