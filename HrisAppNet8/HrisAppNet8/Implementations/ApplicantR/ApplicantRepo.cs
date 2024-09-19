using Microsoft.AspNetCore.Components.Authorization;
using ShareLibrary.Models.ApplicantM.AppFamily;

namespace HrisAppNet8.Implementations.ApplicantR
{
    public class ApplicantRepo(DataContext context, IWebHostEnvironment evs, AuthenticationStateProvider authenticationStateProvider) : IApplicant
    {
        private readonly DataContext context = context;
        private readonly IWebHostEnvironment _evs = evs ?? throw new ArgumentNullException(nameof(evs));
        private readonly AuthenticationStateProvider _authenticationStateProvider = authenticationStateProvider;

        #region APPLICANT

        public async Task<string> CreateObj(ApplicantT model)
        {
            context.ApplicantT.Add(model);
            await context.SaveChangesAsync();

            return model.Verify_Id;
        }

        public async Task<ApplicantT> DeleteObj(int id)
        {
            var obj = await context.ApplicantT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.ApplicantT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<ApplicantT>> GetAllObj() => await context.ApplicantT
                .Include(em => em.EmerRelationship)
                .Include(em => em.Gender)
                .Include(em => em.CivilStatus)
                .OrderBy(em => em.Id)
            .ToListAsync();

        public async Task<ApplicantT> GetSingleObj(int id)
        {
            var obj = await context.ApplicantT
                .Include(em => em.EmerRelationship)
                .Include(em => em.Gender)
                .Include(em => em.CivilStatus)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<ApplicantT> UpdateObj(ApplicantT model)
        {
            var obj = await context.ApplicantT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.FirstName = model.FirstName;
            obj.LastName = model.LastName;
            obj.MiddleName = model.MiddleName;
            obj.Extension = model.Extension;
            obj.MobileNumber = model.MobileNumber;
            obj.Email = model.Email;
            obj.Height = model.Height;
            obj.Weight = model.Weight;
            obj.Birthdate = (DateTime)model.Birthdate!;
            obj.Age = model.Age;
            obj.Nationality = model.Nationality;
            obj.GenderId = model.GenderId;
            obj.CivilStatusId = model.CivilStatusId;
            obj.Religion = model.Religion;

            DateTime currentDate = DateTime.Today;
            int age = currentDate.Year - model.Birthdate.Year;

            if (model.Birthdate > currentDate.AddYears(-age))
                age--;

            obj.Age = age;

            await context.SaveChangesAsync();
            var returnobj = await context.ApplicantT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        #endregion APPLICANT

        //====================================================================================================================================================================

        #region ADDRESS

        public async Task CreateAddress(App_AddressT model)
        {
            context.App_AddressT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<App_AddressT> DeleteAddress(int id)
        {
            var obj = await context.App_AddressT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.App_AddressT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<App_AddressT> GetAllAddressByEmp(string verid)
        {
            var obj = await context.App_AddressT.FirstOrDefaultAsync(x => x.Verify_Id == verid);
            if (obj is null) return null!;
            return obj;
        }

        public async Task<App_AddressT> GetSingleAddress(int id)
        {
            var obj = await context.App_AddressT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<App_AddressT> UpdateAddress(App_AddressT model)
        {
            var obj = await context.App_AddressT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.CurrentAdd = model.CurrentAdd;
            obj.CurrentCity = model.CurrentCity;
            obj.CurrentProvince = model.CurrentProvince;
            obj.CurrentZipCode = model.CurrentZipCode;
            obj.PermanentCountry = model.PermanentCountry;
            obj.PermanentAdd = model.PermanentAdd;
            obj.PermanentCity = model.PermanentCity;
            obj.PermanentProvince = model.PermanentProvince;
            obj.PermanentZipCode = model.PermanentZipCode;
            obj.CurrentCountry = model.CurrentCountry;

            await context.SaveChangesAsync();
            var returnobj = await context.App_AddressT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        #endregion ADDRESS

        //====================================================================================================================================================================

        #region IMAGE

        public async Task<App_PictureT> GetImageProfileModel(string verCode)
        {
            var obj = await context.App_PictureT.FirstOrDefaultAsync(e => e.Verify_Id == verCode);
            if (obj == null)
                return null!;
            return obj;
        }

        public async Task<byte[]> GetImageByte(string verCode, int gender)
        {
            string _nullfilename = "avatarorimage.jpg";

            try
            {
                var _model = context.App_PictureT.FirstOrDefault(d => d.Verify_Id == verCode);
                if (_model == null)
                {
                    var _nullurl = "D:\\Published\\LiveHrisApp\\wwwroot\\images\\icons";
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
            catch (Exception)
            {
                var _nullurl = "D:\\Published\\LiveHrisApp\\wwwroot\\images\\icons";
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
        }

        public async Task<string> CreateAppImage(App_PictureT model)
        {
            if (model is null) return "NoObject";

            var filePath = Path.Combine(_evs.ContentRootPath, "ApplicantImages", model.Verify_Id + "_" + model.LastName);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            App_PictureT _Model = new()
            {
                Img_Filename = model.Img_Filename,
                Img_Contenttype = model.Img_Contenttype,
                Img_URL = filePath,
                LastName = model.LastName,
                Img_Data = null,
                Img_Date = DateTime.Now,
                Verify_Id = model.Verify_Id,
            };

            context.App_PictureT.Add(_Model);
            await context.SaveChangesAsync();

            return "Success";
        }

        public async Task<App_PictureT> UpdateAppImage(App_PictureT model)
        {
            var filePath = Path.Combine(_evs.ContentRootPath, "ApplicantImages", model.Verify_Id + "_" + model.LastName);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            var obj = await context.App_PictureT.FirstOrDefaultAsync(e => e.Verify_Id == model.Verify_Id);

            obj!.Img_Filename = model.Img_Filename;
            obj!.Img_URL = model.Img_URL;
            obj!.Img_Contenttype = model.Img_Contenttype;
            obj!.Img_Data = null;

            await context.SaveChangesAsync();

            var returnobj = await context.App_PictureT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        #endregion IMAGE

        //====================================================================================================================================================================

        #region APP PDFS

        public async Task<string> CreateAppDocument(App_DocumentT model)
        {
            if (model is null) return "NoObject";

            var filePath = Path.Combine(_evs.ContentRootPath, "ApplicantDocuments", model.Verify_Id + "_" + model.LastName);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                //await model.Att_ImgData.CopyToAsync(memoryStream);
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            App_DocumentT _Model = new()
            {
                Img_Filename = model.Img_Filename,
                Img_Contenttype = model.Img_Contenttype,
                Img_URL = filePath,
                LastName = model.LastName,
                Img_Data = null,
                Verify_Id = model.Verify_Id,
            };

            context.App_DocumentT.Add(_Model);
            await context.SaveChangesAsync();

            return "Success";
        }

        public async Task<List<App_DocumentT>> GetAllDocuments(string verifyid) => await context.App_DocumentT.Where(e => e.Verify_Id.Equals(verifyid)).OrderBy(e => e.Img_Filename).ToListAsync();

        public async Task<byte[]> GetDocumentByte(string verCode, string filename)
        {
            try
            {
                var _model = context.App_DocumentT.FirstOrDefault(d => d.Verify_Id == verCode && d.Img_Filename == filename);
                if (_model == null)
                {
                    return null!;
                }
                var _path = Path.Combine(_evs.ContentRootPath, _model.Img_URL, _model.Img_Filename);

                var _memory = new MemoryStream();
                using (var _stream = new FileStream(_path, FileMode.Open))
                {
                    await _stream.CopyToAsync(_memory);
                }
                _memory.Position = 0;
                return _memory.ToArray();
            }
            catch (Exception)
            {
                return null!;
            }
        }

        public async Task<int> IsDocuFileNameExist(string verCode, string fileName)
        {
            var masterlist = await context.App_DocumentT.Where(e => e.Verify_Id.Equals(verCode) && e.Img_Filename.ToLower() == fileName.ToLower()).ToListAsync();
            return masterlist.Count;
        }

        #endregion APP PDFS

        //====================================================================================================================================================================

        #region SIBLING

        public async Task CreateSibling(App_SiblingT model)
        {
            context.App_SiblingT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<App_SiblingT> DeleteSibling(int id)
        {
            var obj = await context.App_SiblingT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.App_SiblingT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<App_SiblingT>> GetSiblingByApp(string verid) => await context.App_SiblingT.Where(e => e.App_VerifyId == verid).ToListAsync();

        #endregion SIBLING

        //====================================================================================================================================================================

        #region CHILDREN

        public async Task CreateChildren(App_ChildrenT model)
        {
            context.App_ChildrenT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<App_ChildrenT> DeleteChildren(int id)
        {
            var obj = await context.App_ChildrenT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.App_ChildrenT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<App_ChildrenT>> GetChildrenByApp(string verid) => await context.App_ChildrenT.Where(e => e.App_VerifyId == verid).ToListAsync();

        #endregion CHILDREN
    }
}