using ShareLibrary.Models.ApplicantM;
using ShareLibrary.Models.ApplicantM.AppFamily;
using ShareLibrary.Models.EmployeeM;
using ShareLibrary.Models.EmployeeM.EducationM;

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

        //====================================================================================================================================================================
        #region APP PDFS

        Task<string> CreateAppDocument(App_DocumentT model);

        Task<List<App_DocumentT>> GetAllDocuments(string verifyid);

        Task<byte[]> GetDocumentByte(string verCode, string filename);

        Task<int> IsDocuFileNameExist(string verCode, string fileName);

        #endregion EMP PDFS
        //====================================================================================================================================================================

        #region SIBLING

        Task CreateSibling(App_SiblingT model);

        Task<App_SiblingT> DeleteSibling(int id);

        Task<List<App_SiblingT>> GetSiblingByApp(string verid);

        #endregion SIBLING

        //====================================================================================================================================================================

        #region CHILDREN

        Task CreateChildren(App_ChildrenT model);

        Task<App_ChildrenT> DeleteChildren(int id);

        Task<List<App_ChildrenT>> GetChildrenByApp(string verid);

        #endregion SIBLING
    }
}