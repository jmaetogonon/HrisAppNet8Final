using AspNetCore.Reporting;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Text;

namespace HrisAppNet8.Controllers.AssetMonitoringC
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetReportController : ControllerBase
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly DataContext context;
        private readonly IMainAsset irepo;

        public AssetReportController(IWebHostEnvironment webHostEnvironment, DataContext _context, IMainAsset irepo)
        {
            this._webHostEnvironment = webHostEnvironment;
            this.context = _context;
            this.irepo = irepo;
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }


        [HttpGet("GetReport")]
        public async Task<ActionResult<string>> GetReport([FromQuery]int id)
        {
            try
            {
                var assetmaster = await context.AssetMasterT
                   .Include(e => e.AssetStatus)
                   .Include(e => e.Category)
                   .Include(e => e.SubCategory)
                   .Include(e => e.Type)
                   .Include(e => e.Employee)
                   .Include(e => e.Employee!.Division)
                   .Include(e => e.Employee!.Department)
                   .Include(e => e.Area)
                   .Include(e => e.CreatedBy)
                   .FirstOrDefaultAsync(e => e.Id == id);


                string _mineType = "";
                int _extension = 1;
                var _path = $"{this._webHostEnvironment.WebRootPath}\\Reports\\AssetFinalReport.rdlc";
                Dictionary<string, string> _parameters = new Dictionary<string, string>();
                //_parameters.Add("ReportHeader", "Blazor RDLS Report");

                LocalReport _localReport = new LocalReport(_path);
                _localReport.AddDataSource("ds_AssetMaster", CreateDataTableMainAss(assetmaster!));
                var _result = _localReport.Execute(RenderType.Pdf, _extension, _parameters, _mineType);

                return File(_result.MainStream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Ok(ex.Message);
            }

        }


        public DataTable CreateDataTableMainAss(AssetMasterT mainAsset)
        {
            DataTable dt = new();
            DataRow myDataRow;

            dt.Columns.Add("AssetCode");
            dt.Columns.Add("Name");
            dt.Columns.Add("Brand");
            dt.Columns.Add("Model");
            dt.Columns.Add("Description");
            dt.Columns.Add("Type");
            dt.Columns.Add("Category");
            dt.Columns.Add("SubCategory");
            dt.Columns.Add("Area");
            dt.Columns.Add("Quantity");
            dt.Columns.Add("Serial");
            dt.Columns.Add("DeviceID");
            dt.Columns.Add("ProductID");
            dt.Columns.Add("Processor");
            dt.Columns.Add("RAM");
            dt.Columns.Add("Storage");
            dt.Columns.Add("StorageType");
            dt.Columns.Add("MacAddress");
            dt.Columns.Add("PurchaseDate");
            dt.Columns.Add("PurchaseAmount");
            dt.Columns.Add("EUF");
            dt.Columns.Add("Employee");
            dt.Columns.Add("EmpDivDep");
            dt.Columns.Add("AssignedDateReleased");
            dt.Columns.Add("AssetStatus");
            dt.Columns.Add("UsernameAdmin");
            dt.Columns.Add("PasswordAdmin");
            dt.Columns.Add("ClientIP");

            myDataRow = dt.NewRow();
            myDataRow["AssetCode"] = mainAsset.AssetCode;
            myDataRow["Name"] = mainAsset.Name;
            myDataRow["Brand"] = mainAsset.Brand;
            myDataRow["Model"] = mainAsset.Model;
            myDataRow["Description"] = mainAsset.Description;
            myDataRow["Type"] = mainAsset.Type?.AType_Name;
            myDataRow["Category"] = mainAsset.Category?.ACat_Name;
            myDataRow["SubCategory"] = mainAsset.SubCategory?.ASubCat_Name;
            myDataRow["Area"] = mainAsset.Area?.Name;
            myDataRow["Quantity"] = mainAsset.Quantity;
            myDataRow["Serial"] = mainAsset.Serial;
            myDataRow["DeviceID"] = mainAsset.DeviceID;
            myDataRow["ProductID"] = mainAsset.ProductID;
            myDataRow["Processor"] = mainAsset.Processor;
            myDataRow["RAM"] = mainAsset.RAM;
            myDataRow["Storage"] = mainAsset.Storage;
            myDataRow["StorageType"] = mainAsset.StorageType;
            myDataRow["MacAddress"] = mainAsset.MacAddress;
            myDataRow["PurchaseDate"] = mainAsset.PurchaseDate?.ToString("MMM dd yyyy");
            myDataRow["PurchaseAmount"] = ConvertToDouble(mainAsset.PurchaseAmount).ToString("N2");
            myDataRow["EUF"] = string.IsNullOrEmpty(mainAsset.EUF) ? "0 Month" : mainAsset.EUF + " Months";
            myDataRow["Employee"] = mainAsset.Employee?.FirstName + " " + mainAsset.Employee?.LastName;
            myDataRow["EmpDivDep"] = mainAsset.Employee?.Division?.Name + " / " + mainAsset.Employee?.Department?.Name;
            myDataRow["AssignedDateReleased"] = mainAsset.AssignedDateReleased?.ToString("MMM dd yyyy");
            myDataRow["AssetStatus"] = mainAsset.AssetStatus?.Name;
            myDataRow["UsernameAdmin"] = mainAsset.UsernameAdmin;
            myDataRow["PasswordAdmin"] = mainAsset.PasswordAdmin;
            myDataRow["ClientIP"] = mainAsset.ClientIP;

            dt.Rows.Add(myDataRow);
            return dt;
        }


        // Helper method to convert varchar purchase amount to double
        private double ConvertToDouble(string purchaseAmount)
        {
            if (string.IsNullOrEmpty(purchaseAmount))
            {
                // Return 0 if the purchase amount is null or empty
                return 0;
            }

            // Remove commas and parse the string to double
            if (double.TryParse(purchaseAmount.Replace(",", ""), out double result))
            {
                return result;
            }
            else
            {
                return 0;
            }
        }

        [HttpGet("Gettestcount")]
        public async Task<ActionResult<bool>> Gettestcount([FromQuery] int id)
        {
            if(id == 0)
            {
                return Ok(false);
            }
            else
            {
                await GetReport(id);
                return Ok(false);
            }
        }
    }
}
