namespace HrisAppNet8.Implementations.AssetMasterDataR
{
    public class AssetSubCategoryRepo(DataContext context) : IAssetSubCategory
    {
        private readonly DataContext context = context;

        public async Task CreateObj(AssetSubCategoryT model)
        {
            context.AssetSubCategoryT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<AssetSubCategoryT> DeleteObj(int id)
        {
            var obj = await context.AssetSubCategoryT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.AssetSubCategoryT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<AssetSubCategoryT>> GetAllObj() => await context.AssetSubCategoryT.Include(e=>e.Category).ToListAsync();

        public async Task<AssetSubCategoryT> GetSingleObj(int id)
        {
            var obj = await context.AssetSubCategoryT.Include(e => e.Category).FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<AssetSubCategoryT> UpdateObj(AssetSubCategoryT model)
        {
            var obj = await context.AssetSubCategoryT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.ASubCat_Name = model.ASubCat_Name;
            obj.CategoryId = model.CategoryId;

            await context.SaveChangesAsync();
            var returnobj = await context.AssetSubCategoryT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<int> GetLastCode()
        {
            var lastitem = await context.AssetSubCategoryT.OrderByDescending(e => e.Id).FirstOrDefaultAsync();
            if (lastitem != null)
            {
                string code = lastitem.ASubCat_Code;
                string numericPart = code.Substring(4);
                return Convert.ToInt32(numericPart);
            }
            return 000;
        }
    }
}
