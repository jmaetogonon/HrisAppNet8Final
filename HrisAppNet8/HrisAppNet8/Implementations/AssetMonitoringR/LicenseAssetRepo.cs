using ShareLibrary.Models.AssetMonitoringM.License;

namespace HrisAppNet8.Implementations.AssetMonitoringR
{
    public class LicenseAssetRepo(DataContext context, IWebHostEnvironment evs) : ILicenseAsset
    {
        private readonly DataContext context = context;
        private readonly IWebHostEnvironment _evs = evs ?? throw new ArgumentNullException(nameof(evs));

        #region LICENSE

        public async Task CreateObj(AssetLicenseT model)
        {
            context.AssetLicenseT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<AssetLicenseT> DeleteObj(int id)
        {
            var obj = await context.AssetLicenseT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.AssetLicenseT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<AssetLicenseT>> GetAllObj() => await context.AssetLicenseT
                .Include(e => e.AssetStatus)
                .Include(e => e.Category)
                .Include(e => e.SubCategory)
                .Include(e => e.SubCategory2)
                .Include(e => e.Type)
                .Include(e => e.MainAsset)
                .Include(e => e.MainAsset!.Employee)
                .Include(e => e.CreatedBy)
                .OrderByDescending(x => x.DateCreated)
            .ToListAsync();
        public async Task<List<AssetLicenseT>> GetAssetsByEmployee(int empid) => await context.AssetLicenseT
                .Include(e => e.AssetStatus)
                .Include(e => e.Category)
                .Include(e => e.SubCategory)
                .Include(e => e.SubCategory2)
                .Include(e => e.Type)
                .Include(e => e.MainAsset)
                .Include(e => e.MainAsset!.Employee)
                .Include(e => e.CreatedBy)
                .Where(e => e.MainAsset!.EmployeeId == empid)
                .OrderByDescending(x => x.DateCreated)
            .ToListAsync();

        public async Task<AssetLicenseT> GetSingleObj(int id)
        {
            var obj = await context.AssetLicenseT
                .Include(e => e.AssetStatus)
                .Include(e => e.Category)
                .Include(e => e.SubCategory)
                .Include(e => e.SubCategory2)
                .Include(e => e.Type)
                .Include(e => e.MainAsset)
                .Include(e => e.MainAsset!.Employee)
                .Include(e => e.CreatedBy)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<AssetLicenseT> UpdateObj(AssetLicenseT model)
        {
            var obj = await context.AssetLicenseT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.AssetCode = model.AssetCode;
            obj.Name = model.Name;
            obj.Brand = model.Brand;
            obj.Model = model.Model;
            obj.TypeId = model.TypeId;
            obj.CategoryId = model.CategoryId;
            obj.SubCategoryId = model.SubCategoryId;
            obj.SubCategory2Id = model.SubCategory2Id;
            obj.Description = model.Description;
            obj.Quantity = model.Quantity;
            obj.Barcode = model.Barcode;
            obj.Serial = model.Serial;
            obj.PurchaseDate = model.PurchaseDate;
            obj.PurchaseAmount = model.PurchaseAmount;
            obj.AssetStatusId = model.AssetStatusId;
            obj.Remarks = model.Remarks;
            obj.InUseStatusDate = model.InUseStatusDate;
            obj.StatusDate = model.StatusDate;
            obj.LastCheckDate = model.LastCheckDate;
            obj.EUF = model.EUF;

            obj.MainAssetId = model.MainAssetId;
            obj.MainAssetDateUpdated = model.MainAssetDateUpdated;

            await context.SaveChangesAsync();
            var returnobj = await context.AssetLicenseT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<int> GetLastCode(int cat, int subcat)
        {
            var fromquery = $"{cat}-{subcat}";
            var filtered = await context.AssetLicenseT.Where(e => e.CategoryId == cat && e.SubCategoryId == subcat).ToListAsync();
            var lastItem = filtered.OrderByDescending(e => e.Id).FirstOrDefault();

            if (lastItem != null)
            {
                string code = lastItem.JMCode;

                string splitcode = code.Split("-")[2];
                return Convert.ToInt32(splitcode);
            }
            return 0;
        }

        #endregion LICENSE

        #region IMAGES

        public async Task<int> IsFileNameExist(string jmcode, string fileName)
        {
            var masterlist = await context.AssLicenseImageT.Where(e => e.JM_Code.Equals(jmcode) && e.Img_Filename.ToLower() == fileName.ToLower()).ToListAsync();
            return masterlist.Count;
        }

        public async Task<AssLicenseImageT> GetImageProfileModel(string jmcode)
        {
            var obj = await context.AssLicenseImageT.FirstOrDefaultAsync(e => e.AssetCode == jmcode && e.Remarks == "First image uploaded.");
            if (obj == null)
                return null!;
            return obj;
        }

        public async Task<List<AssLicenseImageT>> GetImagesModelByAsset(string jmcode) => await context.AssLicenseImageT.Where(e => e.AssetCode == jmcode).OrderByDescending(e => e.Img_Date).ToListAsync();

        public async Task<byte[]> GetImageByte(string jmcode)
        {
            var _model = context.AssLicenseImageT.FirstOrDefault(d => d.JM_Code == jmcode);
            if (_model == null)
            {
                //var _nullurl = "C:\\Users\\jmabasa\\source\\repos\\01 Mae Main Projects\\HrisAppNet8\\HrisAppNet8\\HrisAppNet8\\wwwroot\\images\\icons";
                var _nullurl = "D:\\Published\\LiveHrisApp\\wwwroot\\images\\icons";
                string _nullfilename = "asset-holder.jpg";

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

        public async Task<byte[]> GetImageProfileByte(string jmcode)
        {
            var _model = context.AssLicenseImageT.FirstOrDefault(d => d.JM_Code == jmcode && d.Remarks.Equals("First image uploaded."));
            if (_model == null)
            {
                var _model2 = context.AssLicenseImageT.FirstOrDefault(d => d.JM_Code == jmcode);
                if (_model2 == null)
                {
                    //var _nullurl = "C:\\Users\\jmabasa\\source\\repos\\01 Mae Main Projects\\HrisAppNet8\\HrisAppNet8\\HrisAppNet8\\wwwroot\\images\\icons";
                    var _nullurl = "D:\\Published\\LiveHrisApp\\wwwroot\\images\\icons";
                    string _nullfilename = "asset-holder.jpg";

                    var _nullpath = Path.Combine(_evs.ContentRootPath, _nullurl, _nullfilename);

                    var _nullmemory = new MemoryStream();
                    using (var _stream = new FileStream(_nullpath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        await _stream.CopyToAsync(_nullmemory);
                    }
                    _nullmemory.Position = 0;
                    return _nullmemory.ToArray();
                }

                var _path2 = Path.Combine(_evs.ContentRootPath, _model2.Img_URL, _model2.Img_Filename);

                var _memory2 = new MemoryStream();
                using (var _stream = new FileStream(_path2, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    await _stream.CopyToAsync(_memory2);
                }
                _memory2.Position = 0;
                return _memory2.ToArray();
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

        public async Task<byte[]> GetImageByteByFilename(string jmcode, string filename)
        {
            var _model = context.AssLicenseImageT.FirstOrDefault(d => d.JM_Code == jmcode && d.Img_Filename == filename);
            if (_model == null)
            {
                //var _nullurl = "C:\\Users\\jmabasa\\source\\repos\\01 Mae Main Projects\\HrisAppNet8\\HrisAppNet8\\HrisAppNet8\\wwwroot\\images\\icons";
                var _nullurl = "D:\\Published\\LiveHrisApp\\wwwroot\\images\\icons";
                string _nullfilename = "asset-holder.jpg";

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

        public async Task<string> CreateAssetImage(AssLicenseImageT model)
        {
            if (model is null) return "NoObject";

            var filePath = Path.Combine(_evs.ContentRootPath, "AssetLicenseImages", model.JM_Code);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            AssLicenseImageT _Model = new()
            {
                AssetCode = model.AssetCode,
                Img_Filename = model.Img_Filename,
                Img_Contenttype = model.Img_Contenttype,
                Img_URL = filePath,
                CategoryId = model.CategoryId,
                SubCategoryId = model.SubCategoryId,
                Img_Data = null,
                Img_Date = DateTime.Now,
                JM_Code = model.JM_Code,
                Remarks = model.Remarks,
            };

            context.AssLicenseImageT.Add(_Model);
            await context.SaveChangesAsync();

            return "Success";
        }

        public async Task<AssLicenseImageT> UpdateAssetImage(AssLicenseImageT model)
        {
            var filePath = Path.Combine(_evs.ContentRootPath, "AssetLicenseImages", model.JM_Code);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            var obj = await context.AssLicenseImageT.FirstOrDefaultAsync(e => e.AssetCode == model.AssetCode && e.Remarks == model.Remarks);

            obj!.Img_Filename = model.Img_Filename;
            obj!.Img_URL = model.Img_URL;
            obj!.Img_Contenttype = model.Img_Contenttype;
            obj!.Img_Data = null;

            await context.SaveChangesAsync();

            var returnobj = await context.AssLicenseImageT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<AssLicenseImageT> DeleteAssetImage(int id)
        {
            var obj = await context.AssLicenseImageT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.AssLicenseImageT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        #endregion IMAGES

        #region REMARKS

        public async Task CreateRemark(AssetLicenseRemarksT model)
        {
            context.AssetLicenseRemarksT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<AssetLicenseRemarksT> DeleteRemark(int id)
        {
            var obj = await context.AssetLicenseRemarksT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.AssetLicenseRemarksT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<AssetLicenseRemarksT>> GetAllRemark(string code) => await context.AssetLicenseRemarksT.Where(x => x.LicenseAssetCode.Equals(code))
            .ToListAsync();

        public async Task<AssetLicenseRemarksT> UpdateRemark(AssetLicenseRemarksT model)
        {
            var obj = await context.AssetLicenseRemarksT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Remark = model.Remark;

            await context.SaveChangesAsync();
            var returnobj = await context.AssetLicenseRemarksT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<int> GetExistRemark(string vercode)
        {
            var obj = await context.AssetLicenseRemarksT.Where(x => x.VerifyId == vercode).ToListAsync();
            if (obj is null) return 0;
            return obj.Count;
        }

        #endregion REMARKS

        #region HISTORY

        public async Task CreateHistory(AssetLicenseHistoryT model)
        {
            context.AssetLicenseHistoryT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<AssetLicenseHistoryT> DeleteHistory(int id)
        {
            var obj = await context.AssetLicenseHistoryT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.AssetLicenseHistoryT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<AssetLicenseHistoryT>> GetAllHistory() => await context.AssetLicenseHistoryT
                .Include(e => e.MainAsset)
                .Include(e => e.AssetLicense)
                .Include(e => e.Employee)
                .OrderByDescending(e => e.AssignedDateMainAss)
            .ToListAsync();

        public async Task<List<AssetLicenseHistoryT>> GetHistoryById(int id) => await context.AssetLicenseHistoryT
                .Include(e => e.MainAsset)
                .Include(e => e.AssetLicense)
                .Include(e => e.Employee)
                .Where(e => e.AssetLicenseId == id && e.UnassignedDateMainAss != null)
                .OrderByDescending(e => e.AssignedDateMainAss)
                .ToListAsync();

        public async Task<AssetLicenseHistoryT> GetHistoryByMAINandACCId(int mainid, int accid)
        {
            var obj = await context.AssetLicenseHistoryT
                .FirstOrDefaultAsync(e => e.AssetLicenseId == accid && e.MainAssetId == mainid);
            if (obj == null)
                return null!;

            return obj;
        }

        public async Task<AssetLicenseHistoryT> GetSingleHistory(int id)
        {
            var obj = await context.AssetLicenseHistoryT
                .Include(e => e.MainAsset)
                .Include(e => e.AssetLicense)
                .Include(e => e.Employee)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<AssetLicenseHistoryT> UpdateHistory(AssetLicenseHistoryT model)
        {
            var obj = await context.AssetLicenseHistoryT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.EmployeeId = model.EmployeeId;

            await context.SaveChangesAsync();
            var returnobj = await context.AssetLicenseHistoryT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<AssetLicenseHistoryT> UpdateHistoryDateUnassigned(AssetLicenseHistoryT model)
        {
            var obj = await context.AssetLicenseHistoryT.FirstOrDefaultAsync(x => x.AssetLicenseId == model.AssetLicenseId && x.MainAssetId == model.MainAssetId);
            if (obj is null) return null!;

            obj.UnassignedDateMainAss = model.UnassignedDateMainAss;

            await context.SaveChangesAsync();
            var returnobj = await context.AssetLicenseHistoryT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        #endregion HISTORY
    }
}