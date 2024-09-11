using HrisAppNet8.Client.Pages.EmployeeP.EmployeesP.Panels.EducPanels;
using HrisAppNet8.Client.Pages.EmployeeP.EmployeesP.Panels;
using HrisAppNet8.Client.Pages.EmployeeP.EmployeesP.PDF;

namespace HrisAppNet8.Client.Layout.UserProfileP
{
    public partial class UserProfile_Page : ComponentBase
    {
        [Parameter] public string USERNAME { get; set; } = "";

        private EmployeeT Obj { get; set; } = new();
        private Emp_AddressT AddressObj = new();
        private Emp_PayrollT PayrollObj = new();
        private Emp_EmploymentDateT EmploymentDateObj = new();
        private Emp_LeaveCreditT LeaveCreditObj = new();

        private List<Emp_PosHistoryT> MyPosHistories = [];
        private List<Emp_RateHistoryT> MyRateHistories = [];

        private List<Emp_LeaveHistoryT> MyLeaveHistories = [];

        private List<Emp_PrimaryT> EdPrimaries = [];
        private List<Emp_SecondaryT> EdSecondaries = [];
        private List<Emp_SeniorHST> EdShs = [];
        private List<Emp_CollegeT> EdColleges = [];
        private List<Emp_DoctorateT> EdDoctors = [];
        private List<Emp_MasteralT> EdMasters = [];
        private List<Emp_OtherEducT> EdOthers = [];
        private List<Emp_UndergraduateT> EdUnderGrads = [];

        private List<Emp_LicenseT> EdLicenses = [];
        private List<Emp_ProfBackgroundT> EdProfs = [];
        private List<Emp_TrainingT> EdTrainings = [];

        private List<DocumentT> Documents = [];
        private List<AssetMasterT> MyMainAssets = [];
        private List<AssetLicenseT> MyLicenseAssets = [];

        private string EmployeeImage = "";

        private string _pHealthHolder = "●●●●●●●●●", _pagIbigHolder = "●●●●●●●●●", _sssHolder = "●●●●●●●●●", _tinHolder = "●●●●●●●●●", _rateholder = "●●●●●●●●●";

        private double countSl, countEl, countMl, countPl, countVl, countOl;

