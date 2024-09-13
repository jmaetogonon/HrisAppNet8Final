namespace HrisAppNet8.Client.Pages.AssetMonitoringP.EmployeeP
{
    public partial class Details_EmployeeAssets : ComponentBase
    {
        [Parameter] public int Id { get; set; }

        private EmployeeT Obj { get; set; } = new();

        private List<AssetMasterT> MyMainAssets = [];
        private List<AssetLicenseT> MyLicenseAssets = [];

        private string EmployeeImage = "";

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

            var EmployeeImageBuffer = await EmpSvc.GetImageByte(Obj.Verify_Id, Obj.GenderId);
            EmployeeImage = $"data:image/*;base64,{Convert.ToBase64String(EmployeeImageBuffer)}";


            MyMainAssets = await MainAssetSvc.GetAssetsByEmployee(Obj.Id);
            MyLicenseAssets = await LicenseAssSvc.GetAssetsByEmployee(Obj.Id);
        }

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

        #endregion FUNCTIONS
    }
}
