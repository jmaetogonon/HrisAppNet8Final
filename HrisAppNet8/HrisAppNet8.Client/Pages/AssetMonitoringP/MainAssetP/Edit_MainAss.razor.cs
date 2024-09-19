
using HrisAppNet8.Client.Pages.AssetMonitoringP.AccessoryAss;
using HrisAppNet8.Client.Pages.AssetMonitoringP.LicenseAss;
using HrisAppNet8.Client.Pages.AssetMonitoringP.MainAssetP.Panels;
using QRCoder;

namespace HrisAppNet8.Client.Pages.AssetMonitoringP.MainAssetP
{
    public partial class Edit_MainAss : ComponentBase
    {
        [Parameter] public int Id { get; set; }
        private AssetMasterT Obj { get; set; } = new();
        private List<MainRemarksT> AssetRemarks { get; set; } = [];
        private List<AssetMasterHistoryT> AssetHistory { get; set; } = [];
        private List<AssetLastCheckT> AssetLastCheck { get; set; } = [];
        private List<AssetImageT> AssetGalleryImgs { get; set; } = [];
        private List<MainAssetImgLogT> AssetLogsImgs { get; set; } = [];
        private Dictionary<string, MainAssetImgLogT> groupedAssetLogsImgs = [];
        private List<MainAssetImgLogT> SelectedAssetLogsImgs { get; set; } = [];

        private List<MainAssetAccessoriesT> AssetAccessories = [];
        private List<MainAssetLicensesT> AssetLicenses = [];

        private IDialogReference? _dialog;
        private string AssetProfileImg = "";
        private string AssignEmpImg = "";

        protected override async Task OnParametersSetAsync()
        {
            TblCons.EMPLOYEES = await EmpSvc.GetAllObj();
            TblCons.ASSETSTATUS = await StaticDataSvc.GetAllAssetStatus();
            TblCons.ASSTYPES = await AssetTypeSvc.GetAllObj();
            TblCons.ASSCATEGORIES = await CatAssetSvc.GetAllObj();
            TblCons.ASSSUBCATEGORIES = await SubCatAssetSvc.GetAllObj();
            TblCons.ASSSUBCATEGORIES2 = await SubCat2AssetSvc.GetAllObj();
            TblCons.ACCESSORIES = await AccessAssSvc.GetAllObj();
            TblCons.LICENSES = await LicenseAssSvc.GetAllObj();
            TblCons.DIVISIONS = await DivisionSvc.GetAllObj();
            TblCons.DEPARTMENTS = await DeptSvc.GetAllObj();

            await LoadAssetDetails(Id);
        }

        private async Task LoadAssetDetails(int id)
        {
            Obj = await MainAssetSvc.GetSingleObj(id);
            AssetRemarks = await MainAssetSvc.GetAllRemark(Obj.JMCode);
            AssetHistory = await MainAssetSvc.GetHistoryById(Obj.Id);
            AssetGalleryImgs = await MainAssetSvc.GetImagesModelByAsset(Obj.AssetCode);
            AssetLogsImgs = await MainAssetSvc.GetLogImagesModelByAsset(Obj.AssetCode);
            AssetLastCheck = await MainAssetSvc.GetAllLastCheckByMainId(Obj.Id);
            AssetAccessories = await MainAssetSvc.GetAllMainAccessById(Obj.Id);
            AssetLicenses = await MainAssetSvc.GetAllMainLicenseById(Obj.Id);
            await GenerateQR(Obj.Id);

            var imgbyte = await MainAssetSvc.GetImageProfileByte(Obj.AssetCode);
            AssetProfileImg = $"data:image/*;base64,{Convert.ToBase64String(imgbyte)}";

            if (Obj?.EmployeeId != null)
            {
                var assignedempimgbyte = await EmpSvc.GetImageByte(Obj.Employee!.Verify_Id, (int)(Obj.Employee!.GenderId));
                AssignEmpImg = $"data:image/*;base64,{Convert.ToBase64String(assignedempimgbyte)}";
            }

            GroupImagesByFolderTitleVerId();

            LoadReportTabData();
        }

