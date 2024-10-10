using HrisAppNet8.Client.Pages.EmployeeP.EmployeesP.Panels;
using HrisAppNet8.Client.Pages.EmployeeP.EmployeesP.Panels.EducPanels;
using HrisAppNet8.Client.Pages.EmployeeP.EmployeesP.PDF;

namespace HrisAppNet8.Client.Pages.EmployeeP.EmployeesP
{
    public partial class Details_Employee : ComponentBase
    {
        [Parameter] public int Id { get; set; }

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

            Obj = await EmpSvc.GetSingleObj(Id);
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

        #region OPEN PANELS

        private IDialogReference? _dialog;

        private async Task OpenPersonalDataPanel()
        {
            Emp_PersonalDetailsDTO param = new()
            {
                Id = Obj.Id,
                Verify_Id = Obj.Verify_Id,
                FirstName = Obj.FirstName,
                LastName = Obj.LastName,
                MiddleName = Obj.MiddleName,
                Extension = Obj.Extension,
                MobileNumber = Obj.MobileNumber,
                Email = Obj.Email,
                Height = Obj.Height,
                Weight = Obj.Weight,
                Birthdate = Obj.Birthdate,
                Age = Obj.Age,
                Nationality = Obj.Nationality,
                GenderId = Obj.GenderId,
                CivilStatusId = Obj.CivilStatusId,
                Religion = Obj.Religion,
                SSSNum = PayrollObj.SSSNum,
                TINNum = PayrollObj.TINNum,
                PhilHealthNum = PayrollObj.PhilHealthNum,
                HDMFNum = PayrollObj.HDMFNum,
            };

            _dialog = await DialogSvc.ShowPanelAsync<PersonalData_drawer>(param, new DialogParameters<Emp_PersonalDetailsDTO>()
            {
                Content = param,
                Alignment = HorizontalAlignment.Right,
                Title = "Update",
                PrimaryAction = "Yes",
                SecondaryAction = "No",
                Width = "500px",
            });

            DialogResult result = await _dialog.Result;

            if (result.Cancelled)
            {
                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                Obj = await EmpSvc.GetSingleObj(Id); ;
                PayrollObj = await EmpSvc.GetAllPayrollByEmp(Obj.Verify_Id);
                ToastSvc.ShowSuccess("Updated Successfully");
            }
        }

        private async Task OpenAddressPanel()
        {
            Emp_AddressDTO param = new()
            {
                Id = AddressObj.Id,
                Verify_Id = AddressObj.Verify_Id,
                CurrentAdd = AddressObj.CurrentAdd,
                CurrentCity = AddressObj.CurrentCity,
                CurrentProvince = AddressObj.CurrentProvince,
                CurrentZipCode = AddressObj.CurrentZipCode,
                PermanentCountry = AddressObj.PermanentCountry,
                PermanentAdd = AddressObj.PermanentAdd,
                PermanentCity = AddressObj.PermanentCity,
                PermanentProvince = AddressObj.PermanentProvince,
                PermanentZipCode = AddressObj.PermanentZipCode,
                CurrentCountry = AddressObj.CurrentCountry,
                EmerName = Obj.EmerName,
                EmerRelationshipId = Obj.EmerRelationshipId,
                EmerAddress = Obj.EmerAddress,
                EmerMobNum = Obj.EmerMobNum,
            };

            _dialog = await DialogSvc.ShowPanelAsync<Address_drawer>(param, new DialogParameters<Emp_AddressDTO>()
            {
                Content = param,
                Alignment = HorizontalAlignment.Right,
                Title = "Update",
                PrimaryAction = "Yes",
                SecondaryAction = "No",
                Width = "500px",
            });

            DialogResult result = await _dialog.Result;

            if (result.Cancelled)
            {
                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                Obj = await EmpSvc.GetSingleObj(Id); ;
                AddressObj = await EmpSvc.GetAllAddressByEmp(Obj.Verify_Id);
                ToastSvc.ShowSuccess("Updated Successfully");
            }
        }

