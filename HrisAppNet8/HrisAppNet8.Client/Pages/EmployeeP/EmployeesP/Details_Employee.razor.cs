using Microsoft.AspNetCore.Components;

namespace HrisAppNet8.Client.Pages.EmployeeP.EmployeesP
{
    public partial class Details_Employee : ComponentBase
    {
        [Parameter] public int Id { get; set; }

        private EmployeeT Obj { get; set; } = new();
        private Emp_AddressT AddressObj = new();
        private Emp_PayrollT PayrollObj = new();

        private string EmployeeImage = "";

        private string _pHealthHolder = "●●●●●●●●●", _pagIbigHolder = "●●●●●●●●●", _sssHolder = "●●●●●●●●●", _tinHolder = "●●●●●●●●●", _rateholder = "●●●●●●●●●";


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

            Obj = await EmpSvc.GetSingleObj(Id); ;
            AddressObj = await EmpSvc.GetAllAddressByEmp(Obj.Verify_Id);
            PayrollObj = await EmpSvc.GetAllPayrollByEmp(Obj.Verify_Id);


            var EmployeeImageBuffer = await EmpSvc.GetImageByte(Obj.Verify_Id, Obj.GenderId);
            EmployeeImage = $"data:image/*;base64,{Convert.ToBase64String(EmployeeImageBuffer)}";

            if (ClaimCons.Role == "CadAdmin")
            {
                var lastrate = await EmpSvc.GetLastHistoryWithoutDateEnded(Obj.Id);
                _pHealthHolder = PayrollObj.PhilHealthNum; _pagIbigHolder = PayrollObj.HDMFNum; _sssHolder = PayrollObj.SSSNum; _tinHolder = PayrollObj.TINNum; _rateholder = lastrate.Rate;
            }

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