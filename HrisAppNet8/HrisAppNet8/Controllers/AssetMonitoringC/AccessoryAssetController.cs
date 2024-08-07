using Microsoft.AspNetCore.Mvc;
using ShareLibrary.Models.AssetMonitoringM.Accessory;

namespace HrisAppNet8.Controllers.AssetMonitoringC
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccessoryAssetController(IAccessoryAsset irepo, IWebHostEnvironment evs) : ControllerBase
    {
        private readonly IWebHostEnvironment _evs = evs ?? throw new ArgumentNullException(nameof(evs));
        private readonly IAccessoryAsset irepo = irepo;

        #region ACCESS

        [HttpPost("Create-Obj")]
        public async Task<ActionResult> CreateObj(AssetAccessoryT model)
        {
            await irepo.CreateObj(model);
            return Ok();
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<AssetAccessoryT>> UpdateObj(AssetAccessoryT model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<AssetAccessoryT>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<AssetAccessoryT>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<AssetAccessoryT>> GetSingleObj([FromQuery] int id)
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

        #endregion ACCESS

        #region IMAGES

        [HttpGet("IsFileNameExist")]
        public async Task<ActionResult<int>> IsFileNameExist([FromQuery] string jmcode, [FromQuery] string fileName)
        {
            return await irepo.IsFileNameExist(jmcode, fileName);
        }

        [HttpGet("GetImageProfileModel")]
        public async Task<ActionResult<AssetAccessImageT>> GetImageProfileModel([FromQuery] string jmcode)
        {
            var obj = await irepo.GetImageProfileModel(jmcode);
            return Ok(obj);
        }

        [HttpGet("GetImagesModelByAsset")]
        public async Task<ActionResult<List<AssetAccessImageT>>> GetImagesModelByAsset([FromQuery] string jmcode)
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
        public async Task<ActionResult<string>> CreateAssetImage(AssetAccessImageT model)
        {
            var filePath = Path.Combine(_evs.ContentRootPath, "AssetAccessoryImages", model.JM_Code);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            AssetAccessImageT _Model = new()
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
        public async Task<ActionResult<AssetAccessImageT>> UpdateAssetImage(AssetAccessImageT model)
        {
            var filePath = Path.Combine(_evs.ContentRootPath, "AssetAccessoryImages", model.JM_Code);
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
        public async Task<ActionResult<AssetAccessImageT>> DeleteAssetImage([FromQuery] int id)
        {
            var obj = await irepo.DeleteAssetImage(id);
            return Ok(obj);
        }

        #endregion IMAGES

        #region REMARKS

        [HttpPost("Create-Remark")]
        public async Task<ActionResult> CreateRemark(AccessoryRemarksT model)
        {
            await irepo.CreateRemark(model);
            return Ok();
        }

        [HttpPut("Update-Remark")]
        public async Task<ActionResult<AccessoryRemarksT>> UpdateRemark(AccessoryRemarksT model)
        {
            var obj = await irepo.UpdateRemark(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Remark")]
        public async Task<ActionResult<AccessoryRemarksT>> DeleteRemark([FromQuery] int id)
        {
            var obj = await irepo.DeleteRemark(id);
            return Ok(obj);
        }

        [HttpGet("All-Remark")]
        public async Task<ActionResult<List<AccessoryRemarksT>>> GetAllRemark([FromQuery] string code)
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

        #region HISTORY

        [HttpPost("Create-History")]
        public async Task<ActionResult> CreateHistory(AssetAccessHistoryT model)
        {
            await irepo.CreateHistory(model);
            return Ok();
        }

        [HttpPut("Update-History")]
        public async Task<ActionResult<AssetAccessHistoryT>> UpdateHistory(AssetAccessHistoryT model)
        {
            var obj = await irepo.UpdateHistory(model);
            return Ok(obj);
        }

        [HttpPut("UpdateHistoryDateUnassigned")]
        public async Task<ActionResult<AssetAccessHistoryT>> UpdateHistoryDateUnassigned(AssetAccessHistoryT model)
        {
            var obj = await irepo.UpdateHistoryDateUnassigned(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-History")]
        public async Task<ActionResult<AssetAccessHistoryT>> DeleteHistory([FromQuery] int id)
        {
            var obj = await irepo.DeleteHistory(id);
            return Ok(obj);
        }

        [HttpGet("All-History")]
        public async Task<ActionResult<List<AssetAccessHistoryT>>> GetAllHistory()
        {
            var obj = await irepo.GetAllHistory();
            return Ok(obj);
        }

        [HttpGet("GetHistoryById")]
        public async Task<ActionResult<List<AssetAccessHistoryT>>> GetHistoryById([FromQuery] int id)
        {
            var obj = await irepo.GetHistoryById(id);
            return Ok(obj);
        }

        [HttpGet("GetHistoryByMAINandACCId")]
        public async Task<ActionResult<AssetAccessHistoryT>> GetHistoryByMAINandACCId([FromQuery] int mainid, [FromQuery] int accid)
        {
            var obj = await irepo.GetHistoryByMAINandACCId(mainid, accid);
            return Ok(obj);
        }
        

        [HttpGet("Single-History")]
        public async Task<ActionResult<AssetAccessHistoryT>> GetSingleHistory([FromQuery] int id)
        {
            var obj = await irepo.GetSingleHistory(id);
            return Ok(obj);
        }

        #endregion HISTORY

        #region IMAGES / LOGS

        [HttpGet("IsLogFileNameExist")]
        public async Task<ActionResult<int>> IsLogFileNameExist([FromQuery] string jmcode, [FromQuery] string fileName, [FromQuery] string remark)
        {
            return await irepo.IsLogFileNameExist(jmcode, fileName, remark);
        }

        [HttpGet("GetLogImagesModelByAsset")]
        public async Task<ActionResult<List<AccessImgLogT>>> GetLogImagesModelByAsset([FromQuery] string jmcode)
        {
            var obj = await irepo.GetLogImagesModelByAsset(jmcode);
            return Ok(obj);
        }

        [HttpGet("GetLogImageByteByVerId")]
        public async Task<ActionResult<byte[]>> GetLogImageByteByVerId([FromQuery] string jmcode, [FromQuery] string verid)
        {
            var obj = await irepo.GetLogImageByteByVerId(jmcode, verid);
            return Ok(obj);
        }

        [HttpPost("CreateAssetLogImage")]
        public async Task<ActionResult<string>> CreateAssetLogImage(AccessImgLogT model)
        {
            var filePath = Path.Combine(_evs.ContentRootPath, "AssetAccessoryLogImages", model.JM_Code, model.FolderTitle);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            AccessImgLogT _Model = new()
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

            var obj = await irepo.CreateAssetLogImage(_Model);
            return Ok(obj);
        }

        #endregion IMAGES / LOGS
    }
}