        private async Task OpenEmerPanel()
        {
            Emp_AddressDTO param = new()
            {
                Id = AddressObj.Id,
                Verify_Id = AddressObj.Verify_Id,
                CurrentAdd = AddressObj.CurrentAdd,
                CurrentCity = AddressObj.CurrentCity,
                CurrentProvince = AddressObj.CurrentProvince,
                CurrentZipCode = AddressObj.CurrentZipCode,
                PermanentCountry = AddressObj.PermanentCountry,
                PermanentAdd = AddressObj.PermanentAdd,
                PermanentCity = AddressObj.PermanentCity,
                PermanentProvince = AddressObj.PermanentProvince,
                PermanentZipCode = AddressObj.PermanentZipCode,
                CurrentCountry = AddressObj.CurrentCountry,
                EmerName = Obj.EmerName,
                EmerRelationshipId = Obj.EmerRelationshipId,
                EmerAddress = Obj.EmerAddress,
                EmerMobNum = Obj.EmerMobNum,
            };

            _dialog = await DialogSvc.ShowPanelAsync<EmerContact_drawer>(param, new DialogParameters<Emp_AddressDTO>()
            {
                Content = param,
                Alignment = HorizontalAlignment.Right,
                Title = "Update",
                PrimaryAction = "Yes",
                SecondaryAction = "No",
                Width = "500px",
            });

            DialogResult result = await _dialog.Result;

            if (result.Cancelled)
            {
                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                Obj = await EmpSvc.GetSingleObj(Id); ;
                ToastSvc.ShowSuccess("Updated Successfully");
            }
        }

