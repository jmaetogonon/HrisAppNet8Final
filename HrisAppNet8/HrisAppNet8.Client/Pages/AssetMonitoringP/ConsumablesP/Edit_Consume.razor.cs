using HrisAppNet8.Client.Pages.AssetMonitoringP.ConsumablesP.Panels;

namespace HrisAppNet8.Client.Pages.AssetMonitoringP.ConsumablesP
{
    public partial class Edit_Consume : ComponentBase
    {
        [Parameter] public int Id { get; set; }
        private ConsumablesT Obj { get; set; } = new();
        private List<ConsumableRemarksT> AssetRemarks { get; set; } = [];
        private List<Cons_TransactionT> AssetTransaction { get; set; } = [];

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
            TblCons.AREAS = await AreaSvc.GetAllObj();
            TblCons.UOM = await UomSvc.GetAllObj();
            TblCons.VENDORS = await VendorSvc.GetAllObj();

            Obj = await ConsumbleSvc.GetSingleObj(Id);
            AssetRemarks = await ConsumbleSvc.GetAllRemark(Obj.JMCode);
            AssetTransaction = await ConsumbleSvc.GetTransactionById(Obj.Id);

            var imgbyte = await ConsumbleSvc.GetImageProfileByte(Obj.AssetCode);
            AssetProfileImg = $"data:image/*;base64,{Convert.ToBase64String(imgbyte)}";

        }

        #region OPEN DIALOG BUTTONS


        #endregion OPEN DIALOG BUTTONS

        #region PANELs

        private async Task OpenAccessoryPanel()
        {
            TblCons.ConsumablesRemarksParam.Clear();
            TblCons.ConsumablesRemarksParam = AssetRemarks;

            _dialog = await DialogSvc.ShowPanelAsync<Consume_drawer>(Obj, new DialogParameters<ConsumablesT>()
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
                return;
            }

            if (result.Data is not null)
            {
                Obj = await ConsumbleSvc.GetSingleObj(Id);
                AssetRemarks = await ConsumbleSvc.GetAllRemark(Obj.JMCode);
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
                var isFilenameexist = await ConsumbleSvc.IsFileNameExist(Obj.JMCode, ImgFileName);
                if (isFilenameexist != 0)
                {
                    ToastSvc.ShowError("File name already exists. Please rename the file.");
                    return;
                }

                var imgobj = await ConsumbleSvc.GetImageProfileModel(Obj.AssetCode);

                if (imgobj != null)
                {
                    imgobj.Img_Filename = ImgFileName;
                    imgobj.Img_Contenttype = ImgContentType;
                    imgobj.Img_Data = NewImgBuffer;

                    await ConsumbleSvc.UpdateAssetImage(imgobj);
                    AssetProfileImg = $"data:image/*;base64,{Convert.ToBase64String(NewImgBuffer)}";
                }
                else
                {
                    ConsumableImageT _model = new()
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
                    await ConsumbleSvc.CreateAssetImage(_model);
                    AssetProfileImg = $"data:image/*;base64,{Convert.ToBase64String(NewImgBuffer)}";
                }
            }
        }

        #endregion UPDATE / UPLOAD IMAGE PROFILE
    }
}