        #region FUNCTIONS

        private void GroupImagesByFolderTitleVerId()
        {
            groupedAssetLogsImgs = AssetLogsImgs
                .GroupBy(img => img.FolderTitleVerId)
                .ToDictionary(g => g.Key, g => g.First());
        }

        private static string TruncateString(string value, int maxLength)
        {
            return value.Length <= maxLength ? value : value[..maxLength] + "...";
        }

        private async Task NEXTOBJ()
        {
            try
            {
                var nextId = await MainAssetSvc.GetNextNavObjId(Obj.Id);
                if (nextId != 0)
                {
                    Id = nextId;
                    await LoadAssetDetails(nextId);
                    StateHasChanged();
                }
            }
            catch (Exception)
            {
                ToastSvc.ShowInfo("This is the last item.");
                StateHasChanged();
            }
        }

        private async Task PREVIOUSOBJ()
        {
            try
            {
                var prevId = await MainAssetSvc.GetPreviousNavObjId(Obj.Id);
                if (prevId != 0)
                {
                    Id = prevId;
                    await LoadAssetDetails(prevId);
                    StateHasChanged();
                }
            }
            catch (Exception)
            {
                ToastSvc.ShowInfo("This is the last item.");
                StateHasChanged();
            }
        }

        #endregion FUNCTIONS

        #region PANELS

        private async Task GenerateReport()
        {
            var myByte = await MainAssetSvc.GenerateAssetReport(Obj.Id);
            await DialogSvc.ShowDialogAsync<ViewPDFJm_dialog>(myByte, new DialogParameters()
            {
                TrapFocus = true,
                Modal = true,
                Width = "70%",
                Height = "auto",
                PreventDismissOnOverlayClick = true
            });
        }

        private async Task OpenDetailsPanel()
        {
            _dialog = await DialogSvc.ShowPanelAsync<Details_drawer>(Obj, new DialogParameters<AssetMasterT>()
            {
                Content = Obj,
                Alignment = HorizontalAlignment.Right,
                Title = $"Update",
                Width = "500px",
            });

            DialogResult result = await _dialog.Result;

            if (result.Cancelled)
            {
                Obj = await MainAssetSvc.GetSingleObj(Id);

                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                Obj = await MainAssetSvc.GetSingleObj(Id);
                ToastSvc.ShowSuccess("Updated Successfully.");
            }
        }

        private async Task OpenAddDetailsPanel()
        {
            TblCons.MainRemarksParam.Clear();
            TblCons.MainRemarksParam = AssetRemarks;
            _dialog = await DialogSvc.ShowPanelAsync<AddDetails_drawer>(Obj, new DialogParameters<AssetMasterT>()
            {
                Content = Obj,
                Alignment = HorizontalAlignment.Right,
                Title = $"Update",
                Width = "500px",
            });

            DialogResult result = await _dialog.Result;

            if (result.Cancelled)
            {
                Obj = await MainAssetSvc.GetSingleObj(Id);

                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                Obj = await MainAssetSvc.GetSingleObj(Id);
                AssetRemarks = await MainAssetSvc.GetAllRemark(Obj.JMCode);
                ToastSvc.ShowSuccess("Updated Successfully.");
            }
        }

