using Microsoft.FluentUI.AspNetCore.Components.Extensions;

namespace HrisAppNet8.Implementations.AnnouncementR
{
    public class AnnouncementRepo(DataContext context) : IAnnouncementM
    {
        private readonly DataContext context = context;

        public async Task CreateObj(AnnouncementT model)
        {
            context.AnnouncementT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<AnnouncementT> DeleteObj(int id)
        {
            var obj = await context.AnnouncementT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.AnnouncementT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<AnnouncementT>> GetAllObj() => await context.AnnouncementT.ToListAsync();
        public async Task<List<AnnouncementT>> GetActiveObj() => await context.AnnouncementT
                .Where(d => (d.DateStart!.Value.Date == DateTime.Now.Date && d.DateEnd!.Value.Date >= DateTime.Now.Date)
                         || (d.DateStart.Value.Date <= DateTime.Now.Date && d.DateEnd!.Value.Date >= DateTime.Now.Date)).OrderByDescending(t => t.DateStart)
                .ToListAsync();

        public async Task<AnnouncementT> GetSingleObj(int id)
        {
            var obj = await context.AnnouncementT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<AnnouncementT> UpdateObj(AnnouncementT model)
        {
            var obj = await context.AnnouncementT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Ann_Code = model.Ann_Code;
            obj.Ann_Title = model.Ann_Title;
            obj.Ann_Desc = model.Ann_Desc;
            obj.StatusId = model.StatusId;
            obj.DateStart = model.DateStart;
            obj.DateEnd = model.DateEnd;

            await context.SaveChangesAsync();
            var returnobj = await context.AnnouncementT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }
    }
}
