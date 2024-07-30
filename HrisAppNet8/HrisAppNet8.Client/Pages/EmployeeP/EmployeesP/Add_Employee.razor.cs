using HrisAppNet8.Client.Pages.MasterDataP.SubPositionP;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.FluentUI.AspNetCore.Components;
using Microsoft.JSInterop;
using ShareLibrary.Models.EmployeeM;
using ShareLibrary.Models.EmployeeM.EducationM;
using ShareLibrary.Models.MasterDataM;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;

namespace HrisAppNet8.Client.Pages.EmployeeP.EmployeesP
{
    public partial class Add_Employee : ComponentBase
    {
        private FluentWizard MyWizard = default!;
        private int WizardIndex = 0;
        private bool isSaving;

        //DTOs
        private Emp_PersonalDetailsDTO _personalDetailsDTO = new();

        private Emp_AddressDTO _addressDTO = new();

        public Emp_WorkDetailsDTO _workInfoDTO = new();

        private string displayAddress = "d-none";

        #region EDUCATION VARIABLES
        public List<Emp_CollegeT> listOfCollege = [];
        public List<Emp_UndergraduateT> listOfUG = [];
        public List<Emp_OtherEducT> listOfOthers = [];
        public List<Emp_SecondaryT> listOfSecondary = [];
        public List<Emp_DoctorateT> listOfDoctorate = [];
        public List<Emp_PrimaryT> listOfPrimary = [];
        public List<Emp_MasteralT> listOfMasteral = [];
        public List<Emp_SeniorHST> listOfShs = [];

        public List<Emp_TrainingT> listOfTrainings = new();
        public List<Emp_LicenseT> listofLicense = new();
        public List<Emp_ProfBackgroundT> listofProfbg = new();

        public bool IsListaddshs;
        public bool IsListaddcoll;
        public bool IsListaddUG;
        public bool IsListaddmas;
        public bool IsListaddothers;
        public bool IsListadddoc;
        #endregion

        protected override async Task OnInitializedAsync()
        {
            TblCons.GENDERS = await StaticDataSvc.GetAllGender();
            TblCons.CIVILSTATUS = await StaticDataSvc.GetAllCivilStatus();
            TblCons.EMERRELATIONSHIPS = await StaticDataSvc.GetAllEmerRelationship();
            TblCons.AREAS = await AreaSvc.GetAllObj();
            TblCons.EMPLOYMENTSTATUS = await StaticDataSvc.GetAllEmploymentStatus();
            TblCons.DIVISIONS = await DivisionSvc.GetAllObj();
            TblCons.DEPARTMENTS = await DeptSvc.GetAllObj();
            TblCons.SECTIONS = await SectionSvc.GetAllObj();
            TblCons.POSITIONS = await PositionSvc.GetAllObj();
            TblCons.SUBPOSITIONS = await PositionSvc.GetAllSubPos();
            TblCons.RATETYPES = await StaticDataSvc.GetAllRateTypes();
            TblCons.CASHBONDS = await StaticDataSvc.GetAllCashbond();


            #region TEST DATA
            _personalDetailsDTO.FirstName = "a";
            _personalDetailsDTO.LastName = "a";
            _personalDetailsDTO.Nationality = "a";
            _personalDetailsDTO.MobileNumber = "1";
            _personalDetailsDTO.Email = "1";
            _personalDetailsDTO.Birthdate = DateTime.Today;
            _personalDetailsDTO.GenderId = 1;
            _personalDetailsDTO.CivilStatusId = 1;

            _addressDTO.PermanentAdd = "a";
            _addressDTO.PermanentCity = "a";
            _addressDTO.PermanentZipCode = "a";
            _addressDTO.PermanentCountry = "a";
            _addressDTO.PermanentProvince = "a";
            _addressDTO.CurrentAdd = "a";
            _addressDTO.CurrentCity = "a";
            _addressDTO.CurrentZipCode = "a";
            _addressDTO.CurrentCountry = "a";
            _addressDTO.CurrentProvince = "a";
            _addressDTO.EmerName = "a";
            _addressDTO.EmerRelationshipId = 1;
            _addressDTO.EmerAddress = "a";
            _addressDTO.EmerMobNum = "1";

            _workInfoDTO.EmployeeNo = "12";
            _workInfoDTO.AreaId = 1;
            _workInfoDTO.DivisionId = 2;
            _workInfoDTO.DepartmentId = 11;
            _workInfoDTO.PositionId = 2002;
            _workInfoDTO.RateTypeId = 1;
            _workInfoDTO.CashBondId = 1;
            _workInfoDTO.Rate = "1";
            #endregion

            HandleDateHiredChanged();
            AddNewEduc(1);
            AddNewEduc(2);
            AddNewEduc(3);
            AddNewEduc(4);
            AddNewEduc(5);
            AddNewEduc(6);
            AddNewEduc(7);
            AddNewEduc(8);
            AddNewEduc(9);
            AddNewEduc(10);
            AddNewEduc(11);
        }