        private async Task OpenAddEduc(string edtype)
        {
            DialogResult result;
            switch (edtype)
            {
                case "primary":
                    _dialog = await DialogSvc.ShowPanelAsync<Primary_drawer>(Obj, new DialogParameters<EmployeeT>()
                    {
                        Content = Obj,
                        Alignment = HorizontalAlignment.Right,
                        Title = "Add",
                        PrimaryAction = "Yes",
                        SecondaryAction = "No",
                        Width = "500px",
                    });

                    result = await _dialog.Result;

                    if (result.Data is not null)
                    {
                        EdPrimaries = await EducEmpSvc.GetPrimaryByEmp(Obj.Verify_Id); ;
                        ToastSvc.ShowSuccess("Added Successfully");
                    }
                    break;

                case "secondary":
                    _dialog = await DialogSvc.ShowPanelAsync<Secondary_drawer>(Obj, new DialogParameters<EmployeeT>()
                    {
                        Content = Obj,
                        Alignment = HorizontalAlignment.Right,
                        Title = "Add",
                        PrimaryAction = "Yes",
                        SecondaryAction = "No",
                        Width = "500px",
                    });

                    result = await _dialog.Result;

                    if (result.Data is not null)
                    {
                        EdSecondaries = await EducEmpSvc.GetSecondaryByEmp(Obj.Verify_Id); ;
                        ToastSvc.ShowSuccess("Added Successfully");
                    }
                    break;

                case "shs":
                    _dialog = await DialogSvc.ShowPanelAsync<Shs_drawer>(Obj, new DialogParameters<EmployeeT>()
                    {
                        Content = Obj,
                        Alignment = HorizontalAlignment.Right,
                        Title = "Add",
                        PrimaryAction = "Yes",
                        SecondaryAction = "No",
                        Width = "500px",
                    });

                    result = await _dialog.Result;

                    if (result.Data is not null)
                    {
                        EdShs = await EducEmpSvc.GetSeniorByEmp(Obj.Verify_Id); ;
                        ToastSvc.ShowSuccess("Added Successfully");
                    }
                    break;

                case "ug":
                    _dialog = await DialogSvc.ShowPanelAsync<Undergrad_drawer>(Obj, new DialogParameters<EmployeeT>()
                    {
                        Content = Obj,
                        Alignment = HorizontalAlignment.Right,
                        Title = "Add",
                        PrimaryAction = "Yes",
                        SecondaryAction = "No",
                        Width = "500px",
                    });

                    result = await _dialog.Result;

                    if (result.Data is not null)
                    {
                        EdUnderGrads = await EducEmpSvc.GetUndergraduateByEmp(Obj.Verify_Id); ;
                        ToastSvc.ShowSuccess("Added Successfully");
                    }
                    break;

                case "college":
                    _dialog = await DialogSvc.ShowPanelAsync<College_drawer>(Obj, new DialogParameters<EmployeeT>()
                    {
                        Content = Obj,
                        Alignment = HorizontalAlignment.Right,
                        Title = "Add",
                        PrimaryAction = "Yes",
                        SecondaryAction = "No",
                        Width = "500px",
                    });

                    result = await _dialog.Result;

                    if (result.Data is not null)
                    {
                        EdColleges = await EducEmpSvc.GetCollegeByEmp(Obj.Verify_Id);
                        ToastSvc.ShowSuccess("Added Successfully");
                    }
                    break;

                case "masteral":
                    _dialog = await DialogSvc.ShowPanelAsync<Masteral_drawer>(Obj, new DialogParameters<EmployeeT>()
                    {
                        Content = Obj,
                        Alignment = HorizontalAlignment.Right,
                        Title = "Add",
                        PrimaryAction = "Yes",
                        SecondaryAction = "No",
                        Width = "500px",
                    });

                    result = await _dialog.Result;

                    if (result.Data is not null)
                    {
                        EdMasters = await EducEmpSvc.GetMasteralByEmp(Obj.Verify_Id);
                        ToastSvc.ShowSuccess("Added Successfully");
                    }
                    break;

                case "doctor":
                    _dialog = await DialogSvc.ShowPanelAsync<Doctorate_drawer>(Obj, new DialogParameters<EmployeeT>()
                    {
                        Content = Obj,
                        Alignment = HorizontalAlignment.Right,
                        Title = "Add",
                        PrimaryAction = "Yes",
                        SecondaryAction = "No",
                        Width = "500px",
                    });

                    result = await _dialog.Result;

                    if (result.Data is not null)
                    {
                        EdDoctors = await EducEmpSvc.GetDoctorateByEmp(Obj.Verify_Id);
                        ToastSvc.ShowSuccess("Added Successfully");
                    }
                    break;

                case "other":
                    _dialog = await DialogSvc.ShowPanelAsync<Other_drawer>(Obj, new DialogParameters<EmployeeT>()
                    {
                        Content = Obj,
                        Alignment = HorizontalAlignment.Right,
                        Title = "Add",
                        PrimaryAction = "Yes",
                        SecondaryAction = "No",
                        Width = "500px",
                    });

                    result = await _dialog.Result;

                    if (result.Data is not null)
                    {
                        EdOthers = await EducEmpSvc.GetOtherEducByEmp(Obj.Verify_Id);
                        ToastSvc.ShowSuccess("Added Successfully");
                    }
                    break;

                case "prof":
                    _dialog = await DialogSvc.ShowPanelAsync<ProfBg_drawer>(Obj, new DialogParameters<EmployeeT>()
                    {
                        Content = Obj,
                        Alignment = HorizontalAlignment.Right,
                        Title = "Add",
                        PrimaryAction = "Yes",
                        SecondaryAction = "No",
                        Width = "500px",
                    });

                    result = await _dialog.Result;

                    if (result.Data is not null)
                    {
                        EdProfs = await EducEmpSvc.GetProfBgByEmp(Obj.Verify_Id);
                        ToastSvc.ShowSuccess("Added Successfully");
                    }
                    break;

                case "license":
                    _dialog = await DialogSvc.ShowPanelAsync<License_drawer>(Obj, new DialogParameters<EmployeeT>()
                    {
                        Content = Obj,
                        Alignment = HorizontalAlignment.Right,
                        Title = "Add",
                        PrimaryAction = "Yes",
                        SecondaryAction = "No",
                        Width = "500px",
                    });

                    result = await _dialog.Result;

                    if (result.Data is not null)
                    {
                        EdLicenses = await EducEmpSvc.GetLicenseByEmp(Obj.Verify_Id);
                        ToastSvc.ShowSuccess("Added Successfully");
                    }
                    break;

                case "training":
                    _dialog = await DialogSvc.ShowPanelAsync<Training_drawer>(Obj, new DialogParameters<EmployeeT>()
                    {
                        Content = Obj,
                        Alignment = HorizontalAlignment.Right,
                        Title = "Add",
                        PrimaryAction = "Yes",
                        SecondaryAction = "No",
                        Width = "500px",
                    });

                    result = await _dialog.Result;

                    if (result.Data is not null)
                    {
                        EdTrainings = await EducEmpSvc.GetTrainingByEmp(Obj.Verify_Id);
                        ToastSvc.ShowSuccess("Added Successfully");
                    }
                    break;

                default:
                    break;
            }
        }

