namespace HrisAppNet8.Implementations.AssetMasterDataR
{
    public class AssetSubCategory2Repo(DataContext context) : IAssetSubCategory2
    {
        private readonly DataContext context = context;

        public async Task CreateObj(AssetSubCategory2T model)
        {
            context.AssetSubCategory2T.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<AssetSubCategory2T> DeleteObj(int id)
        {
            var obj = await context.AssetSubCategory2T.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.AssetSubCategory2T.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<AssetSubCategory2T>> GetAllObj() => await context.AssetSubCategory2T.Include(e => e.Category).Include(e => e.SubCategory).ToListAsync();

        public async Task<AssetSubCategory2T> GetSingleObj(int id)
        {
            var obj = await context.AssetSubCategory2T.Include(e => e.Category).Include(e => e.SubCategory).FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<AssetSubCategory2T> UpdateObj(AssetSubCategory2T model)
        {
            var obj = await context.AssetSubCategory2T.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.ASubCat2_Name = model.ASubCat2_Name;
            obj.CategoryId = model.CategoryId;
            obj.SubCategoryId = model.SubCategoryId;

            await context.SaveChangesAsync();
            var returnobj = await context.AssetSubCategory2T.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<int> GetLastCode()
        {
            var lastitem = await context.AssetSubCategory2T.OrderByDescending(e => e.Id).FirstOrDefaultAsync();
            if (lastitem != null)
            {
                string code = lastitem.ASubCat2_Code;
                string numericPart = code.Substring(5);
                return Convert.ToInt32(numericPart);
            }
            return 0;
        }
    }
}
