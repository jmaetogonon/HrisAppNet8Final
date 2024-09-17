using ShareLibrary.Models.ApplicantM;

namespace ShareLibrary.Interfaces.IApplicantM
{
    public interface IApplicant
    {
        #region APPLICANT

        Task<string> CreateObj(ApplicantT model);

        Task<ApplicantT> UpdateObj(ApplicantT model);

        Task<ApplicantT> DeleteObj(int id);

        Task<List<ApplicantT>> GetAllObj();

        Task<ApplicantT> GetSingleObj(int id);

        #endregion APPLICANT

        //====================================================================================================================================================================

        #region ADDRESS

        Task CreateAddress(App_AddressT model);

        Task<App_AddressT> UpdateAddress(App_AddressT model);

        Task<App_AddressT> DeleteAddress(int id);

        Task<App_AddressT> GetAllAddressByEmp(string verid);

        Task<App_AddressT> GetSingleAddress(int id);

        #endregion ADDRESS

        //====================================================================================================================================================================

        #region EMP IMAGE

        Task<App_PictureT> GetImageProfileModel(string verCode);

        Task<byte[]> GetImageByte(string verCode, int gender);

        Task<string> CreateAppImage(App_PictureT model);

        Task<App_PictureT> UpdateAppImage(App_PictureT model);

        #endregion EMP IMAGE
    }
}