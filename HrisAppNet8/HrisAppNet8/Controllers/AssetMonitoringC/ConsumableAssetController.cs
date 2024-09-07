using Microsoft.AspNetCore.Mvc;

namespace HrisAppNet8.Controllers.AssetMonitoringC
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsumableAssetController(IConsumableAsset irepo, IWebHostEnvironment evs) : ControllerBase
    {
        private readonly IWebHostEnvironment _evs = evs ?? throw new ArgumentNullException(nameof(evs));
        private readonly IConsumableAsset irepo = irepo;

        #region CONSUMABLES

        [HttpPost("Create-Obj")]
        public async Task<ActionResult> CreateObj(ConsumablesT model)
        {
            await irepo.CreateObj(model);
            return Ok();
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<ConsumablesT>> UpdateObj(ConsumablesT model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<ConsumablesT>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<ConsumablesT>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<ConsumablesT>> GetSingleObj([FromQuery] int id)
        {
            var obj = await irepo.GetSingleObj(id);
            return Ok(obj);
        }

        [HttpGet("GetLastCode")]
        public async Task<ActionResult<int>> GetLastCode([FromQuery] int cat, [FromQuery] int subcat)
        {
            var obj = await irepo.GetLastCode(cat, subcat);
            return Ok(obj);
        }

        #endregion CONSUMABLES

        #region IMAGES

        [HttpGet("IsFileNameExist")]
        public async Task<ActionResult<int>> IsFileNameExist([FromQuery] string jmcode, [FromQuery] string fileName)
        {
            return await irepo.IsFileNameExist(jmcode, fileName);
        }

        [HttpGet("GetImageProfileModel")]
        public async Task<ActionResult<ConsumableImageT>> GetImageProfileModel([FromQuery] string jmcode)
        {
            var obj = await irepo.GetImageProfileModel(jmcode);
            return Ok(obj);
        }

        [HttpGet("GetImagesModelByAsset")]
        public async Task<ActionResult<List<ConsumableImageT>>> GetImagesModelByAsset([FromQuery] string jmcode)
        {
            var obj = await irepo.GetImagesModelByAsset(jmcode);
            return Ok(obj);
        }

        [HttpGet("GetImageByte")]
        public async Task<ActionResult<byte[]>> GetImageByte([FromQuery] string jmcode)
        {
            var obj = await irepo.GetImageByte(jmcode);
            return Ok(obj);
        }

        [HttpGet("GetImageProfileByte")]
        public async Task<ActionResult<byte[]>> GetImageProfileByte([FromQuery] string jmcode)
        {
            var obj = await irepo.GetImageProfileByte(jmcode);
            return Ok(obj);
        }

        [HttpGet("GetImageByteByFilename")]
        public async Task<ActionResult<byte[]>> GetImageByteByFilename([FromQuery] string jmcode, [FromQuery] string filename)
        {
            var obj = await irepo.GetImageByteByFilename(jmcode, filename);
            return Ok(obj);
        }

        [HttpPost("CreateAssetImage")]
        public async Task<ActionResult<string>> CreateAssetImage(ConsumableImageT model)
        {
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

            var obj = await irepo.CreateAssetImage(_Model);
            return Ok(obj);
        }

        [HttpPut("UpdateAssetImage")]
        public async Task<ActionResult<ConsumableImageT>> UpdateAssetImage(ConsumableImageT model)
        {
            var filePath = Path.Combine(_evs.ContentRootPath, "ConsumabImages", model.JM_Code);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            var obj = await irepo.UpdateAssetImage(model);
            return Ok(obj);
        }

        [HttpDelete("DeleteAssetImage")]
        public async Task<ActionResult<ConsumableImageT>> DeleteAssetImage([FromQuery] int id)
        {
            var obj = await irepo.DeleteAssetImage(id);
            return Ok(obj);
        }

        #endregion IMAGES

        #region REMARKS

        [HttpPost("Create-Remark")]
        public async Task<ActionResult> CreateRemark(ConsumableRemarksT model)
        {
            await irepo.CreateRemark(model);
            return Ok();
        }

        [HttpPut("Update-Remark")]
        public async Task<ActionResult<ConsumableRemarksT>> UpdateRemark(ConsumableRemarksT model)
        {
            var obj = await irepo.UpdateRemark(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Remark")]
        public async Task<ActionResult<ConsumableRemarksT>> DeleteRemark([FromQuery] int id)
        {
            var obj = await irepo.DeleteRemark(id);
            return Ok(obj);
        }

        [HttpGet("All-Remark")]
        public async Task<ActionResult<List<ConsumableRemarksT>>> GetAllRemark([FromQuery] string code)
        {
            var obj = await irepo.GetAllRemark(code);
            return Ok(obj);
        }

        [HttpGet("Exist-Remark")]
        public async Task<ActionResult<int>> GetExistRemark([FromQuery] string vercode)
        {
            var obj = await irepo.GetExistRemark(vercode);
            return Ok(obj);
        }

        #endregion REMARKS

        #region TRANSACTIONS

        [HttpPost("Create-Transaction")]
        public async Task<ActionResult> CreateTransaction(Cons_TransactionT model)
        {
            await irepo.CreateTransaction(model);
            return Ok();
        }

        [HttpPut("Update-Transaction")]
        public async Task<ActionResult<Cons_TransactionT>> UpdateTransaction(Cons_TransactionT model)
        {
            var obj = await irepo.UpdateTransaction(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Transaction")]
        public async Task<ActionResult<Cons_TransactionT>> DeleteTransaction([FromQuery] int id)
        {
            var obj = await irepo.DeleteTransaction(id);
            return Ok(obj);
        }

        [HttpGet("All-Transaction")]
        public async Task<ActionResult<List<Cons_TransactionT>>> GetAllTransaction()
        {
            var obj = await irepo.GetAllTransaction();
            return Ok(obj);
        }

        [HttpGet("GetTransactionById")]
        public async Task<ActionResult<List<Cons_TransactionT>>> GetTransactionById([FromQuery] int id)
        {
            var obj = await irepo.GetTransactionById(id);
            return Ok(obj);
        }

        [HttpGet("Single-Transaction")]
        public async Task<ActionResult<Cons_TransactionT>> GetSingleTransaction([FromQuery] int id)
        {
            var obj = await irepo.GetSingleTransaction(id);
            return Ok(obj);
        }

        [HttpGet("GetLastTransactionCode")]
        public async Task<ActionResult<int>> GetLastTransactionCode()
        {
            var obj = await irepo.GetLastTransactionCode();
            return Ok(obj);
        }

        #endregion TRANSACTIONS

    }
}
