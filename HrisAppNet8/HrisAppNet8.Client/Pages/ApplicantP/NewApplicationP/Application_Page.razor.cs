using HrisAppNet8.Client.Pages.ApplicantP.NewApplicationP.Dialogs;
using ShareLibrary.Models.ApplicantM.AppEduc;
using ShareLibrary.Models.ApplicantM.AppFamily;
using ShareLibrary.Models.ApplicantM.DTOs;

namespace HrisAppNet8.Client.Pages.ApplicantP.NewApplicationP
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

        private string isauthorizedclass = "my-authorize-cbox";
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

            //applicantObjDTO.PositionApplied1 = "a";
            //applicantObjDTO.SourceOfApplication = "a";
            //applicantObjDTO.FirstName = "a";
            //applicantObjDTO.LastName = "a";
            //applicantObjDTO.Nationality = "a";
            //applicantObjDTO.MobileNumber = "1";
            //applicantObjDTO.Email = "1";
            //applicantObjDTO.Birthdate = new DateTime(1997, 01, 16);
            //CalculateAge();
            //applicantObjDTO.GenderId = 1;
            //applicantObjDTO.CivilStatusId = 1;
            //applicantObjDTO.PermanentAdd = "a";
            //applicantObjDTO.PermanentCity = "a";
            //applicantObjDTO.PermanentZipCode = "a";
            //applicantObjDTO.PermanentCountry = "a";
            //applicantObjDTO.PermanentProvince = "a";
            //applicantObjDTO.CurrentAdd = "a";
            //applicantObjDTO.CurrentCity = "a";
            //applicantObjDTO.CurrentZipCode = "a";
            //applicantObjDTO.CurrentCountry = "a";
            //applicantObjDTO.CurrentProvince = "a";
            //applicantObjDTO.EmerName = "a";
            //applicantObjDTO.EmerRelationshipId = 1;
            //applicantObjDTO.EmerAddress = "a";
            //applicantObjDTO.EmerMobNum = "1";
            //applicantObjDTO.MotherName = "1";
            //applicantObjDTO.MotherOccupation = "1";
            //applicantObjDTO.FatherOccupation = "1";
            //applicantObjDTO.FatherName = "1";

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


        private void SubmitPersonalDetails() => MyWizard.GoToStepAsync(WizardIndex + 1);


        #region OPEN DIALOGS

        private async Task OpenConfidentialityDialog()
        {
            var dialog = await DialogSvc.ShowDialogAsync<ConfidentialityWaiver_dialog>(null!, new DialogParameters()
            {
                Modal = true,
                PreventDismissOnOverlayClick = true,
            });
        }

        private async Task OpenSuccessDialog()
        {
            var dialog = await DialogSvc.ShowDialogAsync<SuccessReg_dialog>(null!, new DialogParameters()
            {
                Width = "300px",
                Modal = true,
                PreventDismissOnOverlayClick = true,
            });

            DialogResult? result = await dialog.Result;
            if (result.Data is not null)
            {
                NavManager.Refresh(true);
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

        public async Task SaveNewFamily(int type, string verid)
        {
            switch (type)
            {
                case 1: // SIBLING
                    var validRecords = listOfSiblings.Where(e => !string.IsNullOrEmpty(e.App_SiblingName)).ToList();
                    if (validRecords.Count == 0)
                        return;

                    foreach (var e in validRecords)
                    {
                        e.App_VerifyId = verid;
                        await ApplicantSvc.CreateSibling(e);
                    }
                    listOfSiblings.Clear();

                    break;

                case 2: //CHILDREN
                    var validChild = listOfChild.Where(e => !string.IsNullOrEmpty(e.App_ChildrenName)).ToList();
                    if (validChild.Count == 0)
                        return;

                    foreach (var e in validChild)
                    {
                        e.App_VerifyId = verid;
                        await ApplicantSvc.CreateChildren(e);
                    }
                    listOfChild.Clear();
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


        private async Task SaveEduc(int type, string verid)
        {
            switch (type)
            {
                case 1: // PRIMARY
                    var validRecords = listOfPrimary.Where(pri => !string.IsNullOrEmpty(pri.PriSchoolName) || !string.IsNullOrEmpty(pri.PriSchoolLoc)
                     || !string.IsNullOrEmpty(pri.PriAward) || !string.IsNullOrEmpty(pri.PriSchoolYear)).ToList();

                    if (validRecords.Count == 0)
                        return;

                    foreach (var pri in validRecords)
                    {
                        pri.Verify_Id = verid;
                        await AppEducSvc.CreatePrimary(pri);
                    }
                    listOfPrimary.Clear();
                    AddNewEduc(1);
                    break;

                case 2: //SECONDARY
                    var validSecodary = listOfSecondary.Where(sec => !string.IsNullOrEmpty(sec.SecSchoolName) || !string.IsNullOrEmpty(sec.SecSchoolLoc)
                   || !string.IsNullOrEmpty(sec.SecAward) || !string.IsNullOrEmpty(sec.SecSchoolYear)).ToList();
                    if (validSecodary.Count == 0)
                        return;

                    foreach (var sec in validSecodary)
                    {
                        sec.Verify_Id = verid;
                        await AppEducSvc.CreateSecondary(sec);
                    }

                    listOfSecondary.Clear();
                    AddNewEduc(2);
                    break;

                case 3: //SHS
                    var validShs = listOfShs.Where(shs => !string.IsNullOrEmpty(shs.ShsSchoolName) || !string.IsNullOrEmpty(shs.ShsSchoolLoc)
                    || !string.IsNullOrEmpty(shs.ShsAward) || !string.IsNullOrEmpty(shs.ShsSchoolYear)).ToList();
                    if (validShs.Count == 0)
                        return;

                    foreach (var shs in validShs)
                    {
                        shs.Verify_Id = verid;
                        await AppEducSvc.CreateSenior(shs);
                    }

                    listOfShs.Clear();
                    AddNewEduc(3);
                    break;

                case 4: //COLLEGE
                    var validCollege = listOfCollege.Where(coll => !string.IsNullOrEmpty(coll.CollSchoolName) || !string.IsNullOrEmpty(coll.CollSchoolLoc)
                   || !string.IsNullOrEmpty(coll.CollAward) || !string.IsNullOrEmpty(coll.CollSchoolYear) || !string.IsNullOrEmpty(coll.CollCourse)).ToList();
                    if (validCollege.Count == 0)
                        return;

                    foreach (var coll in validCollege)
                    {
                        coll.Verify_Id = verid;
                        await AppEducSvc.CreateCollege(coll);
                    }

                    listOfCollege.Clear();
                    AddNewEduc(4);
                    break;

                case 5: //UG
                    var validUG = listOfUG.Where(e => !string.IsNullOrEmpty(e.UGSchoolName) || !string.IsNullOrEmpty(e.UGSchoolLoc)
                    || !string.IsNullOrEmpty(e.UGAward) || !string.IsNullOrEmpty(e.UGSchoolYear)
                    || !string.IsNullOrEmpty(e.UGCourse)).ToList();

                    if (validUG.Count == 0)
                        return;

                    foreach (var item in validUG)
                    {
                        item.Verify_Id = verid;
                        await AppEducSvc.CreateUndergraduate(item);
                    }

                    listOfUG.Clear();
                    AddNewEduc(5);
                    break;

                case 6: //MASTERAL
                    var validMasteral = listOfMasteral.Where(mas => !string.IsNullOrEmpty(mas.MasSchoolName) || !string.IsNullOrEmpty(mas.MasSchoolLoc)
                    || !string.IsNullOrEmpty(mas.MasAward) || !string.IsNullOrEmpty(mas.MasSchoolYear)
                    || !string.IsNullOrEmpty(mas.MasCourse)).ToList();

                    if (validMasteral.Count == 0)
                        return;

                    foreach (var mas in validMasteral)
                    {
                        mas.Verify_Id = verid;
                        await AppEducSvc.CreateMasteral(mas);
                    }

                    listOfMasteral.Clear();
                    AddNewEduc(6);
                    break;

                case 7: //DOCTORATE
                    var validDoctorate = listOfDoctorate.Where(doc => !string.IsNullOrEmpty(doc.DocSchoolName) || !string.IsNullOrEmpty(doc.DocSchoolLoc)
                    || !string.IsNullOrEmpty(doc.DocAward) || !string.IsNullOrEmpty(doc.DocSchoolYear)
                    || !string.IsNullOrEmpty(doc.DocCourse)).ToList();

                    if (validDoctorate.Count == 0)
                        return;

                    foreach (var doc in validDoctorate)
                    {
                        doc.Verify_Id = verid;
                        await AppEducSvc.CreateDoctorate(doc);
                    }

                    listOfDoctorate.Clear();
                    AddNewEduc(7);
                    break;

                case 8: //OTHERS
                    var validothers = listOfOthers.Where(other => !string.IsNullOrEmpty(other.OthersSchoolType) || !string.IsNullOrEmpty(other.OthersSchoolName)
                   || !string.IsNullOrEmpty(other.OthersSchoolLoc) || !string.IsNullOrEmpty(other.OthersAward)
                   || !string.IsNullOrEmpty(other.OthersSchoolYear) || !string.IsNullOrEmpty(other.OthersCourse)).ToList();

                    if (validothers.Count == 0)
                        return;

                    foreach (var others in validothers)
                    {
                        others.Verify_Id = verid;
                        await AppEducSvc.CreateOtherEduc(others);
                    }

                    listOfOthers.Clear();
                    AddNewEduc(8);
                    break;

                case 9: //LICENSE
                    var validLicenses = listofLicense.Where(license =>
                    !string.IsNullOrEmpty(license.Examination) ||
                    !string.IsNullOrEmpty(license.Rating) ||
                    !string.IsNullOrEmpty(license.LicenseNo)).ToList();

                    if (validLicenses.Count == 0)
                        return;

                    foreach (var license in validLicenses)
                    {
                        license.Verify_Id = verid;
                        await AppEducSvc.CreateLicense(license);
                    }

                    listofLicense.Clear();
                    AddNewEduc(9);
                    break;

                case 10: //TRAININGS
                    var validtraining = listOfTrainings.Where(train => !string.IsNullOrEmpty(train.TrainingName)
                   || !string.IsNullOrEmpty(train.SponsorSpeaker)).ToList();
                    if (validtraining.Count == 0)
                        return;

                    foreach (var train in validtraining)
                    {
                        train.Verify_Id = verid;
                        await AppEducSvc.CreateTraining(train);
                    }

                    listOfTrainings.Clear();
                    AddNewEduc(10);
                    break;

                case 11: //PROF BG
                    var validBg = listofProfbg.Where(item => !string.IsNullOrEmpty(item.CompanyName)
                     || !string.IsNullOrEmpty(item.Position)).ToList();

                    if (validBg.Count == 0)
                        return;

                    foreach (var bg in validBg)
                    {
                        bg.Verify_Id = verid;
                        await AppEducSvc.CreateProfBg(bg);
                    }

                    listOfTrainings.Clear();
                    AddNewEduc(11);
                    break;
            }
        }
        #endregion

        #region PDF
        //private List<App_DocumentT> DocumentList { get; set; } = new();
        //private async Task UploadPDF(InputFileChangeEventArgs e)
        //{
        //    if (DocumentList.Count != 0)
        //    {
        //        DocumentList.Clear();
        //    }
        //    MultipartFormDataContent PDfFormDataContent = [];
        //    foreach (var pdfbrwModel in e.GetMultipleFiles())
        //    {
        //        long pdfSize = long.MaxValue;
        //        var pdfFilename = pdfbrwModel.Name;
        //        var pdfContent = pdfbrwModel.ContentType;
        //        var pdfBuffer = new byte[pdfbrwModel.Size];

        //        using (var stream = pdfbrwModel.OpenReadStream(pdfSize))
        //        using (var memoryStream = new MemoryStream())
        //        {
        //            await stream.CopyToAsync(memoryStream);
        //            pdfBuffer = memoryStream.ToArray();
        //        }

        //        var pdfURL = $"data:{pdfContent};base64,{Convert.ToBase64String(pdfBuffer)}";

        //        if (pdfbrwModel.Name is null)
        //        {
        //            return;
        //        }
        //        else
        //        {
        //            var fileContent = new ByteArrayContent(pdfBuffer);
        //            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(pdfContent);

        //            PDfFormDataContent.Add(content: fileContent, name: "\"files\"", fileName: pdfFilename);

        //            App_DocumentT _model = new()
        //            {
        //                Img_Filename = pdfFilename,
        //                Img_URL = pdfURL,
        //                Img_Contenttype = pdfContent,
        //                Img_Data = pdfBuffer,
        //                Verify_Id = string.Empty,
        //                LastName = string.Empty,
        //            };
        //            DocumentList.Add(_model);

        //            fileContent.Dispose();
        //        }
        //    }

        //}
        #endregion
    }
}