        private async Task SaveEmployee()
        {
            isSaving = true;
            ToastSvc.ShowInfo("Saving. Please wait...");

            var verifyCode = DateTime.Now.ToString("yyyyMMddhhmmssfff");

            var _finalEmp = new EmployeeT()
            {
                Verify_Id = verifyCode,
                FirstName = _personalDetailsDTO.FirstName,
                LastName = _personalDetailsDTO.LastName,
                MiddleName = _personalDetailsDTO.MiddleName,
                Extension = _personalDetailsDTO.Extension,
                Height = _personalDetailsDTO.Height,
                Weight = _personalDetailsDTO.Weight,
                Birthdate = (DateTime)_personalDetailsDTO.Birthdate!,
                Age = _personalDetailsDTO.Age,
                Nationality = _personalDetailsDTO.Nationality,
                GenderId = _personalDetailsDTO.GenderId,
                CivilStatusId = _personalDetailsDTO.CivilStatusId,
                Religion = _personalDetailsDTO.Religion,
                MobileNumber = _personalDetailsDTO.MobileNumber,
                Email = _personalDetailsDTO.Email,
                EmerName = _addressDTO.EmerName,
                EmerRelationshipId = _addressDTO.EmerRelationshipId,
                EmerAddress = _addressDTO.EmerAddress,
                EmerMobNum = _addressDTO.EmerMobNum,
                EmployeeNo = _workInfoDTO.EmployeeNo,
                DateHired = _workInfoDTO.DateHired,
                EmploymentStatusId = _workInfoDTO.EmploymentStatusId,
                AreaId = _workInfoDTO.AreaId,
                DivisionId = _workInfoDTO.DivisionId,
                DepartmentId = _workInfoDTO.DepartmentId,
                SectionId = _workInfoDTO.SectionId,
                PositionId = _workInfoDTO.PositionId,
                StatusId = 1,
            };
            var FINALVERIFYID = await EmpSvc.CreateObj(_finalEmp); // SAVE EMPLOYEE

            var ADDEDEMPLOYEE = await EmpSvc.GetSingleObjByVerify(FINALVERIFYID);

            /*
            var _finalAddress = new Emp_AddressT()
            {
                Verify_Id = FINALVERIFYID,
                CurrentAdd = _addressDTO.CurrentAdd,
                CurrentCity = _addressDTO.CurrentCity,
                CurrentProvince = _addressDTO.CurrentProvince,
                CurrentZipCode = _addressDTO.CurrentZipCode,
                PermanentCountry = _addressDTO.PermanentCountry,
                PermanentAdd = _addressDTO.PermanentAdd,
                PermanentCity = _addressDTO.PermanentCity,
                PermanentProvince = _addressDTO.PermanentProvince,
                PermanentZipCode = _addressDTO.PermanentZipCode,
                CurrentCountry = _addressDTO.CurrentCountry,
            };
            await EmpSvc.CreateAddress(_finalAddress); // SAVE ADDRESS

            var _finalEmploymentDate = new Emp_EmploymentDateT()
            {
                Verify_Id = FINALVERIFYID,
                EmpmentStatusId = _workInfoDTO.EmploymentStatusId,
                ProbationStartDate = _workInfoDTO.ProbationStartDate,
                ProbationEndDate = _workInfoDTO.ProbationEndDate,
                CasualStartDate = _workInfoDTO.CasualStartDate,
                CasualEndDate = _workInfoDTO.CasualEndDate,
                RegularizationDate = _workInfoDTO.RegularizationDate,
                ResignationDate = _workInfoDTO.ResignationDate,
                FixedStartDate = _workInfoDTO.FixedStartDate,
                FixedEndDate = _workInfoDTO.FixedEndDate,
                ProjStartDate = _workInfoDTO.ProjStartDate,
                ProjEndDate = _workInfoDTO.ProjEndDate,
            };
            await EmpSvc.CreateEmploymentDate(_finalEmploymentDate); // SAVE EMPLOYMENT DATE

            var _finalPayroll = new Emp_PayrollT()
            {
                Verify_Id = FINALVERIFYID,
                Rate = _workInfoDTO.Rate,
                RateTypeId = _workInfoDTO.RateTypeId,
                CashbondId = _workInfoDTO.CashBondId,
                MealAllowance = _workInfoDTO.MealAllowance,
                BiometricID = _workInfoDTO.BiometricID,
                BankAcc = _workInfoDTO.BankAcc,
                TINNum = _personalDetailsDTO.TINNum,
                SSSNum = _personalDetailsDTO.SSSNum,
                PhilHealthNum = _personalDetailsDTO.PhilHealthNum,
                HDMFNum = _personalDetailsDTO.HDMFNum,
                RestDayId = 1,
                ScheduleTypeId = 1,
                Paytype = "",
            };
            await EmpSvc.CreatePayroll(_finalPayroll); //SAVE PAYROLL

            var _finalEmpPositionHistory = new Emp_PosHistoryT()
            {
                EmployeeId = ADDEDEMPLOYEE.Id,
                Verify_Id = FINALVERIFYID,
                NewAreaId = _finalEmp.AreaId,
                NewDivisionId = _finalEmp.DivisionId,
                NewDepartmentId = _finalEmp.DepartmentId,
                NewSectionId = _finalEmp.SectionId,
                NewPositionId = _finalEmp.PositionId,
                EmploymentStatusId = _finalEmp.EmploymentStatusId,
                newPositionCode = TblCons.SUBPOSITIONS.FirstOrDefault(e => e.Id == _finalEmp.PositionId)!.PosCode
            };
            await EmpSvc.CreatePosHistory(_finalEmpPositionHistory);
            */

            //UPDATE SUBPOSITION ------

            /*var _finalRateHistory = new Emp_RateHistoryT()
            {
                Rate = _workInfoDTO.Rate,
                DateStarted = DateTime.Now,
                EmployeeId = ADDEDEMPLOYEE.Id,
                EffectivityDate = _workInfoDTO.RateEffectivityDate,
                PositionId = _finalEmp.PositionId,
            };
            await EmpSvc.CreateRateHistory(_finalRateHistory); // SAVE RATE HISTORY

            var _generateEval = await EmpSvc.GenerateStatus(FINALVERIFYID, _finalEmp.DateHired, "Pending");
            await EmpSvc.CreateForEval(_generateEval); //SAVE FOR EVAL */


            foreach (var _item in ImageList)
            {
                EmpPictureT _model = new()
                {
                    EmployeeNo = _finalEmp.EmployeeNo,
                    Img_Filename = _item.Img_Filename,
                    Img_Contenttype = _item.Img_Contenttype,
                    Img_URL = _item.Img_URL,
                    DivisionId = _finalEmp.DivisionId,
                    LastName = _finalEmp.LastName,
                    DepartmentId = _finalEmp.DepartmentId,
                    Img_Data = _item.Img_Data,
                    Img_Date = DateTime.Now.Date,
                    Verify_Id = FINALVERIFYID,
                };
                await EmpSvc.CreateEmpImage(_model);
            }


            NavManager.NavigateTo("/employees");
            ToastSvc.ShowSuccess("Added Successfully.");
        }