        protected override async Task OnParametersSetAsync()
        {
            TblCons.EMPSTATUS = await StaticDataSvc.GetAllEmpStatus();
            TblCons.EMPLOYMENTSTATUS = await StaticDataSvc.GetAllEmploymentStatus();
            TblCons.SUBPOSITIONS = await PositionSvc.GetAllSubPos();
            TblCons.GENDERS = await StaticDataSvc.GetAllGender();
            TblCons.EMERRELATIONSHIPS = await StaticDataSvc.GetAllEmerRelationship();
            TblCons.CIVILSTATUS = await StaticDataSvc.GetAllCivilStatus();
            TblCons.DIVISIONS = await DivisionSvc.GetAllObj();
            TblCons.DEPARTMENTS = await DeptSvc.GetAllObj();
            TblCons.AREAS = await AreaSvc.GetAllObj();
            TblCons.SECTIONS = await SectionSvc.GetAllObj();
            TblCons.RATETYPES = await StaticDataSvc.GetAllRateTypes();
            TblCons.CASHBONDS = await StaticDataSvc.GetAllCashbond();
            TblCons.LEAVETYPES = await AttendanceSvc.GetAllLeaveTypes();

            Obj = await EmpSvc.GetSingleObj(ClaimCons.Emp_Id);
            AddressObj = await EmpSvc.GetAllAddressByEmp(Obj.Verify_Id);
            PayrollObj = await EmpSvc.GetAllPayrollByEmp(Obj.Verify_Id);
            EmploymentDateObj = await EmpSvc.GetAllEmploymentDateByEmp(Obj.Verify_Id);

            LeaveCreditObj = await EmpSvc.GetAllLeaveCreditByEmp(Obj.Id);
            MyLeaveHistories = await EmpSvc.GetAllLeaveHistoryByEmpForThisYear(Obj.Id);
            MyLeaveHistories = MyLeaveHistories.OrderBy(d => GetStatusOrder(d.Status)).ThenByDescending(d => d.To).ToList();
            countSl = await EmpSvc.GetCountExistLeaveCred(Obj.Id, "Sick");
            countEl = await EmpSvc.GetCountExistLeaveCred(Obj.Id, "Emergency");
            countMl = await EmpSvc.GetCountExistLeaveCred(Obj.Id, "Maternity");
            countPl = await EmpSvc.GetCountExistLeaveCred(Obj.Id, "Paternity");
            countVl = await EmpSvc.GetCountExistLeaveCred(Obj.Id, "Vacation");
            countOl = await EmpSvc.GetCountExistLeaveCred(Obj.Id, "Other");

            MyPosHistories = await EmpSvc.GetAllPosHistoryByEmp(Obj.Verify_Id);
            MyRateHistories = await EmpSvc.GetAllRateHistoryByEmp(Obj.Id);

            EdPrimaries = await EducEmpSvc.GetPrimaryByEmp(Obj.Verify_Id);
            EdSecondaries = await EducEmpSvc.GetSecondaryByEmp(Obj.Verify_Id);
            EdShs = await EducEmpSvc.GetSeniorByEmp(Obj.Verify_Id);
            EdColleges = await EducEmpSvc.GetCollegeByEmp(Obj.Verify_Id);
            EdDoctors = await EducEmpSvc.GetDoctorateByEmp(Obj.Verify_Id);
            EdMasters = await EducEmpSvc.GetMasteralByEmp(Obj.Verify_Id);
            EdOthers = await EducEmpSvc.GetOtherEducByEmp(Obj.Verify_Id);
            EdUnderGrads = await EducEmpSvc.GetUndergraduateByEmp(Obj.Verify_Id);
            EdLicenses = await EducEmpSvc.GetLicenseByEmp(Obj.Verify_Id);
            EdProfs = await EducEmpSvc.GetProfBgByEmp(Obj.Verify_Id);
            EdTrainings = await EducEmpSvc.GetTrainingByEmp(Obj.Verify_Id);

            var EmployeeImageBuffer = await EmpSvc.GetImageByte(Obj.Verify_Id, Obj.GenderId);
            EmployeeImage = $"data:image/*;base64,{Convert.ToBase64String(EmployeeImageBuffer)}";

            Documents = await EmpSvc.GetAllDocuments(Obj.Verify_Id);

            MyMainAssets = await MainAssetSvc.GetAssetsByEmployee(Obj.Id);
            MyLicenseAssets = await LicenseAssSvc.GetAssetsByEmployee(Obj.Id);

            if (ClaimCons.Role == "CadAdmin")
            {
                var lastrate = await EmpSvc.GetLastHistoryWithoutDateEnded(Obj.Id);
                _pHealthHolder = PayrollObj.PhilHealthNum; _pagIbigHolder = PayrollObj.HDMFNum; _sssHolder = PayrollObj.SSSNum; _tinHolder = PayrollObj.TINNum; _rateholder = lastrate.Rate;
            }
        }

        #region DIALOGS

        private async Task OpenViewPdfDialog(DocumentT obj)
        {
            await DialogSvc.ShowDialogAsync<ViewPDF_dialog>(obj, new DialogParameters()
            {
                TrapFocus = true,
                Modal = true,
                Width = "70%",
                Height = "auto",
                PreventDismissOnOverlayClick = true
            });
        }

        #endregion DIALOGS

        #region FUNCTIONS

        private static string ImgBorderStatus(int status)
        {
            return status switch
            {
                1 => "statusRegular",
                2 => "statusProbationary",
                3 => "statusCasual",
                4 => "statusFixedTerm",
                5 => "statusProjectBased",
                _ => "",
            };
        }

        private static string StatusChipColor(int status)
        {
            return status switch
            {
                1 => "statusActiveChip",
                2 => "statusAwolChip",
                3 => "statusInactiveChip",
                4 => "statusResignedChip",
                5 => "statusTerminatedChip",
                6 => "statusRetiredChip",
                _ => "statusRetiredChip",
            };
        }

        private int GetStatusOrder(string status)
        {
            return status.ToLowerInvariant() switch
            {
                "pending" => 1,
                "approved" => 2,
                "rejected" => 3,
                // Add more cases if needed
                _ => int.MaxValue,// Any other status is placed at the end
            };
        }

        #endregion FUNCTIONS

        #region PDF VARIABLES

