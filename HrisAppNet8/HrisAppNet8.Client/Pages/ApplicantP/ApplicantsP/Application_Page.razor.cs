using HrisAppNet8.Client.Pages.ApplicantP.ApplicantsP.Dialogs;
using ShareLibrary.Models.ApplicantM.AppEduc;
using ShareLibrary.Models.ApplicantM.AppFamily;
using ShareLibrary.Models.ApplicantM.DTOs;

namespace HrisAppNet8.Client.Pages.ApplicantP.ApplicantsP
{
    public partial class Application_Page : ComponentBase
    {
        private FluentWizard MyWizard = default!;
        private int WizardIndex = 0;
        private bool isSaving;

        private ApplicantPersonalDataDTO applicantObjDTO = new();
        private App_OtherInfosT otherInfoObj = new();

        public List<App_SiblingT> listOfSiblings = [];
        public List<App_ChildrenT> listOfChild = [];

        #region EDUCATION VARIABLES

        public List<App_CollegeT> listOfCollege = [];
        public List<App_UndergraduateT> listOfUG = [];
        public List<App_OtherEducT> listOfOthers = [];
        public List<App_SecondaryT> listOfSecondary = [];
        public List<App_DoctorateT> listOfDoctorate = [];
        public List<App_PrimaryT> listOfPrimary = [];
        public List<App_MasteralT> listOfMasteral = [];
        public List<App_SeniorHST> listOfShs = [];

        public List<App_TrainingT> listOfTrainings = [];
        public List<App_LicenseT> listofLicense = [];
        public List<App_ProfBackgroundT> listofProfbg = [];

        public bool IsListaddshs;
        public bool IsListaddcoll;
        public bool IsListaddUG;
        public bool IsListaddmas;
        public bool IsListaddothers;
        public bool IsListadddoc;

        #endregion EDUCATION VARIABLES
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

            applicantObjDTO.PositionApplied1 = "a";
            applicantObjDTO.SourceOfApplication = "a";
            applicantObjDTO.FirstName = "a";
            applicantObjDTO.LastName = "a";
            applicantObjDTO.Nationality = "a";
            applicantObjDTO.MobileNumber = "1";
            applicantObjDTO.Email = "1";
            applicantObjDTO.Birthdate = new DateTime(1997, 01, 16);
            CalculateAge();
            applicantObjDTO.GenderId = 1;
            applicantObjDTO.CivilStatusId = 1;
            applicantObjDTO.PermanentAdd = "a";
            applicantObjDTO.PermanentCity = "a";
            applicantObjDTO.PermanentZipCode = "a";
            applicantObjDTO.PermanentCountry = "a";
            applicantObjDTO.PermanentProvince = "a";
            applicantObjDTO.CurrentAdd = "a";
            applicantObjDTO.CurrentCity = "a";
            applicantObjDTO.CurrentZipCode = "a";
            applicantObjDTO.CurrentCountry = "a";
            applicantObjDTO.CurrentProvince = "a";
            applicantObjDTO.EmerName = "a";
            applicantObjDTO.EmerRelationshipId = 1;
            applicantObjDTO.EmerAddress = "a";
            applicantObjDTO.EmerMobNum = "1";
            applicantObjDTO.MotherName = "1";
            applicantObjDTO.MotherOccupation = "1";
            applicantObjDTO.FatherOccupation = "1";
            applicantObjDTO.FatherName = "1";

            #endregion TEST DATA

            AddNewFamily(1);
            AddNewFamily(2);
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