        #region SUBMIT BUTTONS

        private async void SubmitPersonalDetails()
        {
            displayAddress = "d-block";
            await Task.Delay(50);
            await jsRuntime.InvokeVoidAsync("scrollToDiv");
        }

        private void SubmitAddress()
        {
            MyWizard.GoToStepAsync(WizardIndex + 1);
        }
        private void SubmitWorkData()
        {
            MyWizard.GoToStepAsync(WizardIndex + 1);
        }

        #endregion SUBMIT BUTTONS

        #region FUNCTIONS

        private void DepatmentSelectChanged()
        {
            _workInfoDTO.SectionId = 0;
            _workInfoDTO.PositionId = 0;
        }

        public void IsUsePermanentAddress(bool? love)
        {
            if (love != null && love is true)
            {
                _addressDTO.CurrentAdd = _addressDTO.PermanentAdd;
                _addressDTO.CurrentProvince = _addressDTO.PermanentProvince;
                _addressDTO.CurrentCity = _addressDTO.PermanentCity;
                _addressDTO.CurrentZipCode = _addressDTO.PermanentZipCode;
                _addressDTO.CurrentCountry = _addressDTO.PermanentCountry;
            }
            else
            {
                _addressDTO.CurrentAdd = "";
                _addressDTO.CurrentProvince = "";
                _addressDTO.CurrentCity = "";
                _addressDTO.CurrentZipCode = "";
                _addressDTO.CurrentCountry = "";
            }
        }

