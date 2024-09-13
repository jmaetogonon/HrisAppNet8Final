using ShareLibrary.Models.SettingsM;

namespace ShareLibrary.Interfaces.ISettings.ForAttendance
{
    public interface IAttendanceSettings
    {
        #region BIO IP MODEL

        Task CreateObj(BioIPModel model);

        Task<BioIPModel> UpdateObj(BioIPModel model);

        Task<BioIPModel> DeleteObj(int id);

        Task<List<BioIPModel>> GetAllObj();

        Task<BioIPModel> GetSingleObj(int id);

        #endregion BIO IP MODEL

        //====================================================================================================================================================================

        #region EXTRACT LOGS

        Task CreateExtractLog(ExtractLogsModel model);

        Task<ExtractLogsModel> UpdateExtractLog(ExtractLogsModel model);

        Task<ExtractLogsModel> DeleteExtractLog(int id);

        Task<List<ExtractLogsModel>> GetAllExtractLog();

        Task<ExtractLogsModel> GetSingleExtractLog(int id);

        Task<ExtractLogsModel> GetExtractingCheckingModel();

        Task<int> GetExistExtract(string status);

        Task<int> CleanExtractLog();
        #endregion EXTRACT LOGS
    }
}