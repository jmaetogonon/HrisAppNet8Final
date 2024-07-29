using HrisAppNet8.Client.Pages.MasterDataP.SubPositionP;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.FluentUI.AspNetCore.Components;
using Microsoft.JSInterop;

namespace HrisAppNet8.Client.Pages.EmployeeP.EmployeesP
{
    public partial class Add_Employee : ComponentBase
    {
        private FluentWizard MyWizard = default!;
        private int WizardIndex = 0;

        //DTOs
        private Emp_PersonalDetailsDTO _personalDetailsDTO = new();

        private Emp_AddressDTO _addressDTO = new();

        public Emp_WorkDetailsDTO _workInfoDTO = new();

        private string displayAddress = "d-none";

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
            _addressDTO.EmerName = "a";
            _addressDTO.EmerRelationshipId = 1;
            _addressDTO.EmerAddress = "a";
            _addressDTO.EmerMobNum = "1";

            HandleDateHiredChanged();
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
        private List<EmpPictureT> FileList { get; set; } = [];

        public async Task uploadImage(InputFileChangeEventArgs e)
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
                var _removemodel = FileList.FirstOrDefault();
                FileList.Remove(_removemodel!);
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

                FileList.Add(_model);
                ImgBase64 = $"data:image/{ImgContentType};base64,{Convert.ToBase64String(ImgBuffer)}";

                content.Dispose();
                fileContent.Dispose();
            }
        }

        #endregion IMAGE VARIABLES
    }
}