        public void CalculateAge()
        {
            DateTime currentDate = DateTime.Today;
            int age = currentDate.Year - _personalDetailsDTO.Birthdate!.Value.Year;

            if (_personalDetailsDTO.Birthdate > currentDate.AddYears(-age))
                age--;

            _personalDetailsDTO.Age = age;
        }

        private void HandleDateHiredChanged()
        {
            switch (_workInfoDTO.EmploymentStatusId)
            {
                case 1:
                    _workInfoDTO.RegularizationDate = _workInfoDTO.DateHired.AddMonths(6);
                    break;

                case 2:
                    _workInfoDTO.ProbationStartDate = DateTime.Today;
                    _workInfoDTO.ProbationEndDate = _workInfoDTO.ProbationStartDate.Value.AddMonths(3);
                    break;

                case 3:
                    _workInfoDTO.CasualStartDate = DateTime.Today;
                    _workInfoDTO.CasualEndDate = DateTime.Today;
                    break;

                case 4:
                    _workInfoDTO.FixedStartDate = DateTime.Today;
                    _workInfoDTO.FixedEndDate = DateTime.Today;
                    break;

                case 5:
                    _workInfoDTO.ProjStartDate = DateTime.Today;
                    _workInfoDTO.ProjEndDate = DateTime.Today;
                    break;
            }
            StateHasChanged();
        }

        #endregion FUNCTIONS

        #region EDUCATION FUNCTIONS
        public void AddNewEduc(int type)
        {
            switch (type)
            {
                case 1: // PRIMARY
                    listOfPrimary.Add(new Emp_PrimaryT { Verify_Id = _personalDetailsDTO.Verify_Id });
                    break;
                case 2: //SECONDARY
                    listOfSecondary.Add(new Emp_SecondaryT { Verify_Id = _personalDetailsDTO.Verify_Id });
                    break;
                case 3: //SHS
                    listOfShs.Add(new Emp_SeniorHST { Verify_Id = _personalDetailsDTO.Verify_Id });
                    break;
                case 4: //COLLEGE
                    listOfCollege.Add(new Emp_CollegeT { Verify_Id = _personalDetailsDTO.Verify_Id });
                    break;
                case 5: //UG
                    listOfUG.Add(new Emp_UndergraduateT { Verify_Id = _personalDetailsDTO.Verify_Id });
                    break;
                case 6: //MASTERAL
                    listOfMasteral.Add(new Emp_MasteralT { Verify_Id = _personalDetailsDTO.Verify_Id });
                    break;
                case 7: //DOCTORATE
                    listOfDoctorate.Add(new Emp_DoctorateT { Verify_Id = _personalDetailsDTO.Verify_Id });
                    break;
                case 8: //OTHERS
                    listOfOthers.Add(new Emp_OtherEducT { Verify_Id = _personalDetailsDTO.Verify_Id });
                    break;
                case 9: //LICENSE
                    listofLicense.Add(new Emp_LicenseT { Verify_Id = _personalDetailsDTO.Verify_Id });
                    break;
                case 10: //TRAININGS
                    listOfTrainings.Add(new Emp_TrainingT { Verify_Id = _personalDetailsDTO.Verify_Id });
                    break;
                case 11: //PROF BG
                    listofProfbg.Add(new Emp_ProfBackgroundT { Verify_Id = _personalDetailsDTO.Verify_Id });
                    break;
            }
        }
        public void RemoveNewEduc(int type)
        {
            switch (type)
            {
                case 1: // PRIMARY
                    listOfPrimary.RemoveAt(listOfPrimary.Count - 1);
                    break;
                case 2: //SECONDARY
                    listOfSecondary.RemoveAt(listOfSecondary.Count - 1);
                    break;
                case 3: //SHS
                    listOfShs.RemoveAt(listOfShs.Count - 1);
                    break;
                case 4: //COLLEGE
                    listOfCollege.RemoveAt(listOfCollege.Count - 1);
                    break;
                case 5: //UG
                    listOfUG.RemoveAt(listOfUG.Count - 1);
                    break;
                case 6: //MASTERAL
                    listOfMasteral.RemoveAt(listOfMasteral.Count - 1);
                    break;
                case 7: //DOCTORATE
                    listOfDoctorate.RemoveAt(listOfDoctorate.Count - 1);
                    break;
                case 8: //OTHERS
                    listOfOthers.RemoveAt(listOfOthers.Count - 1);
                    break;
                case 9: //LICENSE
                    listofLicense.RemoveAt(listofLicense.Count - 1);
                    break;
                case 10: //TRAININGS
                    listOfTrainings.RemoveAt(listOfTrainings.Count - 1);
                    break;
                case 11: //PROF BG
                    listofProfbg.RemoveAt(listofProfbg.Count - 1);
                    break;
            }
        }
        #endregion