        private bool isDialogShown = false;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender && !isDialogShown)
            {
                isDialogShown = true;
                await OpenConfidentialityDialog();
            }
        }

        #region OPEN DIALOGS

        private async Task OpenConfidentialityDialog()
        {
            var dialog = await DialogSvc.ShowDialogAsync<ConfidentialityWaiver_dialog>(null!, new DialogParameters()
            {
                Modal = true,
                PreventDismissOnOverlayClick = true,
            });

            DialogResult? result = await dialog.Result;
            if (result.Data is not null)
            {
            }
        }

        #endregion OPEN DIALOGS

        #region METHODS


        private void IsUsePermanentAddress(bool? love)
        {
            if (love != null && love is true)
            {
                applicantObjDTO.CurrentAdd = applicantObjDTO.PermanentAdd;
                applicantObjDTO.CurrentProvince = applicantObjDTO.PermanentProvince;
                applicantObjDTO.CurrentCity = applicantObjDTO.PermanentCity;
                applicantObjDTO.CurrentZipCode = applicantObjDTO.PermanentZipCode;
                applicantObjDTO.CurrentCountry = applicantObjDTO.PermanentCountry;
            }
            else
            {
                applicantObjDTO.CurrentAdd = "";
                applicantObjDTO.CurrentProvince = "";
                applicantObjDTO.CurrentCity = "";
                applicantObjDTO.CurrentZipCode = "";
                applicantObjDTO.CurrentCountry = "";
            }
        }

        public void CalculateAge()
        {
            DateTime currentDate = DateTime.Today;
            int age = currentDate.Year - applicantObjDTO.Birthdate!.Value.Year;

            if (applicantObjDTO.Birthdate > currentDate.AddYears(-age))
                age--;

            applicantObjDTO.Age = age;
        }

        #endregion METHODS

        #region FAMILY

        public void AddNewFamily(int type)
        {
            switch (type)
            {
                case 1: // SIBLING
                    listOfSiblings.Add(new App_SiblingT { App_VerifyId = applicantObjDTO.Verify_Id });
                    break;

                case 2: //CHILDREN
                    listOfChild.Add(new App_ChildrenT { App_VerifyId = applicantObjDTO.Verify_Id });
                    break;
            }
        }

        public void RemoveNewFamily(int type)
        {
            switch (type)
            {
                case 1: // SIBLING
                    listOfSiblings.RemoveAt(listOfSiblings.Count - 1);
                    break;

                case 2: //CHILDREN
                    listOfChild.RemoveAt(listOfChild.Count - 1);
                    break;
            }
        }

        #endregion FAMILY

        #region EDUCATION FUNCTIONS

        public void AddNewEduc(int type)
        {
            switch (type)
            {
                case 1: // PRIMARY
                    listOfPrimary.Add(new App_PrimaryT { Verify_Id = applicantObjDTO.Verify_Id });
                    break;

                case 2: //SECONDARY
                    listOfSecondary.Add(new App_SecondaryT { Verify_Id = applicantObjDTO.Verify_Id });
                    break;

                case 3: //SHS
                    listOfShs.Add(new App_SeniorHST { Verify_Id = applicantObjDTO.Verify_Id });
                    break;

                case 4: //COLLEGE
                    listOfCollege.Add(new App_CollegeT { Verify_Id = applicantObjDTO.Verify_Id });
                    break;

                case 5: //UG
                    listOfUG.Add(new App_UndergraduateT { Verify_Id = applicantObjDTO.Verify_Id });
                    break;

                case 6: //MASTERAL
                    listOfMasteral.Add(new App_MasteralT { Verify_Id = applicantObjDTO.Verify_Id });
                    break;

                case 7: //DOCTORATE
                    listOfDoctorate.Add(new App_DoctorateT { Verify_Id = applicantObjDTO.Verify_Id });
                    break;

                case 8: //OTHERS
                    listOfOthers.Add(new App_OtherEducT { Verify_Id = applicantObjDTO.Verify_Id });
                    break;

                case 9: //LICENSE
                    listofLicense.Add(new App_LicenseT { Verify_Id = applicantObjDTO.Verify_Id });
                    break;

                case 10: //TRAININGS
                    listOfTrainings.Add(new App_TrainingT { Verify_Id = applicantObjDTO.Verify_Id });
                    break;

                case 11: //PROF BG
                    listofProfbg.Add(new App_ProfBackgroundT { Verify_Id = applicantObjDTO.Verify_Id });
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
    }
}