        private async Task OpenAssignEmpPanel()
        {
            TblCons.MainRemarksParam.Clear();
            TblCons.MainRemarksParam = AssetRemarks;
            _dialog = await DialogSvc.ShowPanelAsync<AssignEmp_drawer>(Obj, new DialogParameters<AssetMasterT>()
            {
                Content = Obj,
                Alignment = HorizontalAlignment.Right,
                Title = $"Assign Employee",
                Width = "500px",
            });

            DialogResult result = await _dialog.Result;

            if (result.Cancelled)
            {
                Obj = await MainAssetSvc.GetSingleObj(Id);

                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                Obj = await MainAssetSvc.GetSingleObj(Id);
                var assignedempimgbyte = await EmpSvc.GetImageByte(Obj.Employee!.Verify_Id, (int)(Obj.Employee!.GenderId));
                AssignEmpImg = $"data:image/*;base64,{Convert.ToBase64String(assignedempimgbyte)}";
                ToastSvc.ShowSuccess("Assigned Successfully.");
            }
        }

        private async Task OpenLastCheckOn()
        {
            TblCons.MainRemarksParam.Clear();
            TblCons.MainRemarksParam = AssetRemarks;
            _dialog = await DialogSvc.ShowPanelAsync<LastCheckOn_drawer>(Obj, new DialogParameters<AssetMasterT>()
            {
                Content = Obj,
                Alignment = HorizontalAlignment.Right,
                Title = $"Maintenance",
                Width = "500px",
            });

            DialogResult result = await _dialog.Result;

            if (result.Cancelled)
            {
                Obj = await MainAssetSvc.GetSingleObj(Id);

                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                Obj = await MainAssetSvc.GetSingleObj(Id);
                AssetLastCheck = await MainAssetSvc.GetAllLastCheckByMainId(Obj.Id);
                ToastSvc.ShowSuccess("Returned Successfully.");
            }
        }

        private async Task OpenAssignEmpReturnedPanel()
        {
            TblCons.MainRemarksParam.Clear();
            TblCons.MainRemarksParam = AssetRemarks;
            _dialog = await DialogSvc.ShowPanelAsync<AssignEmpReturned_drawer>(Obj, new DialogParameters<AssetMasterT>()
            {
                Content = Obj,
                Alignment = HorizontalAlignment.Right,
                Title = $"Return Asset",
                Width = "500px",
            });

            DialogResult result = await _dialog.Result;

            if (result.Cancelled)
            {
                Obj = await MainAssetSvc.GetSingleObj(Id);

                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                Obj = await MainAssetSvc.GetSingleObj(Id);
                AssetHistory = await MainAssetSvc.GetHistoryById(Obj.Id);
                AssignEmpImg = "";
                ToastSvc.ShowSuccess("Returned Successfully.");
            }
        }

        #endregion PANELS

        #region ASSETS TAB

        private async Task OpenAddAccessoryDialog()
        {
            _dialog = await DialogSvc.ShowDialogAsync<AddAccessDialog_MainAss>(Obj, new DialogParameters()
            {
                TrapFocus = true,
                Modal = true,
                Title = "Add Accessory",
                Width = "500px",
                Height = "auto",
                PreventDismissOnOverlayClick = true
            });

            DialogResult? result = await _dialog.Result;
            if (result.Cancelled)
            {
                AssetAccessories = await MainAssetSvc.GetAllMainAccessById(Obj.Id);
                return;
            }
            if (result.Data is not null)
            {
                AssetAccessories = await MainAssetSvc.GetAllMainAccessById(Obj.Id);
                ToastSvc.ShowSuccess("Added Successfully");
            }
        }

        private async Task RemoveAccesorry(int id)
        {
            await ShowRemoveConfirmationBox();
            if (canceled == false)
            {
                var assetacc = await AccessAssSvc.GetSingleObj(id);
                assetacc.MainAssetId = null;
                assetacc.MainAssetDateUpdated = null;
                assetacc.AssetStatusId = 2;
                await AccessAssSvc.UpdateObj(assetacc);

                AssetAccessHistoryT newobj = new()
                {
                    AssetAccessoryId = id,
                    MainAssetId = Obj.Id,
                    UnassignedDateMainAss = DateTime.Now
                };

                await AccessAssSvc.UpdateHistoryDateUnassigned(newobj);

                await MainAssetSvc.DeleteMainAccess(Obj.Id, id);
                AssetAccessories = await MainAssetSvc.GetAllMainAccessById(Obj.Id);
            }
        }