        private async Task DeleteEduc(string edtype, int id)
        {
            await ShowRemoveConfirmationBox();
            if (canceled == false)
            {
                switch (edtype)
                {
                    case "primary":
                        await EducEmpSvc.DeletePrimary(id);
                        EdPrimaries = await EducEmpSvc.GetPrimaryByEmp(Obj.Verify_Id); ;
                        ToastSvc.ShowSuccess("Removed Successfully");
                        break;

                    case "secondary":
                        await EducEmpSvc.DeleteSecondary(id);
                        EdSecondaries = await EducEmpSvc.GetSecondaryByEmp(Obj.Verify_Id); ;
                        ToastSvc.ShowSuccess("Removed Successfully");
                        break;

                    case "shs":
                        await EducEmpSvc.DeleteSenior(id);
                        EdShs = await EducEmpSvc.GetSeniorByEmp(Obj.Verify_Id); ;
                        ToastSvc.ShowSuccess("Removed Successfully");
                        break;

                    case "ug":
                        await EducEmpSvc.DeleteUndergraduate(id);
                        EdUnderGrads = await EducEmpSvc.GetUndergraduateByEmp(Obj.Verify_Id); ;
                        ToastSvc.ShowSuccess("Removed Successfully");
                        break;

                    case "college":
                        await EducEmpSvc.DeleteCollege(id);
                        EdColleges = await EducEmpSvc.GetCollegeByEmp(Obj.Verify_Id);
                        ToastSvc.ShowSuccess("Removed Successfully");
                        break;

                    case "masteral":
                        await EducEmpSvc.DeleteMasteral(id);
                        EdMasters = await EducEmpSvc.GetMasteralByEmp(Obj.Verify_Id);
                        ToastSvc.ShowSuccess("Removed Successfully");
                        break;

                    case "doctor":
                        await EducEmpSvc.DeleteDoctorate(id);
                        EdDoctors = await EducEmpSvc.GetDoctorateByEmp(Obj.Verify_Id);
                        ToastSvc.ShowSuccess("Removed Successfully");
                        break;

                    case "other":
                        await EducEmpSvc.DeleteOtherEduc(id);
                        EdOthers = await EducEmpSvc.GetOtherEducByEmp(Obj.Verify_Id);
                        ToastSvc.ShowSuccess("Removed Successfully");
                        break;

                    case "prof":
                        await EducEmpSvc.DeleteProfBg(id);
                        EdProfs = await EducEmpSvc.GetProfBgByEmp(Obj.Verify_Id);
                        ToastSvc.ShowSuccess("Removed Successfully");
                        break;

                    case "license":
                        await EducEmpSvc.DeleteLicense(id);
                        EdLicenses = await EducEmpSvc.GetLicenseByEmp(Obj.Verify_Id);
                        ToastSvc.ShowSuccess("Removed Successfully");
                        break;

                    case "training":
                        await EducEmpSvc.DeleteTraining(id);
                        EdTrainings = await EducEmpSvc.GetTrainingByEmp(Obj.Verify_Id);
                        ToastSvc.ShowSuccess("Removed Successfully");
                        break;

                    default:
                        break;
                }
            }
        }