        private async Task UploadPDF(InputFileChangeEventArgs e)
        {
            MultipartFormDataContent PDfFormDataContent = [];

            await ShowConfirmationBox();

            if (canceled == false)
            {
                foreach (var pdfbrwModel in e.GetMultipleFiles())
                {
                    long pdfSize = long.MaxValue;
                    var pdfFilename = pdfbrwModel.Name;
                    var pdfContent = pdfbrwModel.ContentType;
                    var pdfBuffer = new byte[pdfbrwModel.Size];

                    using (var stream = pdfbrwModel.OpenReadStream(pdfSize))
                    using (var memoryStream = new MemoryStream())
                    {
                        await stream.CopyToAsync(memoryStream);
                        pdfBuffer = memoryStream.ToArray();
                    }

                    if (pdfbrwModel.Name is null)
                    {
                        continue;
                    }
                    else
                    {
                        var chkfilenameexist = await EmpSvc.IsDocuFileNameExist(Obj.Verify_Id, pdfFilename!);
                        if (chkfilenameexist == 0)
                        {
                            var fileContent = new ByteArrayContent(pdfBuffer);
                            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(pdfContent);

                            PDfFormDataContent.Add(content: fileContent, name: "\"files\"", fileName: pdfFilename!);

                            DocumentT _model = new()
                            {
                                EmployeeNo = Obj.EmployeeNo,
                                Img_Filename = pdfFilename!,
                                Img_URL = "pdfURL",
                                Img_Contenttype = pdfContent,
                                Img_Date = DateTime.Now,
                                Img_Data = pdfBuffer,
                                Verify_Id = Obj.Verify_Id,
                                DivisionId = Obj.DivisionId,
                                LastName = Obj.LastName,
                                DepartmentId = Obj.DepartmentId,
                            };

                            await EmpSvc.CreateEmpDocument(_model); //SAVE DOCUMENT

                            fileContent.Dispose();
                        }
                        else
                        {
                            ToastSvc.ShowError($"{pdfFilename} file name already exist. Please rename the file.");
                            continue;
                        }
                    }
                }

                Documents = await EmpSvc.GetAllDocuments(Obj.Verify_Id);
            }
        }

        #endregion PDF VARIABLES

        #region UPDATE / UPLOAD IMAGE PROFILE

        private byte[]? NewImgBuffer { get; set; }
        private MultipartFormDataContent NewEmpImage = [];

        private async Task UpdateEmpImage(InputFileChangeEventArgs e)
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

            NewEmpImage.Add(content: fileContent, name: "\"files\"", fileName: ImgFileName);

            content.Dispose();
            fileContent.Dispose();

            await ShowConfirmationBox();

            if (canceled == false)
            {
                var isFilenameexist = await EmpSvc.IsDocuFileNameExist(Obj.Verify_Id, ImgFileName);
                if (isFilenameexist != 0)
                {
                    ToastSvc.ShowError("File name already exists. Please rename the file.");
                    return;
                }

                var imgobj = await EmpSvc.GetImageProfileModel(Obj.Verify_Id);

                if (imgobj != null)
                {
                    imgobj.Img_Filename = ImgFileName;
                    imgobj.Img_Contenttype = ImgContentType;
                    imgobj.Img_Data = NewImgBuffer;

                    await EmpSvc.UpdateEmpImage(imgobj);
                    EmployeeImage = $"data:image/*;base64,{Convert.ToBase64String(NewImgBuffer)}";
                }
                else
                {
                    EmpPictureT _model = new()
                    {
                        Verify_Id = Obj.Verify_Id,
                        Img_Filename = ImgFileName,
                        Img_Contenttype = ImgContentType,
                        Img_URL = "",
                        DivisionId = Obj.DivisionId,
                        LastName = Obj.LastName,
                        DepartmentId = Obj.DepartmentId,
                        Img_Data = NewImgBuffer,
                        Img_Date = DateTime.Now,
                        EmployeeNo = Obj.EmployeeNo
                    };
                    await EmpSvc.CreateEmpImage(_model);
                    EmployeeImage = $"data:image/*;base64,{Convert.ToBase64String(NewImgBuffer)}";
                }
            }
        }

        #endregion UPDATE / UPLOAD IMAGE PROFILE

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
                Modal = true,
                PrimaryAction = "Confirm",
                SecondaryAction = "Cancel",
                PreventDismissOnOverlayClick = true,
                TrapFocus = false,
            });
            var result = await dialog.Result;
            canceled = result.Cancelled;
        }

        private async Task ShowRemoveConfirmationBox()
        {
            var dialog = await DialogSvc.ShowMessageBoxAsync(new DialogParameters<MessageBoxContent>()
            {
                Modal = true,
                Content = new()
                {
                    Title = "Confirmation",
                    MarkupMessage = new MarkupString($"<div style='font-weight: 600;'>Are you sure you want to remove this?</div><div style='color: #ed213a;font-size: 12px;'>You can't undo this action.</div>"),
                    Icon = new Icons.Regular.Size24.QuestionCircle(),
                    IconColor = Color.Error,
                },
                PrimaryAction = "Confirm",
                SecondaryAction = "Cancel",
                PreventDismissOnOverlayClick = true,
                TrapFocus = false,
            });
            var result = await dialog.Result;
            canceled = result.Cancelled;
        }

        #endregion CONFIRMATION BOX
    }
}