        private async Task OpenAddLicenseDialog()
        {
            _dialog = await DialogSvc.ShowDialogAsync<AddLicenseDialog_MainAss>(Obj, new DialogParameters()
            {
                TrapFocus = true,
                Modal = true,
                Title = "Add License",
                Width = "500px",
                Height = "auto",
                PreventDismissOnOverlayClick = true
            });

            DialogResult? result = await _dialog.Result;
            if (result.Cancelled)
            {
                return;
            }
            if (result.Data is not null)
            {
                AssetLicenses = await MainAssetSvc.GetAllMainLicenseById(Obj.Id);
                ToastSvc.ShowSuccess("Added Successfully");
            }
        }

        private async Task RemoveLIcense(int id)
        {
            await ShowRemoveConfirmationBox();
            if (canceled == false)
            {
                var assetacc = await LicenseAssSvc.GetSingleObj(id);
                assetacc.MainAssetId = null;
                assetacc.MainAssetDateUpdated = null;
                assetacc.AssetStatusId = 2;
                await LicenseAssSvc.UpdateObj(assetacc);

                AssetLicenseHistoryT newobj = new()
                {
                    AssetLicenseId = id,
                    MainAssetId = Obj.Id,
                    UnassignedDateMainAss = DateTime.Now
                };

                await LicenseAssSvc.UpdateHistoryDateUnassigned(newobj);

                await MainAssetSvc.DeleteMainLicense(Obj.Id, id);
                AssetLicenses = await MainAssetSvc.GetAllMainLicenseById(Obj.Id);
            }
        }

        #endregion ASSETS TAB

        #region CONFIRMATION BOX

        private bool? canceled;

        private async Task ShowConfirmationBox()
        {
            var dialog = await DialogSvc.ShowMessageBoxAsync(new DialogParameters<MessageBoxContent>()
            {
                Content = new()
                {
                    Title = "Confirmation",
                    MarkupMessage = new MarkupString($"<div style='font-weight: 600;'>Are you sure you want to do this action?</div><div style='color: #ed213a;font-size: 12px;'>You can't undo this action.</div>"),
                    Icon = new Icons.Regular.Size24.QuestionCircle(),
                    IconColor = Color.Error
                },
                PrimaryAction = "Confirm",
                SecondaryAction = "Cancel",
                Width = "400px",
                PreventDismissOnOverlayClick = true,
                TrapFocus = false,
                Modal = true
            });
            var result = await dialog.Result;
            canceled = result.Cancelled;
        }

        private async Task ShowRemoveConfirmationBox()
        {
            var dialog = await DialogSvc.ShowMessageBoxAsync(new DialogParameters<MessageBoxContent>()
            {
                Content = new()
                {
                    Title = "Confirmation",
                    MarkupMessage = new MarkupString($"<div style='font-weight: 600;'>Are you sure you want to remove this?</div><div style='color: #ed213a;font-size: 12px;'>You can't undo this action.</div>"),
                    Icon = new Icons.Regular.Size24.QuestionCircle(),
                    IconColor = Color.Error
                },
                PrimaryAction = "Confirm",
                SecondaryAction = "Cancel",
                Width = "400px",
                PreventDismissOnOverlayClick = true,
                TrapFocus = false,
                Modal = true
            });
            var result = await dialog.Result;
            canceled = result.Cancelled;
        }

        #endregion CONFIRMATION BOX

        #region UPDATE / UPLOAD IMAGE PROFILE

        private byte[]? NewImgBuffer { get; set; }
        private MultipartFormDataContent NewStoreImage = [];