        private async Task OpenWorkInfoPanel()
        {
            var lastrate = await EmpSvc.GetLastHistoryWithoutDateEnded(Obj.Id);
            Emp_WorkDetailsDTO param = new()
            {
                Id = Obj.Id,
                Verify_Id = Obj.Verify_Id,
                EmployeeNo = Obj.EmployeeNo,
                BiometricID = PayrollObj.BiometricID,
                DateHired = Obj.DateHired,
                EmploymentStatusId = Obj.EmploymentStatusId,
                AreaId = Obj.AreaId,
                DivisionId = Obj.DivisionId,
                DepartmentId = Obj.DepartmentId,
                SectionId = Obj.SectionId,
                SubPositionId = Obj.SubPositionId,
                StatusId = Obj.StatusId,
                DateInactiveStatus = Obj.DateInactiveStatus,
                ProbationStartDate = EmploymentDateObj.ProbationStartDate,
                ProbationEndDate = EmploymentDateObj.ProbationEndDate,
                CasualStartDate = EmploymentDateObj.CasualStartDate,
                CasualEndDate = EmploymentDateObj.CasualEndDate,
                RegularizationDate = EmploymentDateObj.RegularizationDate,
                ResignationDate = EmploymentDateObj.ResignationDate,
                FixedStartDate = EmploymentDateObj.FixedStartDate,
                FixedEndDate = EmploymentDateObj.FixedEndDate,
                ProjStartDate = EmploymentDateObj.ProjStartDate,
                ProjEndDate = EmploymentDateObj.ProjEndDate,
                Rate = lastrate.Rate,
                RateEffectivityDate = (DateTime)lastrate.EffectivityDate!,
                RateTypeId = PayrollObj.RateTypeId,
                CashBondId = PayrollObj.CashbondId,
                MealAllowance = PayrollObj.MealAllowance,
                BankAcc = PayrollObj.BankAcc,
            };

            _dialog = await DialogSvc.ShowPanelAsync<WorkInfo_drawer>(param, new DialogParameters<Emp_WorkDetailsDTO>()
            {
                Content = param,
                Alignment = HorizontalAlignment.Right,
                Title = "Update",
                PrimaryAction = "Yes",
                SecondaryAction = "No",
                Width = "500px",
            });

            DialogResult result = await _dialog.Result;

            if (result.Cancelled)
            {
                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                Obj = await EmpSvc.GetSingleObj(Id);
                PayrollObj = await EmpSvc.GetAllPayrollByEmp(Obj.Verify_Id);
                EmploymentDateObj = await EmpSvc.GetAllEmploymentDateByEmp(Obj.Verify_Id);

                MyPosHistories = await EmpSvc.GetAllPosHistoryByEmp(Obj.Verify_Id);

                ToastSvc.ShowSuccess("Updated Successfully");
            }
        }

        private async Task OpenCompensationPanel()
        {
            var lastrate = await EmpSvc.GetLastHistoryWithoutDateEnded(Obj.Id);
            Emp_WorkDetailsDTO param = new()
            {
                Id = Obj.Id,
                Verify_Id = Obj.Verify_Id,
                EmployeeNo = Obj.EmployeeNo,
                BiometricID = PayrollObj.BiometricID,
                DateHired = Obj.DateHired,
                EmploymentStatusId = Obj.EmploymentStatusId,
                AreaId = Obj.AreaId,
                DivisionId = Obj.DivisionId,
                DepartmentId = Obj.DepartmentId,
                SectionId = Obj.SectionId,
                SubPositionId = Obj.SubPositionId,
                StatusId = Obj.StatusId,
                DateInactiveStatus = Obj.DateInactiveStatus,
                ProbationStartDate = EmploymentDateObj.ProbationStartDate,
                ProbationEndDate = EmploymentDateObj.ProbationEndDate,
                CasualStartDate = EmploymentDateObj.CasualStartDate,
                CasualEndDate = EmploymentDateObj.CasualEndDate,
                RegularizationDate = EmploymentDateObj.RegularizationDate,
                ResignationDate = EmploymentDateObj.ResignationDate,
                FixedStartDate = EmploymentDateObj.FixedStartDate,
                FixedEndDate = EmploymentDateObj.FixedEndDate,
                ProjStartDate = EmploymentDateObj.ProjStartDate,
                ProjEndDate = EmploymentDateObj.ProjEndDate,
                Rate = lastrate.Rate,
                RateEffectivityDate = (DateTime)lastrate.EffectivityDate!,
                RateTypeId = PayrollObj.RateTypeId,
                CashBondId = PayrollObj.CashbondId,
                MealAllowance = PayrollObj.MealAllowance,
                BankAcc = PayrollObj.BankAcc,
            };

            _dialog = await DialogSvc.ShowPanelAsync<CompensationPkg_drawer>(param, new DialogParameters<Emp_WorkDetailsDTO>()
            {
                Content = param,
                Alignment = HorizontalAlignment.Right,
                Title = "Update",
                PrimaryAction = "Yes",
                SecondaryAction = "No",
                Width = "500px",
            });

            DialogResult result = await _dialog.Result;

            if (result.Cancelled)
            {
                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                PayrollObj = await EmpSvc.GetAllPayrollByEmp(Obj.Verify_Id);
                ToastSvc.ShowSuccess("Updated Successfully");
            }
        }

