using Microsoft.AspNetCore.Components.Authorization;
using ShareLibrary.Interfaces.IEmployee;
using ShareLibrary.Models.EmployeeM;

namespace HrisAppNet8.Implementations.EmployeeR
{
    public class EmployeeRepo(DataContext context, IWebHostEnvironment evs, AuthenticationStateProvider authenticationStateProvider) : IEmployeeM
    {
        private readonly DataContext context = context;
        private readonly IWebHostEnvironment _evs = evs ?? throw new ArgumentNullException(nameof(evs));
        private readonly AuthenticationStateProvider _authenticationStateProvider = authenticationStateProvider;

        #region EMPLOYEE

        public async Task CreateObj(EmployeeT model)
        {
            context.EmployeeT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<EmployeeT> DeleteObj(int id)
        {
            var obj = await context.EmployeeT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.EmployeeT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<EmployeeT>> GetAllObj() => await context.EmployeeT
                .Include(em => em.Status)
                .Include(em => em.EmploymentStatus)
                .Include(em => em.EmerRelationship)
                .Include(em => em.Gender)
                .Include(em => em.CivilStatus)
                .Include(em => em.Division)
                .Include(em => em.Department)
                .Include(em => em.Area)
            .ToListAsync();

        public async Task<EmployeeT> GetSingleObj(int id)
        {
            var obj = await context.EmployeeT
                .Include(em => em.Status)
                .Include(em => em.EmploymentStatus)
                .Include(em => em.EmerRelationship)
                .Include(em => em.Gender)
                .Include(em => em.CivilStatus)
                .Include(em => em.Division)
                .Include(em => em.Department)
                .Include(em => em.Area)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<EmployeeT> UpdateObj(EmployeeT model)
        {
            var obj = await context.EmployeeT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.FirstName = model.FirstName;

            await context.SaveChangesAsync();
            var returnobj = await context.EmployeeT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }
        #endregion


        #region IMAGE
        public async Task<byte[]> GetImageByte(string verCode, int gender)
        {
            string _nullfilename = "avatarorimage.jpg";
            var _model = context.EmpPictureT.FirstOrDefault(d => d.Verify_Id == verCode);
            if (_model == null)
            {
                var _nullurl = "C:\\Users\\jmabasa\\source\\repos\\01 Mae Main Projects\\HrisAppNet8\\HrisAppNet8\\HrisAppNet8\\wwwroot\\images\\icons";
                if (gender == 1) // male
                {
                    _nullfilename = "avatarmaleholder.jpg";
                }
                else
                {
                    _nullfilename = "avatarfemaleholder.jpg";
                }
                var _nullpath = Path.Combine(_evs.ContentRootPath, _nullurl, _nullfilename);

                var _nullmemory = new MemoryStream();
                using (var _stream = new FileStream(_nullpath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    await _stream.CopyToAsync(_nullmemory);
                }
                _nullmemory.Position = 0;
                return _nullmemory.ToArray();
            }

            var _path = Path.Combine(_evs.ContentRootPath, _model.Img_URL, _model.Img_Filename);

            var _memory = new MemoryStream();
            using (var _stream = new FileStream(_path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                await _stream.CopyToAsync(_memory);
            }
            _memory.Position = 0;
            return _memory.ToArray();
        }

        #endregion


        #region EMP POS HISTORY
        public async Task<List<Emp_PosHistoryT>> GetEmpPosHistoryDateEndedIsNotNullByPosCode(string poscode) => await context.Emp_PosHistoryT.Where(x => x.newPositionCode == poscode && x.DateEnded != null).ToListAsync();
        #endregion
    }
}