        private async Task UpdateAssetImage(InputFileChangeEventArgs e)
        {
            IBrowserFile? IBrows;

            long imgSize = long.MaxValue;
            IBrows = e.File;
            var ImgFileName = e.File.Name;
            var ImgContentType = e.File.ContentType;

            using (var stream = IBrows.OpenReadStream(imgSize))
            using (var memoryStream = new MemoryStream())
            {
                await stream.CopyToAsync(memoryStream);
                NewImgBuffer = memoryStream.ToArray();
            }

            using var content = new MultipartFormDataContent();
            var fileContent = new ByteArrayContent(NewImgBuffer);
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(ImgContentType);

            NewStoreImage.Add(content: fileContent, name: "\"files\"", fileName: ImgFileName);

            content.Dispose();
            fileContent.Dispose();

            await ShowConfirmationBox();

            if (canceled == false)
            {
                var isFilenameexist = await MainAssetSvc.IsFileNameExist(Obj.JMCode, ImgFileName);
                if (isFilenameexist != 0)
                {
                    ToastSvc.ShowError("File name already exists. Please rename the file.");
                    return;
                }

                var imgobj = await MainAssetSvc.GetImageProfileModel(Obj.AssetCode);

                if (imgobj != null)
                {
                    imgobj.Img_Filename = ImgFileName;
                    imgobj.Img_Contenttype = ImgContentType;
                    imgobj.Img_Data = NewImgBuffer;

                    await MainAssetSvc.UpdateAssetImage(imgobj);
                    AssetProfileImg = $"data:image/*;base64,{Convert.ToBase64String(NewImgBuffer)}";
                }
                else
                {
                    AssetImageT _model = new()
                    {
                        AssetCode = Obj.AssetCode,
                        Img_Filename = ImgFileName,
                        Img_Contenttype = ImgContentType,
                        Img_URL = "",
                        CategoryId = Obj.CategoryId,
                        SubCategoryId = Obj.SubCategoryId,
                        Img_Data = NewImgBuffer,
                        Img_Date = DateTime.Now,
                        JM_Code = Obj.JMCode,
                        Remarks = "First image uploaded.",
                    };
                    await MainAssetSvc.CreateAssetImage(_model);
                    AssetProfileImg = $"data:image/*;base64,{Convert.ToBase64String(NewImgBuffer)}";
                }
            }
        }

        #endregion UPDATE / UPLOAD IMAGE PROFILE

        #region QR CODE

        public string QRIMAGE { get; set; } = string.Empty;

        private async Task GenerateQR(int id)
        {
            await Task.Delay(0);
            QRCodeGenerator qrGenerator = new QRCodeGenerator();

            QRCodeData qrCodeData = qrGenerator.CreateQrCode($"http://sonicsales.net:1113/asset-accessories/details/{id}", QRCodeGenerator.ECCLevel.H);

            var qrCode = new PngByteQRCode(qrCodeData);

            byte[] imageByteArray = qrCode.GetGraphic(20);

            var base642 = Convert.ToBase64String(imageByteArray);
            QRIMAGE = string.Format("data:image/*;base64,{0}", base642);
        }

        #endregion QR CODE

        #region SHOW PASSWORD

        private bool _isShowPass;
        private string PasswordHolder = "●●●●●●●●●";
        private Icon _passwordDisplayIcon = new Icons.Filled.Size20.EyeOff();

        private void DisplayPassword()
        {
            if (_isShowPass)
            {
                _isShowPass = false;
                _passwordDisplayIcon = new Icons.Filled.Size20.EyeOff();
                PasswordHolder = "●●●●●●●●●";
            }
            else
            {
                _isShowPass = true;
                _passwordDisplayIcon = new Icons.Filled.Size20.Eye();
                PasswordHolder = Obj.PasswordAdmin;
            }
        }

        #endregion SHOW PASSWORD

        #region IMAGE LOGS

        private string isdisplayimglogs = "display: none !important;";
        private string isdisplayimglogsfolder = "display: block  !important;";
        private string selectedFolder = "";
        private string selectedFolderVerid = "";

