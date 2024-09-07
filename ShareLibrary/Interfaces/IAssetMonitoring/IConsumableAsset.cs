using ShareLibrary.Models.AssetMonitoringM.Consumable;

namespace ShareLibrary.Interfaces.IAssetMonitoring
{
    public interface IConsumableAsset
    {
        #region CONSUMABLES

        Task CreateObj(ConsumablesT model);

        Task<ConsumablesT> UpdateObj(ConsumablesT model);

        Task<ConsumablesT> DeleteObj(int id);

        Task<List<ConsumablesT>> GetAllObj();

        Task<ConsumablesT> GetSingleObj(int id);

        Task<int> GetLastCode(int cat, int subcat);

        #endregion CONSUMABLES

        #region REMARKS

        Task CreateRemark(ConsumableRemarksT model);

        Task<ConsumableRemarksT> UpdateRemark(ConsumableRemarksT model);

        Task<ConsumableRemarksT> DeleteRemark(int id);

        Task<List<ConsumableRemarksT>> GetAllRemark(string code);

        Task<int> GetExistRemark(string vercode);

        #endregion REMARKS

        #region TRANSACTION

        Task CreateTransaction(Cons_TransactionT model);

        Task<Cons_TransactionT> UpdateTransaction(Cons_TransactionT model);

        Task<Cons_TransactionT> DeleteTransaction(int id);

        Task<List<Cons_TransactionT>> GetAllTransaction();

        Task<List<Cons_TransactionT>> GetTransactionById(int id);

        Task<Cons_TransactionT> GetSingleTransaction(int id);

        Task<int> GetLastTransactionCode();


        #endregion TRANSACTION

        #region IMAGES

        Task<int> IsFileNameExist(string jmcode, string fileName);

        Task<ConsumableImageT> GetImageProfileModel(string jmcode);

        Task<List<ConsumableImageT>> GetImagesModelByAsset(string jmcode);

        Task<byte[]> GetImageByte(string jmcode);

        Task<byte[]> GetImageProfileByte(string jmcode);

        Task<byte[]> GetImageByteByFilename(string jmcode, string filename);

        Task<string> CreateAssetImage(ConsumableImageT model);

        Task<ConsumableImageT> UpdateAssetImage(ConsumableImageT model);

        Task<ConsumableImageT> DeleteAssetImage(int id);

        #endregion IMAGES

    }
}
