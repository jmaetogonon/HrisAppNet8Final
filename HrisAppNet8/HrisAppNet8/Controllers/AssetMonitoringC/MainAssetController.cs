using AspNetCore.Reporting;
using Microsoft.AspNetCore.Mvc;
using ShareLibrary.Models.AssetMonitoringM.MainAss;
using System.Data;

namespace HrisAppNet8.Controllers.AssetMonitoringC
{
    [Route("api/[controller]")]
    [ApiController]
    public class MainAssetController(IMainAsset irepo, IWebHostEnvironment evs, DataContext context) : ControllerBase
    {
        private readonly DataContext context = context;
        private readonly IWebHostEnvironment _evs = evs ?? throw new ArgumentNullException(nameof(evs));
        private readonly IMainAsset irepo = irepo;

        #region ACCESS

        [HttpPost("Create-Obj")]
        public async Task<ActionResult> CreateObj(AssetMasterT model)
        {
            await irepo.CreateObj(model);
            return Ok();
        }

        [HttpPut("Update-Obj")]
        public async Task<ActionResult<AssetMasterT>> UpdateObj(AssetMasterT model)
        {
            var obj = await irepo.UpdateObj(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Obj")]
        public async Task<ActionResult<AssetMasterT>> DeleteObj([FromQuery] int id)
        {
            var obj = await irepo.DeleteObj(id);
            return Ok(obj);
        }

        [HttpGet("All-Obj")]
        public async Task<ActionResult<List<AssetMasterT>>> GetAllObj()
        {
            var obj = await irepo.GetAllObj();
            return Ok(obj);
        }

        [HttpGet("GetAssetsByEmployee")]
        public async Task<ActionResult<List<AssetMasterT>>> GetAssetsByEmployee([FromQuery] int empid)
        {
            var obj = await irepo.GetAssetsByEmployee(empid);
            return Ok(obj);
        }

        [HttpGet("Single-Obj")]
        public async Task<ActionResult<AssetMasterT>> GetSingleObj([FromQuery] int id)
        {
            var obj = await irepo.GetSingleObj(id);
            return Ok(obj);
        }

        [HttpGet("GetLastCode")]
        public async Task<ActionResult<int>> GetLastCode([FromQuery] int type, [FromQuery] int cat, [FromQuery] int subcat)
        {
            var obj = await irepo.GetLastCode(type, cat, subcat);
            return Ok(obj);
        }

        [HttpGet("GetNextNavObjId")]
        public async Task<ActionResult<int>> GetNextNavObjId([FromQuery] int currentId)
        {
            var obj = await irepo.GetNextNavObjId(currentId);
            return Ok(obj);
        }

        [HttpGet("GetPreviousNavObjId")]
        public async Task<ActionResult<int>> GetPreviousNavObjId([FromQuery] int currentId)
        {
            var obj = await irepo.GetPreviousNavObjId(currentId);
            return Ok(obj);
        }

        #endregion ACCESS

        //===========================================================================================================================================================================

        #region REMARKS

        [HttpPost("Create-Remark")]
        public async Task<ActionResult> CreateRemark(MainRemarksT model)
        {
            await irepo.CreateRemark(model);
            return Ok();
        }

        [HttpPut("Update-Remark")]
        public async Task<ActionResult<MainRemarksT>> UpdateRemark(MainRemarksT model)
        {
            var obj = await irepo.UpdateRemark(model);
            return Ok(obj);
        }

        [HttpDelete("Delete-Remark")]
        public async Task<ActionResult<MainRemarksT>> DeleteRemark([FromQuery] int id)
        {
            var obj = await irepo.DeleteRemark(id);
            return Ok(obj);
        }

        [HttpGet("All-Remark")]
        public async Task<ActionResult<List<MainRemarksT>>> GetAllRemark([FromQuery] string code)
        {
            var obj = await irepo.GetAllRemark(code);
            return Ok(obj);
        }
        [HttpGet("GetAllRemarkNoFilter")]
        public async Task<ActionResult<List<MainRemarksT>>> GetAllRemarkNoFilter()
        {
            var obj = await irepo.GetAllRemarkNoFilter();
            return Ok(obj);
        }

        [HttpGet("Exist-Remark")]
        public async Task<ActionResult<int>> GetExistRemark([FromQuery] string vercode)
        {
            var obj = await irepo.GetExistRemark(vercode);
            return Ok(obj);
        }

        #endregion REMARKS

        //===========================================================================================================================================================================

        #region HISTORY

        [HttpPost("Create-History")]
        public async Task<ActionResult> CreateHistory(AssetMasterHistoryT model)
        {
            await irepo.CreateHistory(model);
            return Ok();
        }

        [HttpPut("Update-History")]
        public async Task<ActionResult<AssetMasterHistoryT>> UpdateHistory(AssetMasterHistoryT model)
        {
            var obj = await irepo.UpdateHistory(model);
            return Ok(obj);
        }

        [HttpPut("UpdateHistoryDateReturned")]
        public async Task<ActionResult> UpdateHistoryDateReturned([FromQuery] int? empid, [FromQuery] int mainid, [FromQuery] DateTime? released, [FromQuery] DateTime? ended)
        {
            await irepo.UpdateHistoryDateReturned(empid, mainid, released, ended);
            return Ok();
        }

        [HttpDelete("Delete-History")]
        public async Task<ActionResult<AssetMasterHistoryT>> DeleteHistory([FromQuery] int id)
        {
            var obj = await irepo.DeleteHistory(id);
            return Ok(obj);
        }

        [HttpGet("All-History")]
        public async Task<ActionResult<List<AssetMasterHistoryT>>> GetAllHistory()
        {
            var obj = await irepo.GetAllHistory();
            return Ok(obj);
        }

        [HttpGet("GetHistoryById")]
        public async Task<ActionResult<List<AssetMasterHistoryT>>> GetHistoryById([FromQuery] int id)
        {
            var obj = await irepo.GetHistoryById(id);
            return Ok(obj);
        }

        [HttpGet("Single-History")]
        public async Task<ActionResult<AssetMasterHistoryT>> GetSingleHistory([FromQuery] int id)
        {
            var obj = await irepo.GetSingleHistory(id);
            return Ok(obj);
        }

        #endregion HISTORY

        //===========================================================================================================================================================================

        #region IMAGES

        [HttpGet("IsFileNameExist")]
        public async Task<ActionResult<int>> IsFileNameExist([FromQuery] string jmcode, [FromQuery] string fileName)
        {
            return await irepo.IsFileNameExist(jmcode, fileName);
        }

        [HttpGet("GetImageProfileModel")]
        public async Task<ActionResult<AssetImageT>> GetImageProfileModel([FromQuery] string jmcode)
        {
            var obj = await irepo.GetImageProfileModel(jmcode);
            return Ok(obj);
        }

        [HttpGet("GetImagesModelByAsset")]
        public async Task<ActionResult<List<AssetImageT>>> GetImagesModelByAsset([FromQuery] string jmcode)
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
        public async Task<ActionResult<string>> CreateAssetImage(AssetImageT model)
        {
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

            var obj = await irepo.CreateAssetImage(_Model);
            return Ok(obj);
        }

        [HttpPut("UpdateAssetImage")]
        public async Task<ActionResult<AssetImageT>> UpdateAssetImage(AssetImageT model)
        {
            var filePath = Path.Combine(_evs.ContentRootPath, "AssetImages", model.JM_Code);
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
        public async Task<ActionResult<AssetImageT>> DeleteAssetImage([FromQuery] int id)
        {
            var obj = await irepo.DeleteAssetImage(id);
            return Ok(obj);
        }

        #endregion IMAGES

        //===========================================================================================================================================================================

        #region IMAGES / LOGS

        [HttpGet("IsLogFileNameExist")]
        public async Task<ActionResult<int>> IsLogFileNameExist([FromQuery] string jmcode, [FromQuery] string fileName, [FromQuery] string remark)
        {
            return await irepo.IsLogFileNameExist(jmcode, fileName, remark);
        }

        [HttpGet("GetLogImagesModelByAsset")]
        public async Task<ActionResult<List<MainAssetImgLogT>>> GetLogImagesModelByAsset([FromQuery] string jmcode)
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
        public async Task<ActionResult<string>> CreateAssetLogImage(MainAssetImgLogT model)
        {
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

            var obj = await irepo.CreateAssetLogImage(_Model);
            return Ok(obj);
        }

        #endregion IMAGES / LOGS

        //===========================================================================================================================================================================

        #region LAST CHECK

        [HttpPost("CreateLastCheck")]
        public async Task<ActionResult> CreateLastCheck(AssetLastCheckT model)
        {
            await irepo.CreateLastCheck(model);
            return Ok();
        }

        [HttpGet("GetAllLastCheckByMainId")]
        public async Task<ActionResult<List<AssetLastCheckT>>> GetAllLastCheckByMainId([FromQuery] int id)
        {
            var obj = await irepo.GetAllLastCheckByMainId(id);
            return Ok(obj);
        }

        #endregion LAST CHECK

        //===========================================================================================================================================================================

        #region MyACCESSORIES

        [HttpGet("GetAllMainAccessById")]
        public async Task<ActionResult<List<MainAssetAccessoriesT>>> GetAllMainAccessById([FromQuery] int id)
        {
            var obj = await irepo.GetAllMainAccessById(id);
            return Ok(obj);
        }

        [HttpPost("CreateMainAccess")]
        public async Task<ActionResult> CreateMainAccess(MainAssetAccessoriesT model)
        {
            await irepo.CreateMainAccess(model);
            return Ok();
        }

        [HttpDelete("DeleteMainAccess")]
        public async Task<ActionResult> DeleteMainAccess([FromQuery] int mainid, [FromQuery] int objid)
        {
            await irepo.DeleteMainAccess(mainid, objid);
            return Ok();
        }

        #endregion MyACCESSORIES

        //===========================================================================================================================================================================

        #region MyLICENSES

        [HttpGet("GetAllMainLicenseById")]
        public async Task<ActionResult<List<MainAssetLicensesT>>> GetAllMainLicenseById([FromQuery] int id)
        {
            var obj = await irepo.GetAllMainLicenseById(id);
            return Ok(obj);
        }

        [HttpPost("CreateMainLicense")]
        public async Task<ActionResult> CreateMainLicense(MainAssetLicensesT model)
        {
            await irepo.CreateMainLicense(model);
            return Ok();
        }

        [HttpDelete("DeleteMainLicense")]
        public async Task<ActionResult> DeleteMainLicense([FromQuery] int mainid, [FromQuery] int objid)
        {
            await irepo.DeleteMainLicense(mainid, objid);
            return Ok();
        }

        #endregion MyLICENSES

        //===========================================================================================================================================================================

        #region REPORT

        [HttpGet("GenerateAssetReport")]
        public async Task<ActionResult<byte[]>> GenerateAssetReport([FromQuery] int id)
        {
            var obj = await irepo.GenerateAssetReport(id);
            return obj;
        }

        #endregion REPORT
    }
}