        private void OnOpenFolderLog(string title, string verid)
        {
            isdisplayimglogs = "display: block !important;";
            isdisplayimglogsfolder = "display: none  !important;";

            selectedFolder = title;
            selectedFolderVerid = verid;
            SelectedAssetLogsImgs = AssetLogsImgs.Where(e => e.FolderTitleVerId == verid).ToList();
        }

        private void OnCancelFolderLog()
        {
            isdisplayimglogs = "display: none !important;";
            isdisplayimglogsfolder = "display: block  !important;";
            selectedFolder = "";
            selectedFolderVerid = "";
            SelectedAssetLogsImgs.Clear();
        }

        private async Task UploadAdditionImgLogToFolder(InputFileChangeEventArgs e)
        {
            List<MainAssetImgLogT> ImageListToUpload = [];
            MultipartFormDataContent StoreImage = [];
            int checkexist = 0;
            foreach (var itembrw in e.GetMultipleFiles())
            {
                long imgSize = long.MaxValue;
                var IBrows = itembrw;
                var ImgFileName = itembrw.Name;
                var ImgContentType = itembrw.ContentType;

                byte[] ImgBuffer;
                string ImageUrl;

                using (var stream = IBrows.OpenReadStream(imgSize))
                using (var memoryStream = new MemoryStream())
                {
                    await stream.CopyToAsync(memoryStream);
                    ImgBuffer = memoryStream.ToArray();
                }

                ImageUrl = $"data:{ImgContentType};base64,{Convert.ToBase64String(ImgBuffer)}";

                if (itembrw.Name is null)
                {
                    return;
                }
                else
                {
                    // Check if the filename already exists on the server
                    var isFilenameexist = await MainAssetSvc.IsLogFileNameExist(Obj.JMCode, ImgFileName, selectedFolder);
                    if (isFilenameexist != 0)
                    {
                        checkexist++;
                        continue; // Skip this file and move to the next one
                    }

                    using var content = new MultipartFormDataContent();
                    var fileContent = new ByteArrayContent(ImgBuffer);
                    fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(ImgContentType);

                    StoreImage.Add(content: fileContent, name: "\"files\"", fileName: ImgFileName);

                    var verifyCode = DateTime.Now.ToString("yyyyMMddhhmmssfff");

                    MainAssetImgLogT _model = new()
                    {
                        ImgVerifyId = verifyCode,
                        AssetCode = Obj.AssetCode,
                        Img_Filename = ImgFileName,
                        Img_Contenttype = ImgContentType,
                        Img_URL = ImageUrl,
                        CategoryId = Obj.CategoryId,
                        SubCategoryId = Obj.SubCategoryId,
                        Img_Data = ImgBuffer,
                        JM_Code = Obj.JMCode,
                        FolderTitle = selectedFolder,
                        FolderTitleVerId = selectedFolderVerid
                    };

                    ImageListToUpload.Add(_model);

                    fileContent.Dispose();
                }
            }

            await ShowConfirmationBox();

            if (canceled == false)
            {
                foreach (var item in ImageListToUpload)
                {
                    await MainAssetSvc.CreateAssetLogImage(item);
                }
                if (checkexist == 1)
                {
                    ToastSvc.ShowError("Filename already exist.");
                }
                else if (checkexist > 1)
                {
                    ToastSvc.ShowError("Some filenames already exist.");
                }
                AssetLogsImgs = await MainAssetSvc.GetLogImagesModelByAsset(Obj.AssetCode);
                SelectedAssetLogsImgs = AssetLogsImgs.Where(e => e.FolderTitleVerId == selectedFolderVerid).ToList();
            }
        }

        #endregion IMAGE LOGS

        #region OPEN DIALOG BUTTONS

