using ShareLibrary.Interfaces.IAssetMasterData;

namespace HrisAppNet8.Implementations.AssetMasterDataR
{
    public class AssetTypeRepo(DataContext context) : IAssetType
    {
        private readonly DataContext context = context;

        public async Task CreateObj(AssetTypesT model)
        {
            context.AssetTypesT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<AssetTypesT> DeleteObj(int id)
        {
            var obj = await context.AssetTypesT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.AssetTypesT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<AssetTypesT>> GetAllObj() => await context.AssetTypesT.ToListAsync();

        public async Task<AssetTypesT> GetSingleObj(int id)
        {
            var obj = await context.AssetTypesT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<AssetTypesT> UpdateObj(AssetTypesT model)
        {
            var obj = await context.AssetTypesT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.AType_Name = model.AType_Name;

            await context.SaveChangesAsync();
            var returnobj = await context.AssetTypesT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<int> GetLastCode()
        {
            var lastitem = await context.AssetTypesT.OrderByDescending(e => e.Id).FirstOrDefaultAsync();
            if (lastitem != null)
            {
                return Convert.ToInt32(lastitem.AType_Code);
            }
            return 000;
        }
    }
}