        private async Task OpenAddPositionHistoryPanel()
        {
            _dialog = await DialogSvc.ShowPanelAsync<AddPositionHistory_drawer>(Obj, new DialogParameters<EmployeeT>()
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
                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                MyPosHistories = await EmpSvc.GetAllPosHistoryByEmp(Obj.Verify_Id);
                ToastSvc.ShowSuccess("Added Successfully");
            }
        }

        private async Task OpenUpdatePosHistoryPanel(Emp_PosHistoryT obj)
        {
            _dialog = await DialogSvc.ShowPanelAsync<UpdatePosHistory_drawer>(obj, new DialogParameters<Emp_PosHistoryT>()
            {
                Content = obj,
                Alignment = HorizontalAlignment.Right,
                Title = "Update",
                PrimaryAction = "Yes",
                SecondaryAction = "No",
                Width = "500px",
            });

            DialogResult result = await _dialog.Result;

            if (result.Cancelled)
            {
                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                MyPosHistories = await EmpSvc.GetAllPosHistoryByEmp(Obj.Verify_Id);
                ToastSvc.ShowSuccess("Updated Successfully");
            }
        }

        private async Task DeletePosHistory(Emp_PosHistoryT obj)
        {
            await ShowRemoveConfirmationBox();
            if (canceled == false)
            {
                await EmpSvc.DeletePosHistory(obj.Id);

                await UserSvc.CreateAuditlog(ClaimCons.Emp_Id, TokenC.DELETE_AUDIT, TokenC.MODELTYPE_AUDIT, "Employee/Position");

                MyPosHistories = await EmpSvc.GetAllPosHistoryByEmp(Obj.Verify_Id);
                ToastSvc.ShowSuccess("Removed Successfully");
            }
        }

        private async Task OpenAddRateHistoryPanel()
        {
            TblCons.EmployeeRateHistory.Clear();
            TblCons.EmployeeRateHistory = await EmpSvc.GetAllRateHistoryByEmp(Obj.Id);

            _dialog = await DialogSvc.ShowPanelAsync<AddRateHistory_drawer>(Obj, new DialogParameters<EmployeeT>()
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
                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                MyRateHistories = await EmpSvc.GetAllRateHistoryByEmp(Obj.Id);
                ToastSvc.ShowSuccess("Added Successfully");
            }
        }

        private async Task OpenUpdateRateHistoryPanel()
        {
            var lastrate = await EmpSvc.GetLastHistoryWithoutDateEnded(Obj.Id);
            Emp_RateHistoryDTO param = new()
            {
                Id = lastrate.Id,
                Rate = lastrate.Rate,
                EffectivityDate = lastrate.EffectivityDate,
                EffEndDate = lastrate.EffEndDate,
                EmployeeId = lastrate.EmployeeId,
                PositionId = lastrate.PositionId,
            };

            TblCons.EmployeeRateHistory.Clear();
            TblCons.EmployeeRateHistory = await EmpSvc.GetAllRateHistoryByEmp(Obj.Id);

            _dialog = await DialogSvc.ShowPanelAsync<UpdateRateHistory_drawer>(param, new DialogParameters<Emp_RateHistoryDTO>()
            {
                Content = param,
                Alignment = HorizontalAlignment.Right,
                Title = "Update",
                PrimaryAction = "Yes",
                SecondaryAction = "No",
                Width = "500px",
            });

            DialogResult result = await _dialog.Result;

            if (result.Cancelled)
            {
                StateHasChanged();
                return;
            }

            if (result.Data is not null)
            {
                MyRateHistories = await EmpSvc.GetAllRateHistoryByEmp(Obj.Id);
                ToastSvc.ShowSuccess("Updated Successfully");
            }
        }

        private async Task DeleteRateHistory(Emp_RateHistoryT obj)
        {
            await ShowRemoveConfirmationBox();
            if (canceled == false)
            {
                await EmpSvc.DeleteRateHistory(obj.Id); 
                
                await UserSvc.CreateAuditlog(ClaimCons.Emp_Id, TokenC.DELETE_AUDIT, TokenC.MODELTYPE_AUDIT, "Employee/Rate");

                MyRateHistories = await EmpSvc.GetAllRateHistoryByEmp(Obj.Id);
                ToastSvc.ShowSuccess("Removed Successfully");
            }
        }

        #endregion OPEN PANELS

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