        private async Task OpenUploadGalleryImgDialog()
        {
            _dialog = await DialogSvc.ShowDialogAsync<UploadImgGallDialog_MainAss>(Obj, new DialogParameters<AssetMasterT>()
            {
                Content = Obj,
                Title = $"Upload Image",
                Modal = true,
                Width = "500px",
                Height = "auto",
                PreventDismissOnOverlayClick = true,
                TrapFocus = false
            });

            DialogResult result = await _dialog.Result;

            if (result.Cancelled)
            {
                Obj = await MainAssetSvc.GetSingleObj(Id);

                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                AssetGalleryImgs = await MainAssetSvc.GetImagesModelByAsset(Obj.AssetCode);
                ToastSvc.ShowSuccess("Added Successfully.");
            }
        }

        private async Task OpenUploadGalleryImgLogDialog()
        {
            _dialog = await DialogSvc.ShowDialogAsync<UploadImgLogsDialog_MainAss>(Obj, new DialogParameters<AssetMasterT>()
            {
                Content = Obj,
                Title = $"Upload Folder",
                Modal = true,
                Width = "500px",
                Height = "auto",
                PreventDismissOnOverlayClick = true,
                TrapFocus = false
            });

            DialogResult result = await _dialog.Result;

            if (result.Cancelled)
            {
                Obj = await MainAssetSvc.GetSingleObj(Id);

                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                AssetLogsImgs = await MainAssetSvc.GetLogImagesModelByAsset(Obj.AssetCode);
                GroupImagesByFolderTitleVerId();
                ToastSvc.ShowSuccess("Added Successfully.");
            }
        }

        private async Task OpenAccessDetailsDialog(AssetAccessoryT obj)
        {
            TblCons.AccessoryRemarksParam.Clear();
            TblCons.AccessoryRemarksParam = await AccessAssSvc.GetAllRemark(obj.JMCode);

            await DialogSvc.ShowDialogAsync<ViewDetailsDialog_Access>(obj, new DialogParameters()
            {
                TrapFocus = true,
                Modal = true,
                Width = "960px",
                Height = "auto",
                PreventDismissOnOverlayClick = true,
            });
        }

        private async Task OpenLicenseDetailsDialog(AssetLicenseT obj)
        {
            TblCons.AccessoryRemarksParam.Clear();
            TblCons.LicenseRemarksParam = await LicenseAssSvc.GetAllRemark(obj.JMCode);

            await DialogSvc.ShowDialogAsync<ViewDetailsDialog_License>(obj, new DialogParameters()
            {
                TrapFocus = true,
                Modal = true,
                Width = "960px",
                Height = "auto",
                PreventDismissOnOverlayClick = true,
            });
        }

        #endregion OPEN DIALOG BUTTONS

        #region IMG GALLERY / LOGS LIMIT VALUE

        private int limitDisplayGalleryList = 10;
        private int limitDisplayLogsList = 10;

        private void UpdateLimitGalleryList()
        {
            limitDisplayGalleryList += 10;
        }

        private void UpdateLimitLogsList()
        {
            limitDisplayLogsList += 10;
        }

        #endregion IMG GALLERY / LOGS LIMIT VALUE

        #region REPORTS

        private double TOTALACCESSORIESAMOUNT = 0;
        private double TOTALLICENSESAMOUNT = 0;
        private double TOTALAMOUNT = 0;

        private void LoadReportTabData()
        {
            TOTALACCESSORIESAMOUNT = AssetAccessories
                        .Select(e => ConvertToDouble(e.AssetAccessory!.PurchaseAmount))
                        .Sum();

            TOTALLICENSESAMOUNT = AssetLicenses
                        .Select(e => ConvertToDouble(e.AssetLicense!.PurchaseAmount))
                        .Sum();

            TOTALAMOUNT = TOTALACCESSORIESAMOUNT + TOTALLICENSESAMOUNT + ConvertToDouble(Obj.PurchaseAmount);
        }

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

        #endregion REPORTS
    }
}