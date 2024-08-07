using HrisAppNet8.Client.Pages.AssetMonitoringP.MainAssetP.Panels;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.FluentUI.AspNetCore.Components;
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
            TblCons.DIVISIONS = await DivisionSvc.GetAllObj();
            TblCons.DEPARTMENTS = await DeptSvc.GetAllObj();

            Obj = await MainAssetSvc.GetSingleObj(Id);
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
        }

        #region FUNCTIONS

        private void GroupImagesByFolderTitleVerId()
        {
            groupedAssetLogsImgs = AssetLogsImgs
                .GroupBy(img => img.FolderTitleVerId)
                .ToDictionary(g => g.Key, g => g.First());
        }

        private string TruncateString(string value, int maxLength)
        {
            return value.Length <= maxLength ? value : value[..maxLength] + "...";
        }

        #endregion FUNCTIONS

        #region PANELS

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

        #region CONFIRMATION BOX

        private bool? canceled;

        private async Task ShowConfirmationBox()
        {
            var dialog = await DialogSvc.ShowMessageBoxAsync(new DialogParameters<MessageBoxContent>()
            {
                Content = new()
                {
                    Title = "Confirmation",
                    MarkupMessage = new MarkupString($"<div style='font-weight: 600;'>Are you sure you want to do this action?</div><div style='color: #de322e;font-size: 12px;'>You can't undo this action.</div>"),
                    Icon = new Icons.Regular.Size24.QuestionCircle(),
                    IconColor = Color.Warning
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
                    MarkupMessage = new MarkupString($"<div style='font-weight: 600;'>Are you sure you want to remove this?</div><div style='color: #de322e;font-size: 12px;'>You can't undo this action.</div>"),
                    Icon = new Icons.Regular.Size24.QuestionCircle(),
                    IconColor = Color.Warning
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
        private Icon _passwordDisplayIcon = new Icons.Filled.Size20.Eye();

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
    }
}