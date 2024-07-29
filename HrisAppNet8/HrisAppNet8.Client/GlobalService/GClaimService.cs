using Microsoft.AspNetCore.Components.Authorization;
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

        private string _username = string.Empty;

        public string Username
        {
            get => _username;
            set
            {
                _username = value;
            }
        }

        private string _userrole = string.Empty;

        public string Role
        {
            get => _userrole;
            set
            {
                _userrole = value;
            }
        }

        private string _userroleDesc = string.Empty;

        public string RoleDesc
        {
            get => _userroleDesc;
            set
            {
                _userroleDesc = value;
            }
        }

        private string _employeeName = string.Empty;

        public string EmployeeName
        {
            get => _employeeName;
            set
            {
                _employeeName = value;
            }
        }

        private int _id;

        public int User_Id
        {
            get => _id;
            set
            {
                _id = value;
            }
        }

        private int _empid;

        public int Emp_Id
        {
            get => _empid;
            set
            {
                _empid = value;
            }
        }
        private int _deptid;

        public int Dept_Id
        {
            get => _deptid;
            set
            {
                _deptid = value;
            }
        }

        private int _usersite;

        public int User_Site
        {
            get => _usersite;
            set
            {
                _usersite = value;
            }
        }

        private List<int> _usersitelist;

        public List<int> User_SiteList
        {
            get => _usersitelist;
            set
            {
                _usersitelist = value;
            }
        }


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
            var empidstring = _authState.User.Claims.FirstOrDefault(a => a.Type == ClaimTypes.Sid)!.Value;
            Emp_Id = Convert.ToInt32(empidstring);
            Username = _authState.User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Name)!.Value;
            //EmployeeName = _authState.User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Surname)!.Value;
            Role = _authState.User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Role)!.Value;
            //RoleDesc = _authState.User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.Gender)!.Value;

            //var userid = _authState.User.Claims.FirstOrDefault(a => a.Type == ClaimTypes.PrimarySid)?.Value;
            //User_Id = Convert.ToInt32(userid);

            //var siteslist = _authState.User.Claims.FirstOrDefault(a => a.Type == ClaimTypes.GroupSid)?.Value;
            //if (siteslist != null)
            //{
            //    User_SiteList = siteslist
            //        .Split(',')
            //        .Where(id => int.TryParse(id, out _)) // Ensure the string can be parsed to int
            //        .Select(int.Parse)                   // Convert to int
            //        .ToList();
            //}
            //else
            //{
            //    User_SiteList = [];
            //}

            //IsSupervisory = _authState.User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.WindowsSubAuthority)!.Value;

            //var deptid = _authState.User.Claims.FirstOrDefault(a => a.Type == ClaimTypes.WindowsDeviceGroup)?.Value;
            //Dept_Id = Convert.ToInt32(deptid);
        }
    }
}
