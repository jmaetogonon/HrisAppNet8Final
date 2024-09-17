using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Security.Claims;

namespace HrisAppNet8.Client.GlobalService
{
#nullable disable

    public class GClaimService
    {
        private readonly AuthenticationStateProvider _authenticationStateProvider;

        public GClaimService(AuthenticationStateProvider authenticationStateProvider)
        {
            _authenticationStateProvider = authenticationStateProvider;
            OnLoadAuth();
        }

        //USER ID
        private int _id;

        public int User_Id
        {
            get => _id;
            set
            {
                _id = value;
            }
        }

        //USERNAME
        private string _username = string.Empty;

        public string Username
        {
            get => _username;
            set
            {
                _username = value;
            }
        }

        //ROLE
        private string _userrole = string.Empty;

        public string Role
        {
            get => _userrole;
            set
            {
                _userrole = value;
            }
        }

        //ROLE DESCRIPTION
        private string _userroleDesc = string.Empty;

        public string RoleDesc
        {
            get => _userroleDesc;
            set
            {
                _userroleDesc = value;
            }
        }

        //EMPLOYEE ID
        private int _empid;

        public int Emp_Id
        {
            get => _empid;
            set
            {
                _empid = value;
            }
        }

        //EMPLOYEE NAME
        private string _employeeName = string.Empty;

        public string EmployeeName
        {
            get => _employeeName;
            set
            {
                _employeeName = value;
            }
        }

        //DEPARTMENT
        private int _deptid;

        public int Dept_Id
        {
            get => _deptid;
            set
            {
                _deptid = value;
            }
        }

        //SUPERVISORY
        private string _isuspervisory = string.Empty;

        public string IsSupervisory
        {
            get => _isuspervisory;
            set
            {
                _isuspervisory = value;
            }
        }

        private async void OnLoadAuth()
        {
            var _authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            var user = _authState.User;

            if (user.Identity != null && user.Identity.IsAuthenticated)
            {
                var empidstring = user.Claims.FirstOrDefault(a => a.Type == ClaimTypes.Sid)?.Value;
                Emp_Id = empidstring != null ? Convert.ToInt32(empidstring) : 0;

                Username = user.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Name)?.Value ?? string.Empty;
                EmployeeName = user.Claims.FirstOrDefault(x => x.Type == ClaimTypes.GivenName)?.Value ?? string.Empty;
                Role = user.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Role)?.Value ?? string.Empty;
                RoleDesc = user.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Dns)?.Value ?? string.Empty;

                var userid = user.Claims.FirstOrDefault(a => a.Type == ClaimTypes.PrimarySid)?.Value;
                User_Id = userid != null ? Convert.ToInt32(userid) : 0;

                IsSupervisory = user.Claims.FirstOrDefault(x => x.Type == ClaimTypes.AuthorizationDecision)?.Value ?? string.Empty;

                var deptid = user.Claims.FirstOrDefault(a => a.Type == ClaimTypes.WindowsDeviceGroup)?.Value;
                Dept_Id = deptid != null ? Convert.ToInt32(deptid) : 0;
            }
        }

    }
}