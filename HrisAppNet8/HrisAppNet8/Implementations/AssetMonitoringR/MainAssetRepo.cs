using ShareLibrary.Models.AssetMonitoringM.MainAss;

namespace HrisAppNet8.Implementations.AssetMonitoringR
{
    public class MainAssetRepo(DataContext context, IWebHostEnvironment evs) : IMainAsset
    {
        private readonly DataContext context = context;
        private readonly IWebHostEnvironment _evs = evs ?? throw new ArgumentNullException(nameof(evs));

        #region MAIN ASSET

        public async Task CreateObj(AssetMasterT model)
        {
            context.AssetMasterT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<AssetMasterT> DeleteObj(int id)
        {
            var obj = await context.AssetMasterT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.AssetMasterT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<AssetMasterT>> GetAllObj() => await context.AssetMasterT
                .Include(e => e.AssetStatus)
                .Include(e => e.Category)
                .Include(e => e.SubCategory)
                .Include(e => e.SubCategory2)
                .Include(e => e.Type)
                .Include(e => e.Employee)
                .Include(e => e.Employee!.Division)
                .Include(e => e.Employee!.Department)
                .Include(e => e.Area)
                .Include(e => e.CreatedBy)
                .OrderByDescending(x => x.DateCreated)
                .ToListAsync();

        public async Task<AssetMasterT> GetSingleObj(int id)
        {
            var obj = await context.AssetMasterT
                .Include(e => e.AssetStatus)
                .Include(e => e.Category)
                .Include(e => e.SubCategory)
                .Include(e => e.SubCategory2)
                .Include(e => e.Type)
                .Include(e => e.Employee)
                .Include(e => e.Employee!.Division)
                .Include(e => e.Employee!.Department)
                .Include(e => e.Area)
                .Include(e => e.CreatedBy)
                .OrderByDescending(x => x.DateCreated)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<AssetMasterT> UpdateObj(AssetMasterT model)
        {
            var obj = await context.AssetMasterT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Name = model.Name;
            obj.Brand = model.Brand;
            obj.Model = model.Model;
            obj.Serial = model.Serial;
            obj.DeviceID = model.DeviceID;
            obj.ProductID = model.ProductID;
            obj.ProductID = model.ProductID;
            obj.Processor = model.Processor;
            obj.Description = model.Description;
            obj.RAM = model.RAM;
            obj.Quantity = model.Quantity;
            obj.Barcode = model.Barcode;
            obj.StorageType = model.StorageType;
            obj.Storage = model.Storage;
            obj.MacAddress = model.MacAddress;
            obj.ClientIP = model.ClientIP;
            obj.CategoryId = model.CategoryId;
            obj.SubCategoryId = model.SubCategoryId;
            obj.SubCategory2Id = model.SubCategory2Id;
            obj.TypeId = model.TypeId;
            obj.AreaId = model.AreaId;
            obj.PurchaseDate = model.PurchaseDate;
            obj.PurchaseAmount = model.PurchaseAmount;
            obj.EUF = model.EUF;
            obj.AssetStatusId = model.AssetStatusId;
            obj.UsernameAdmin = model.UsernameAdmin;
            obj.PasswordAdmin = model.PasswordAdmin;
            obj.Asset = model.Asset;
            obj.Remarks = model.Remarks;
            obj.InUseStatusDate = model.InUseStatusDate;

            obj.StatusDate = model.StatusDate;

            obj.EmployeeId = model.EmployeeId;
            obj.AssignedDate = model.AssignedDate;
            obj.AssignedDateReleased = model.AssignedDateReleased;
            obj.AssignedDateToReturn = model.AssignedDateToReturn;
            obj.LastCheckDate = model.LastCheckDate;

            await context.SaveChangesAsync();
            var returnobj = await context.AssetMasterT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<int> GetLastCode(int type, int cat, int subcat)
        {
            var fromquery = $"{cat}-{subcat}";
            var filtered = await context.AssetMasterT.Where(e => e.TypeId == type && e.CategoryId == cat && e.SubCategoryId == subcat).ToListAsync();
            var lastItem = filtered.OrderByDescending(e => e.Id).FirstOrDefault();

            if (lastItem != null)
            {
                string code = lastItem.JMCode;

                string splitcode = code.Split("-")[3];
                return Convert.ToInt32(splitcode);
            }
            return 0;
        }

        public async Task<int> GetNextNavObjId(int currentId)
        {
            var allIds = await context.AssetMasterT.OrderByDescending(e => e.Id).Select(e => e.Id).ToListAsync();

            var currentIndex = allIds.IndexOf(currentId);
            if (currentIndex >= 0 && currentIndex < allIds.Count - 1)
            {
                return allIds[currentIndex + 1];
            }
            return 0;
        }

        public async Task<int> GetPreviousNavObjId(int currentId)
        {
            var allIds = await context.AssetMasterT.OrderByDescending(e => e.Id).Select(e => e.Id).ToListAsync();

            var currentIndex = allIds.IndexOf(currentId);
            if (currentIndex >= 0 && currentIndex < allIds.Count - 1)
            {
                return allIds[currentIndex - 1];
            }
            return 0;
        }

        #endregion MAIN ASSET

        #region REMARKS

        public async Task CreateRemark(MainRemarksT model)
        {
            context.MainRemarksT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<MainRemarksT> DeleteRemark(int id)
        {
            var obj = await context.MainRemarksT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.MainRemarksT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<MainRemarksT>> GetAllRemark(string code) => await context.MainRemarksT.Where(x => x.MainAssetCode.Equals(code))
            .ToListAsync();

        public async Task<MainRemarksT> UpdateRemark(MainRemarksT model)
        {
            var obj = await context.MainRemarksT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Remark = model.Remark;

            await context.SaveChangesAsync();
            var returnobj = await context.MainRemarksT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<int> GetExistRemark(string vercode)
        {
            var obj = await context.MainRemarksT.Where(x => x.VerifyId == vercode).ToListAsync();
            if (obj is null) return 0;
            return obj.Count;
        }

        #endregion REMARKS

        #region HISTORY

        public async Task CreateHistory(AssetMasterHistoryT model)
        {
            context.AssetMasterHistoryT.Add(model);
            await context.SaveChangesAsync();
        }
        
        public async Task UpdateHistoryDateReturned(int? empid, int mainid, DateTime? released, DateTime? ended)
        {
            var obj = await context.AssetMasterHistoryT.FirstOrDefaultAsync(e=>e.EmployeeId == empid && e.MainAssetId == mainid && e.AssignedDateReleased == released);

            if (obj is null) return;

            obj!.EndDate = ended;
            await context.SaveChangesAsync();
        }

        public async Task<AssetMasterHistoryT> DeleteHistory(int id)
        {
            var obj = await context.AssetMasterHistoryT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.AssetMasterHistoryT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<AssetMasterHistoryT>> GetAllHistory() => await context.AssetMasterHistoryT
                .Include(e => e.MainAsset)
                .Include(e => e.Employee)
                .OrderByDescending(e => e.AssignedDateReleased)
            .ToListAsync();

        public async Task<List<AssetMasterHistoryT>> GetHistoryById(int id) => await context.AssetMasterHistoryT
                .Include(e => e.MainAsset)
                .Include(e => e.Employee)
                .Where(e => e.MainAssetId == id && e.AssignedDateReleased != null)
                .OrderByDescending(e => e.EndDate)
                .ToListAsync();

        public async Task<AssetMasterHistoryT> GetSingleHistory(int id)
        {
            var obj = await context.AssetMasterHistoryT
                .Include(e => e.MainAsset)
                .Include(e => e.Employee)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<AssetMasterHistoryT> UpdateHistory(AssetMasterHistoryT model)
        {
            var obj = await context.AssetMasterHistoryT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.EmployeeId = model.EmployeeId;

            await context.SaveChangesAsync();
            var returnobj = await context.AssetMasterHistoryT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        #endregion HISTORY

        #region IMAGES

        public async Task<int> IsFileNameExist(string jmcode, string fileName)
        {
            var masterlist = await context.AssetImageT.Where(e => e.JM_Code.Equals(jmcode) && e.Img_Filename.ToLower() == fileName.ToLower()).ToListAsync();
            return masterlist.Count;
        }

        public async Task<AssetImageT> GetImageProfileModel(string jmcode)
        {
            var obj = await context.AssetImageT.FirstOrDefaultAsync(e => e.AssetCode == jmcode && e.Remarks == "First image uploaded.");
            if (obj == null)
                return null!;
            return obj;
        }

        public async Task<List<AssetImageT>> GetImagesModelByAsset(string jmcode) => await context.AssetImageT.Where(e => e.AssetCode == jmcode).OrderByDescending(e => e.Img_Date).ToListAsync();

        public async Task<byte[]> GetImageByte(string jmcode)
        {
            var _model = context.AssetImageT.FirstOrDefault(d => d.JM_Code == jmcode);
            if (_model == null)
            {
                var _nullurl = "C:\\Users\\jmabasa\\source\\repos\\01 Mae Main Projects\\HrisAppNet8\\HrisAppNet8\\HrisAppNet8\\wwwroot\\images\\icons";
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
            var _model = context.AssetImageT.FirstOrDefault(d => d.JM_Code == jmcode && d.Remarks.Equals("First image uploaded."));
            if (_model == null)
            {
                var _model2 = context.AssetImageT.FirstOrDefault(d => d.JM_Code == jmcode);

                if (_model2 == null)
                {
                    var _nullurl = "C:\\Users\\jmabasa\\source\\repos\\01 Mae Main Projects\\HrisAppNet8\\HrisAppNet8\\HrisAppNet8\\wwwroot\\images\\icons";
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
            var _model = context.AssetImageT.FirstOrDefault(d => d.JM_Code == jmcode && d.Img_Filename == filename);
            if (_model == null)
            {
                var _nullurl = "C:\\Users\\jmabasa\\source\\repos\\01 Mae Main Projects\\HrisAppNet8\\HrisAppNet8\\HrisAppNet8\\wwwroot\\images\\icons";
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

        public async Task<string> CreateAssetImage(AssetImageT model)
        {
            if (model is null) return "NoObject";

            var filePath = Path.Combine(_evs.ContentRootPath, "AssetImages", model.JM_Code);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            AssetImageT _Model = new()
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

            context.AssetImageT.Add(_Model);
            await context.SaveChangesAsync();

            return "Success";
        }

        public async Task<AssetImageT> UpdateAssetImage(AssetImageT model)
        {
            var filePath = Path.Combine(_evs.ContentRootPath, "AssetImages", model.JM_Code);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            var obj = await context.AssetImageT.FirstOrDefaultAsync(e => e.AssetCode == model.AssetCode && e.Remarks == model.Remarks);

            obj!.Img_Filename = model.Img_Filename;
            obj!.Img_URL = model.Img_URL;
            obj!.Img_Contenttype = model.Img_Contenttype;
            obj!.Img_Data = null;

            await context.SaveChangesAsync();

            var returnobj = await context.AssetImageT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<AssetImageT> DeleteAssetImage(int id)
        {
            var obj = await context.AssetImageT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.AssetImageT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        #endregion IMAGES

        #region ASSET IMAGES / LOGS

        public async Task<int> IsLogFileNameExist(string jmcode, string fileName, string remark)
        {
            var masterlist = await context.MainAssetImgLogT.Where(e => e.JM_Code.Equals(jmcode) && e.Img_Filename.ToLower().Equals(fileName.ToLower()) && e.FolderTitle.ToLower().Equals(remark.ToLower())).ToListAsync();
            return masterlist.Count;
        }

        public async Task<List<MainAssetImgLogT>> GetLogImagesModelByAsset(string jmcode) => await context.MainAssetImgLogT.Where(e => e.AssetCode == jmcode).OrderByDescending(e => e.Img_Date).ToListAsync();

        public async Task<byte[]> GetLogImageByteByVerId(string jmcode, string verid)
        {
            var _model = context.MainAssetImgLogT.FirstOrDefault(d => d.JM_Code == jmcode && d.ImgVerifyId == verid);
            if (_model == null)
            {
                var _nullurl = "C:\\Users\\jmabasa\\source\\repos\\01 Mae Main Projects\\HrisAppNet8\\HrisAppNet8\\HrisAppNet8\\wwwroot\\images\\icons";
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

        public async Task<string> CreateAssetLogImage(MainAssetImgLogT model)
        {
            if (model is null) return "NoObject";

            var filePath = Path.Combine(_evs.ContentRootPath, "AssetLogImages", model.JM_Code, model.FolderTitle);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            MainAssetImgLogT _Model = new()
            {
                ImgVerifyId = model.ImgVerifyId,
                AssetCode = model.AssetCode,
                Img_Filename = model.Img_Filename,
                Img_Contenttype = model.Img_Contenttype,
                Img_URL = filePath,
                CategoryId = model.CategoryId,
                SubCategoryId = model.SubCategoryId,
                Img_Data = null,
                Img_Date = DateTime.Now,
                JM_Code = model.JM_Code,
                FolderTitle = model.FolderTitle,
                FolderTitleVerId = model.FolderTitleVerId,
            };

            context.MainAssetImgLogT.Add(_Model);
            await context.SaveChangesAsync();

            return "Success";
        }

        #endregion ASSET IMAGES / LOGS

        #region LAST CHECK

        public async Task CreateLastCheck(AssetLastCheckT model)
        {
            context.AssetLastCheckT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<List<AssetLastCheckT>> GetAllLastCheckByMainId(int id) => await context.AssetLastCheckT
                .Include(e => e.MainAsset)
                .OrderByDescending(x => x.LastCheckDate)
                .ToListAsync();

        #endregion LAST CHECK

        #region MyACCESSORIES

        public async Task<List<MainAssetAccessoriesT>> GetAllMainAccessById(int id) => await context.MainAssetAccessoriesT
                .Include(e => e.AssetMaster)
                .Include(e => e.AssetAccessory).Where(e => e.AssetMasterId == id).ToListAsync();

        public async Task CreateMainAccess(MainAssetAccessoriesT model)
        {
            context.MainAssetAccessoriesT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task DeleteMainAccess(int mainid, int objid)
        {
            var obj = await context.MainAssetAccessoriesT.FirstOrDefaultAsync(x => x.AssetMasterId == mainid && x.AssetAccessoryId == objid);
            if (obj is null) return;

            context.MainAssetAccessoriesT.Remove(obj);
            await context.SaveChangesAsync();
        }

        #endregion MyACCESSORIES

        #region MyLICENSES

        public async Task<List<MainAssetLicensesT>> GetAllMainLicenseById(int id) => await context.MainAssetLicensesT
            .Include(e => e.AssetMaster)
            .Include(e => e.AssetLicense).Where(e => e.AssetMasterId == id).ToListAsync();

        public async Task CreateMainLicense(MainAssetLicensesT model)
        {
            context.MainAssetLicensesT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task DeleteMainLicense(int mainid, int objid)
        {
            var obj = await context.MainAssetLicensesT.FirstOrDefaultAsync(x => x.AssetMasterId == mainid && x.AssetLicenseId == objid);
            if (obj is null) return;

            context.MainAssetLicensesT.Remove(obj);
            await context.SaveChangesAsync();
        }
    }

    #endregion MyLICENSES
}