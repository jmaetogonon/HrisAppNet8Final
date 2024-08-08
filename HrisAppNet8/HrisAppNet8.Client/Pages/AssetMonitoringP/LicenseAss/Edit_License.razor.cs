using HrisAppNet8.Client.Pages.AssetMonitoringP.LicenseAss.Panels;
using HrisAppNet8.Client.Pages.AssetMonitoringP.MainAssetP.Panels;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.FluentUI.AspNetCore.Components;
using QRCoder;
using ShareLibrary.Models.AssetMonitoringM.License;

namespace HrisAppNet8.Client.Pages.AssetMonitoringP.LicenseAss
{
    public partial class Edit_License : ComponentBase
    {
        [Parameter] public int Id { get; set; }
        private AssetLicenseT Obj { get; set; } = new();
        private List<AssetLicenseRemarksT> AssetRemarks { get; set; } = [];
        private List<AssetLicenseHistoryT> AssetHistory { get; set; } = [];
        private List<AssLicenseImageT> AssetGalleryImgs { get; set; } = [];

        private IDialogReference? _dialog;

        private string AssetProfileImg = "";
        private string MainAssetImage { get; set; } = string.Format("images/asset-holder.jpg");

        protected override async Task OnParametersSetAsync()
        {
            TblCons.EMPLOYEES = await EmpSvc.GetAllObj();
            TblCons.ASSETSTATUS = await StaticDataSvc.GetAllAssetStatus();
            TblCons.ASSTYPES = await AssetTypeSvc.GetAllObj();
            TblCons.ASSCATEGORIES = await CatAssetSvc.GetAllObj();
            TblCons.ASSSUBCATEGORIES = await SubCatAssetSvc.GetAllObj();
            TblCons.ASSSUBCATEGORIES2 = await SubCat2AssetSvc.GetAllObj();

            Obj = await LicenseAssSvc.GetSingleObj(Id);
            AssetRemarks = await LicenseAssSvc.GetAllRemark(Obj.JMCode);
            AssetHistory = await LicenseAssSvc.GetHistoryById(Obj.Id);
            AssetGalleryImgs = await LicenseAssSvc.GetImagesModelByAsset(Obj.AssetCode);
            await GenerateQR(Obj.Id);

            var imgbyte = await LicenseAssSvc.GetImageProfileByte(Obj.AssetCode);
            AssetProfileImg = $"data:image/*;base64,{Convert.ToBase64String(imgbyte)}";

            if (Obj.MainAssetId != null)
            {
                var mainimgbyte = await LicenseAssSvc.GetImageByte(Obj.AssetCode);
                MainAssetImage = $"data:image/*;base64,{Convert.ToBase64String(mainimgbyte)}";
            }
        }

        #region OPEN DIALOG BUTTONS

        private async Task OpenUploadGalleryImgDialog()
        {
            _dialog = await DialogSvc.ShowDialogAsync<UploadImgGallDialog_License>(Obj, new DialogParameters<AssetLicenseT>()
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
                Obj = await LicenseAssSvc.GetSingleObj(Id);

                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                AssetGalleryImgs = await LicenseAssSvc.GetImagesModelByAsset(Obj.AssetCode);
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

            _dialog = await DialogSvc.ShowPanelAsync<LastCheckOn_drawer>(Obj, new DialogParameters<AssetLicenseT>()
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
                Obj = await LicenseAssSvc.GetSingleObj(Id);

                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                Obj = await LicenseAssSvc.GetSingleObj(Id);
                ToastSvc.ShowSuccess("Updated Successfully.");
            }
        }

        private async Task OpenAccessoryPanel()
        {
            _dialog = await DialogSvc.ShowPanelAsync<License_drawer>(Obj, new DialogParameters<AssetLicenseT>()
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
                Obj = await LicenseAssSvc.GetSingleObj(Id);
                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                Obj = await LicenseAssSvc.GetSingleObj(Id);
                ToastSvc.ShowSuccess("Updated Successfully.");
            }
        }

        private async Task OpenAddDetailsPanel()
        {
            TblCons.LicenseRemarksParam.Clear();
            TblCons.LicenseRemarksParam = AssetRemarks;

            _dialog = await DialogSvc.ShowPanelAsync<AddDetails_drawerLic>(Obj, new DialogParameters<AssetLicenseT>()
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
                Obj = await LicenseAssSvc.GetSingleObj(Id);
                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                Obj = await LicenseAssSvc.GetSingleObj(Id);
                AssetRemarks = await LicenseAssSvc.GetAllRemark(Obj.JMCode);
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
                var isFilenameexist = await LicenseAssSvc.IsFileNameExist(Obj.JMCode, ImgFileName);
                if (isFilenameexist != 0)
                {
                    ToastSvc.ShowError("File name already exists. Please rename the file.");
                    return;
                }

                var imgobj = await LicenseAssSvc.GetImageProfileModel(Obj.AssetCode);

                if (imgobj != null)
                {
                    imgobj.Img_Filename = ImgFileName;
                    imgobj.Img_Contenttype = ImgContentType;
                    imgobj.Img_Data = NewImgBuffer;

                    await LicenseAssSvc.UpdateAssetImage(imgobj);
                    AssetProfileImg = $"data:image/*;base64,{Convert.ToBase64String(NewImgBuffer)}";
                }
                else
                {
                    AssLicenseImageT _model = new()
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
                    await LicenseAssSvc.CreateAssetImage(_model);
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
            QRCodeGenerator qrGenerator = new();

            QRCodeData qrCodeData = qrGenerator.CreateQrCode($"http://sonicsales.net:1113/asset-licenses/details/{id}", QRCodeGenerator.ECCLevel.H);

            var qrCode = new PngByteQRCode(qrCodeData);

            byte[] imageByteArray = qrCode.GetGraphic(20);

            var base642 = Convert.ToBase64String(imageByteArray);
            QRIMAGE = string.Format("data:image/*;base64,{0}", base642);
        }

        #endregion QR CODE


        #region IMG GALLERY / LOGS LIMIT VALUE

        private int limitDisplayGalleryList = 10;

        private void UpdateLimitGalleryList()
        {
            limitDisplayGalleryList += 10;
        }

        #endregion IMG GALLERY LIMIT VALUE
    }
}