        #region DIALOGS
        private async Task OpenAddPositionDialog()
        {
            var dialog = await DialogSvc.ShowDialogAsync<Add_SubPosition>(null!, new DialogParameters()
            {
                TrapFocus = true,
                Modal = true,
                Width = "550px",
                Height = "auto",
                PreventDismissOnOverlayClick = true,
            });

            DialogResult? result = await dialog.Result;
            if (result.Data is not null)
            {
                TblCons.SUBPOSITIONS = await PositionSvc.GetAllSubPos();
                ToastSvc.ShowSuccess("Added Successfully");
            }
        }
        #endregion

        #region IMAGE VARIABLES

        private string ImgBase64 = "./images/icons/avatarorimagepng.png";

        private FluentInputFile? myImgUploader = default!;
        private List<EmpPictureT> ImageList { get; set; } = [];

        public async Task UploadImage(InputFileChangeEventArgs e)
        {
            long imgSize = long.MaxValue;
            var IBrows = e.File;
            var ImgFileName = e.File.Name;
            var ImgContentType = e.File.ContentType;

            byte[] ImgBuffer;
            string ImageUrl;
            MultipartFormDataContent StoreImage = [];

            using (var stream = IBrows.OpenReadStream(imgSize))
            using (var memoryStream = new MemoryStream())
            {
                await stream.CopyToAsync(memoryStream);
                ImgBuffer = memoryStream.ToArray();
            }

            ImageUrl = $"data:{ImgContentType};base64,{Convert.ToBase64String(ImgBuffer)}";

            if (e.File.Name is null)
            {
                ImgBase64 = "./images/icons/insertpicture.png";
                return;
            }
            else
            {
                var _removemodel = ImageList.FirstOrDefault();
                ImageList.Remove(_removemodel!);
                using var content = new MultipartFormDataContent();
                var fileContent = new ByteArrayContent(ImgBuffer);
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(ImgContentType);

                StoreImage.Add(content: fileContent, name: "\"files\"", fileName: ImgFileName);

                EmpPictureT _model = new()
                {
                    EmployeeNo = string.Empty,
                    Img_Filename = ImgFileName,
                    Img_URL = ImageUrl,
                    Img_Contenttype = ImgContentType,
                    Img_Date = DateTime.Now,
                    Img_Data = ImgBuffer,
                };

                ImageList.Add(_model);
                ImgBase64 = $"data:image/{ImgContentType};base64,{Convert.ToBase64String(ImgBuffer)}";

                content.Dispose();
                fileContent.Dispose();
            }
        }

        #endregion IMAGE VARIABLES

        #region PDF VARIABLES
        private FluentInputFile? myPDFUploader = default!;
        private List<DocumentT> DocumentList { get; set; } = new();
        private MultipartFormDataContent PDfFormDataContent = new();

        private async Task UploadPDF(InputFileChangeEventArgs e)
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

                var pdfURL = $"data:{pdfContent};base64,{Convert.ToBase64String(pdfBuffer)}";

                if (pdfbrwModel.Name is null)
                {
                    return;
                }
                else
                {
                    var fileContent = new ByteArrayContent(pdfBuffer);
                    fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(pdfContent);

                    PDfFormDataContent.Add(content: fileContent, name: "\"files\"", fileName: pdfFilename);

                    DocumentT _model = new()
                    {
                        EmployeeNo = string.Empty,
                        Img_Filename = pdfFilename,
                        Img_URL = pdfURL,
                        Img_Contenttype = pdfContent,
                        Img_Date = DateTime.Now,
                        Img_Data = pdfBuffer,
                        Verify_Id = string.Empty,
                        DivisionId = 0,
                        DepartmentId = 0,
                        LastName = string.Empty,
                    };
                    DocumentList.Add(_model);

                    fileContent.Dispose();
                }
            }
        }
        #endregion
    }
}