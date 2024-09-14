using Microsoft.AspNetCore.Mvc;
using ShareLibrary.Models.AssetMonitoringM.Consumable;

namespace HrisAppNet8.Implementations.AssetMonitoringR
{
    public class ConsumableRepo(DataContext context, IWebHostEnvironment evs) : IConsumableAsset

    {
        private readonly DataContext context = context;
        private readonly IWebHostEnvironment _evs = evs ?? throw new ArgumentNullException(nameof(evs));

        #region CONSUMABLES

        public async Task CreateObj(ConsumablesT model)
        {
            context.ConsumablesT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<ConsumablesT> DeleteObj(int id)
        {
            var obj = await context.ConsumablesT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.ConsumablesT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<ConsumablesT>> GetAllObj() => await context.ConsumablesT
                .Include(e => e.Category)
                .Include(e => e.SubCategory)
                .Include(e => e.SubCategory2)
                .Include(e => e.Type)
                .Include(e => e.Area)
                .Include(e => e.UOM)
                .Include(e => e.CreatedBy)
                .OrderByDescending(x => x.DateCreated)
            .ToListAsync();

        public async Task<ConsumablesT> GetSingleObj(int id)
        {
            var obj = await context.ConsumablesT
                .Include(e => e.Category)
                .Include(e => e.SubCategory)
                .Include(e => e.SubCategory2)
                .Include(e => e.Type)
                .Include(e => e.Area)
                .Include(e => e.UOM)
                .Include(e => e.CreatedBy)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<ConsumablesT> UpdateObj(ConsumablesT model)
        {
            var obj = await context.ConsumablesT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Quantity = model.Quantity;
            obj.Cons_Name = model.Cons_Name;
            obj.Cons_Desc = model.Cons_Desc;
            obj.CategoryId = model.CategoryId;
            obj.SubCategoryId = model.SubCategoryId;
            obj.SubCategory2Id = model.SubCategory2Id;
            obj.TypeId = model.TypeId;
            obj.AreaId = model.AreaId;
            obj.PurchaseDate = model.PurchaseDate;
            obj.TotalPurchaseAmount = model.TotalPurchaseAmount;
            obj.PricePerUOM = model.PricePerUOM;
            obj.UOMId = model.UOMId;
            obj.ProductID = model.ProductID;

            await context.SaveChangesAsync();
            var returnobj = await context.ConsumablesT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<int> GetLastCode(int cat, int subcat)
        {
            var filtered = await context.ConsumablesT.Where(e => e.CategoryId == cat && e.SubCategoryId == subcat).ToListAsync();
            var lastItem = filtered.OrderByDescending(e => e.Id).FirstOrDefault();

            if (lastItem != null)
            {
                string code = lastItem.JMCode;

                string splitcode = code.Split("-")[3];
                return Convert.ToInt32(splitcode);
            }
            return 0;
        }

        #endregion CONSUMABLES

        #region IMAGES

        public async Task<int> IsFileNameExist(string jmcode, string fileName)
        {
            var masterlist = await context.ConsumableImageT.Where(e => e.JM_Code.Equals(jmcode) && e.Img_Filename.ToLower() == fileName.ToLower()).ToListAsync();
            return masterlist.Count;
        }

        public async Task<ConsumableImageT> GetImageProfileModel(string jmcode)
        {
            var obj = await context.ConsumableImageT.FirstOrDefaultAsync(e => e.AssetCode == jmcode && e.Remarks == "First image uploaded.");
            if (obj == null)
                return null!;
            return obj;
        }

        public async Task<List<ConsumableImageT>> GetImagesModelByAsset(string jmcode) => await context.ConsumableImageT.Where(e => e.AssetCode == jmcode).OrderByDescending(e => e.Img_Date).ToListAsync();

        public async Task<byte[]> GetImageByte(string jmcode)
        {
            var _model = context.ConsumableImageT.FirstOrDefault(d => d.JM_Code == jmcode);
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
            var _model = context.ConsumableImageT.FirstOrDefault(d => d.JM_Code == jmcode && d.Remarks.Equals("First image uploaded."));
            if (_model == null)
            {
                var _model2 = context.ConsumableImageT.FirstOrDefault(d => d.JM_Code == jmcode);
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
            var _model = context.ConsumableImageT.FirstOrDefault(d => d.JM_Code == jmcode && d.Img_Filename == filename);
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

        public async Task<string> CreateAssetImage(ConsumableImageT model)
        {
            if (model is null) return "NoObject";

            var filePath = Path.Combine(_evs.ContentRootPath, "ConsumabImages", model.JM_Code);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            ConsumableImageT _Model = new()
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

            context.ConsumableImageT.Add(_Model);
            await context.SaveChangesAsync();

            return "Success";
        }

        public async Task<ConsumableImageT> UpdateAssetImage(ConsumableImageT model)
        {
            var filePath = Path.Combine(_evs.ContentRootPath, "ConsumabImages", model.JM_Code);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            var obj = await context.ConsumableImageT.FirstOrDefaultAsync(e => e.AssetCode == model.AssetCode && e.Remarks == model.Remarks);

            obj!.Img_Filename = model.Img_Filename;
            obj!.Img_URL = model.Img_URL;
            obj!.Img_Contenttype = model.Img_Contenttype;
            obj!.Img_Data = null;

            await context.SaveChangesAsync();

            var returnobj = await context.ConsumableImageT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<ConsumableImageT> DeleteAssetImage(int id)
        {
            var obj = await context.ConsumableImageT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.ConsumableImageT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        #endregion IMAGES

        #region REMARKS

        public async Task CreateRemark(ConsumableRemarksT model)
        {
            context.ConsumableRemarksT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<ConsumableRemarksT> DeleteRemark(int id)
        {
            var obj = await context.ConsumableRemarksT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.ConsumableRemarksT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<ConsumableRemarksT>> GetAllRemark(string code) => await context.ConsumableRemarksT.Where(x => x.ConsumableCode.Equals(code))
            .ToListAsync();

        public async Task<ConsumableRemarksT> UpdateRemark(ConsumableRemarksT model)
        {
            var obj = await context.ConsumableRemarksT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Remark = model.Remark;

            await context.SaveChangesAsync();
            var returnobj = await context.ConsumableRemarksT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<int> GetExistRemark(string vercode)
        {
            var obj = await context.ConsumableRemarksT.Where(x => x.VerifyId == vercode).ToListAsync();
            if (obj is null) return 0;
            return obj.Count;
        }

        #endregion REMARKS

        #region TRANSACTION

        public async Task CreateTransaction(Cons_TransactionT model)
        {
            context.Cons_TransactionT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Cons_TransactionT> DeleteTransaction(int id)
        {
            var obj = await context.Cons_TransactionT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.Cons_TransactionT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<Cons_TransactionT>> GetAllTransaction() => await context.Cons_TransactionT
                .Include(e => e.Consumable)
                .Include(e => e.Consumable!.UOM)
                .Include(e => e.Employee)
                .Include(e => e.Department)
                .Include(e => e.Vendor)
                .Include(e => e.CreatedBy)
                .OrderByDescending(e => e.CreatedOn)
            .ToListAsync();

        public async Task<List<Cons_TransactionT>> GetTransactionById(int id) => await context.Cons_TransactionT
                .Include(e => e.Consumable)
                .Include(e => e.Consumable!.UOM)
                .Include(e => e.Employee)
                .Include(e => e.Department)
                .Include(e => e.Vendor)
                .Include(e => e.CreatedBy)
                .Where(e => e.ConsumableId == id)
                .OrderByDescending(e => e.CreatedOn)
                .ToListAsync();

        public async Task<Cons_TransactionT> GetSingleTransaction(int id)
        {
            var obj = await context.Cons_TransactionT
                .Include(e => e.Consumable)
                .Include(e => e.Consumable!.UOM)
                .Include(e => e.Employee)
                .Include(e => e.Department)
                .Include(e => e.Vendor)
                .Include(e => e.CreatedBy)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<Cons_TransactionT> UpdateTransaction(Cons_TransactionT model)
        {
            var obj = await context.Cons_TransactionT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.EmployeeId = model.EmployeeId;

            await context.SaveChangesAsync();
            var returnobj = await context.Cons_TransactionT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<List<EmployeeT>> GetTopIssuedEmployees([FromQuery] int consID)
        {
            var topIssuedEmployees = await context.Cons_TransactionT
                .Where(e => e.ConsumableId == consID)
                .GroupBy(t => t.EmployeeId)
                .OrderByDescending(g => g.Count())
                .Take(5)
                .Select(g => g.FirstOrDefault()!.Employee)
                .ToListAsync();

            return topIssuedEmployees!;
        }
        public async Task<int> GetLastTransactionCode()
        {
            var lastItem = await context.Cons_TransactionT.OrderByDescending(e => e.CreatedOn).FirstOrDefaultAsync();

            if (lastItem != null)
            {
                string code = lastItem.Transact_Code;
                string numericPart = code.Substring(3);
                return Convert.ToInt32(numericPart);
            }

            return 0;
        }

        #endregion TRANSACTION
    }
}
