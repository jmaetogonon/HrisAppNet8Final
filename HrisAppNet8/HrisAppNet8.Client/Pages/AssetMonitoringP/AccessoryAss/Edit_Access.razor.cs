using HrisAppNet8.Client.Pages.AssetMonitoringP.AccessoryAss.Panels;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.FluentUI.AspNetCore.Components;
using QRCoder;

namespace HrisAppNet8.Client.Pages.AssetMonitoringP.AccessoryAss
{
    public partial class Edit_Access : ComponentBase
    {
        [Parameter] public int Id { get; set; }
        private AssetAccessoryT Obj { get; set; } = new();
        private List<AccessoryRemarksT> AssetRemarks { get; set; } = [];
        private List<AssetAccessHistoryT> AssetHistory { get; set; } = [];
        private List<AssetAccessImageT> AssetGalleryImgs { get; set; } = [];
        private List<AccessImgLogT> AssetLogsImgs { get; set; } = [];

        private Dictionary<string, AccessImgLogT> groupedAssetLogsImgs = [];
        private List<AccessImgLogT> SelectedAssetLogsImgs { get; set; } = [];
        private IDialogReference? _dialog;

        private string AccessProfileImg = "";
        private string MainAssetImage { get; set; } = string.Format("images/asset-holder.jpg");

        protected override async Task OnParametersSetAsync()
        {
            TblCons.EMPLOYEES = await EmpSvc.GetAllObj();
            TblCons.ASSETSTATUS = await StaticDataSvc.GetAllAssetStatus();
            TblCons.ASSTYPES = await AssetTypeSvc.GetAllObj();
            TblCons.ASSCATEGORIES = await CatAssetSvc.GetAllObj();
            TblCons.ASSSUBCATEGORIES = await SubCatAssetSvc.GetAllObj();
            TblCons.ASSSUBCATEGORIES2 = await SubCat2AssetSvc.GetAllObj();

            Obj = await AccessAssSvc.GetSingleObj(Id);
            AssetRemarks = await AccessAssSvc.GetAllRemark(Obj.JMCode);
            AssetHistory = await AccessAssSvc.GetAccessHistoryByAccId(Obj.Id);
            AssetGalleryImgs = await AccessAssSvc.GetImagesModelByAsset(Obj.AssetCode);
            AssetLogsImgs = await AccessAssSvc.GetLogImagesModelByAsset(Obj.AssetCode);
            await GenerateQR(Obj.Id);

            var imgbyte = await AccessAssSvc.GetImageProfileByte(Obj.AssetCode);
            AccessProfileImg = $"data:image/*;base64,{Convert.ToBase64String(imgbyte)}";

            if (Obj.MainAssetId != null)
            {
                var mainimgbyte = await AccessAssSvc.GetImageByte(Obj.AssetCode);
                MainAssetImage = $"data:image/*;base64,{Convert.ToBase64String(mainimgbyte)}";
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

        #endregion FUNCTIONS

        #region OPEN DIALOG BUTTONS

        private async Task OpenUploadGalleryImgDialog()
        {
            _dialog = await DialogSvc.ShowDialogAsync<UploadImgGallDialog_Access>(Obj, new DialogParameters<AssetAccessoryT>()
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
                Obj = await AccessAssSvc.GetSingleObj(Id);

                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                AssetGalleryImgs = await AccessAssSvc.GetImagesModelByAsset(Obj.AssetCode);
                ToastSvc.ShowSuccess("Added Successfully.");
            }
        }

        private async Task OpenUploadGalleryImgLogDialog()
        {
            _dialog = await DialogSvc.ShowDialogAsync<UploadImgLogsDialog_Access>(Obj, new DialogParameters<AssetAccessoryT>()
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
                Obj = await AccessAssSvc.GetSingleObj(Id);

                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                AssetLogsImgs = await AccessAssSvc.GetLogImagesModelByAsset(Obj.AssetCode);
                GroupImagesByFolderTitleVerId();
                ToastSvc.ShowSuccess("Added Successfully.");
            }
        }

        #endregion OPEN DIALOG BUTTONS

        #region PANELs

        private async Task OpenLastChkPanel()
        {
            if (Obj.LastCheckDate == null)
            {
                Obj.LastCheckDate = DateTime.Today;
            }

            _dialog = await DialogSvc.ShowPanelAsync<LastChk_drawer>(Obj, new DialogParameters<AssetAccessoryT>()
            {
                Content = Obj,
                Alignment = HorizontalAlignment.Right,
                Title = $"Last Check On",
                PrimaryAction = "Yes",
                SecondaryAction = "No",
                Width = "500px",
            });

            DialogResult result = await _dialog.Result;

            if (result.Cancelled)
            {
                Obj = await AccessAssSvc.GetSingleObj(Id);

                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                Obj = await AccessAssSvc.GetSingleObj(Id);
                ToastSvc.ShowSuccess("Updated Successfully.");
            }
        }

        private async Task OpenAccessoryPanel()
        {
            _dialog = await DialogSvc.ShowPanelAsync<Accessory_drawer>(Obj, new DialogParameters<AssetAccessoryT>()
            {
                Content = Obj,
                Alignment = HorizontalAlignment.Right,
                Title = "Update",
                PrimaryAction = "Yes",
                SecondaryAction = "No",
                Width = "500px",
            });

            DialogResult result = await _dialog.Result;

            if (result.Cancelled)
            {
                Obj = await AccessAssSvc.GetSingleObj(Id);
                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                Obj = await AccessAssSvc.GetSingleObj(Id);
                ToastSvc.ShowSuccess("Updated Successfully.");
            }
        }

        private async Task OpenAddDetailsPanel()
        {
            TblCons.AccessoryRemarksParam.Clear();
            TblCons.AccessoryRemarksParam = AssetRemarks;

            _dialog = await DialogSvc.ShowPanelAsync<AddDetails_drawer>(Obj, new DialogParameters<AssetAccessoryT>()
            {
                Content = Obj,
                Alignment = HorizontalAlignment.Right,
                Title = "Update",
                PrimaryAction = "Yes",
                SecondaryAction = "No",
                Width = "500px",
            });

            DialogResult result = await _dialog.Result;

            if (result.Cancelled)
            {
                Obj = await AccessAssSvc.GetSingleObj(Id);
                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                Obj = await AccessAssSvc.GetSingleObj(Id);
                AssetRemarks = await AccessAssSvc.GetAllRemark(Obj.JMCode);
                ToastSvc.ShowSuccess("Updated Successfully.");
            }
        }

        #endregion PANELs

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
                var isFilenameexist = await AccessAssSvc.IsFileNameExist(Obj.JMCode, ImgFileName);
                if (isFilenameexist != 0)
                {
                    ToastSvc.ShowError("File name already exists. Please rename the file.");
                    return;
                }

                var imgobj = await AccessAssSvc.GetImageProfileModel(Obj.AssetCode);

                if (imgobj != null)
                {
                    imgobj.Img_Filename = ImgFileName;
                    imgobj.Img_Contenttype = ImgContentType;
                    imgobj.Img_Data = NewImgBuffer;

                    await AccessAssSvc.UpdateAssetImage(imgobj);
                    AccessProfileImg = $"data:image/*;base64,{Convert.ToBase64String(NewImgBuffer)}";
                }
                else
                {
                    AssetAccessImageT _model = new()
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
                    await AccessAssSvc.CreateAssetImage(_model);
                    AccessProfileImg = $"data:image/*;base64,{Convert.ToBase64String(NewImgBuffer)}";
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

        #endregion IMG GALLERY LIMIT VALUE
    }
}