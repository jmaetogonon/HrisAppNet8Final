using ShareLibrary.Interfaces.IAssetMonitoring;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.AssetMonitoringS
{
    public class ConsumableAssetService(HttpClient http) : IConsumableAsset
    {
        private readonly HttpClient http = http;

        #region CONSUMABLES

        public async Task CreateObj(ConsumablesT model)
        {
            await http.PostAsJsonAsync("api/ConsumableAsset/Create-Obj", model);
        }

        public async Task<ConsumablesT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/ConsumableAsset/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<ConsumablesT>();
            return response!;
        }

        public async Task<List<ConsumablesT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/ConsumableAsset/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<ConsumablesT>>();
            return response!;
        }

        public async Task<ConsumablesT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/ConsumableAsset/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<ConsumablesT>();
            return response!;
        }

        public async Task<int> GetLastCode(int cat, int subcat)
        {
            var obj = await http.GetAsync($"api/ConsumableAsset/GetLastCode?cat={cat}&subcat={subcat}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<ConsumablesT> UpdateObj(ConsumablesT model)
        {
            var obj = await http.PutAsJsonAsync($"api/ConsumableAsset/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<ConsumablesT>();
            return response!;
        }

        #endregion CONSUMABLES

        #region IMAGE

        public async Task<int> IsFileNameExist(string jmcode, string fileName)
        {
            var obj = await http.GetAsync($"api/ConsumableAsset/IsFileNameExist?jmcode={jmcode}&fileName={fileName}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<ConsumableImageT> GetImageProfileModel(string jmcode)
        {
            var obj = await http.GetAsync($"api/ConsumableAsset/GetImageProfileModel?jmcode={jmcode}");
            var response = await obj.Content.ReadFromJsonAsync<ConsumableImageT>();
            return response!;
        }

        public async Task<List<ConsumableImageT>> GetImagesModelByAsset(string jmcode)
        {
            var obj = await http.GetAsync($"api/ConsumableAsset/GetImagesModelByAsset?jmcode={jmcode}");
            var response = await obj.Content.ReadFromJsonAsync<List<ConsumableImageT>>();
            return response!;
        }

        public async Task<byte[]> GetImageByte(string jmcode)
        {
            var obj = await http.GetAsync($"api/ConsumableAsset/GetImageByte?jmcode={jmcode}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        public async Task<byte[]> GetImageProfileByte(string jmcode)
        {
            var obj = await http.GetAsync($"api/ConsumableAsset/GetImageProfileByte?jmcode={jmcode}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        public async Task<byte[]> GetImageByteByFilename(string jmcode, string filename)
        {
            var obj = await http.GetAsync($"api/ConsumableAsset/GetImageByteByFilename?jmcode={jmcode}&filename={filename}");
            var response = await obj.Content.ReadFromJsonAsync<byte[]>();
            return response!;
        }

        public async Task<string> CreateAssetImage(ConsumableImageT model)
        {
            var obj = await http.PostAsJsonAsync("api/ConsumableAsset/CreateAssetImage", model);
            var response = await obj.Content.ReadFromJsonAsync<string>();
            return response!;
        }

        public async Task<ConsumableImageT> UpdateAssetImage(ConsumableImageT model)
        {
            var obj = await http.PutAsJsonAsync($"api/ConsumableAsset/UpdateAssetImage", model);
            var response = await obj.Content.ReadFromJsonAsync<ConsumableImageT>();
            return response!;
        }

        public async Task<ConsumableImageT> DeleteAssetImage(int id)
        {
            var obj = await http.DeleteAsync($"api/ConsumableAsset/DeleteAssetImage?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<ConsumableImageT>();
            return response!;
        }

        #endregion IMAGE

        #region REMARKS

        public async Task CreateRemark(ConsumableRemarksT model)
        {
            await http.PostAsJsonAsync("api/ConsumableAsset/Create-Remark", model);
        }

        public async Task<ConsumableRemarksT> DeleteRemark(int id)
        {
            var obj = await http.DeleteAsync($"api/ConsumableAsset/Delete-Remark?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<ConsumableRemarksT>();
            return response!;
        }

        public async Task<List<ConsumableRemarksT>> GetAllRemark(string poscode)
        {
            var obj = await http.GetAsync($"api/ConsumableAsset/All-Remark?poscode={poscode}");
            var response = await obj.Content.ReadFromJsonAsync<List<ConsumableRemarksT>>();
            return response!;
        }

        public async Task<int> GetExistRemark(string vercode)
        {
            var obj = await http.GetAsync($"api/ConsumableAsset/Exist-Remark?vercode={vercode}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<ConsumableRemarksT> UpdateRemark(ConsumableRemarksT model)
        {
            var obj = await http.PutAsJsonAsync($"api/ConsumableAsset/Update-Remark", model);
            var response = await obj.Content.ReadFromJsonAsync<ConsumableRemarksT>();
            return response!;
        }

        #endregion REMARKS

        #region TRANSACTIONS

        public async Task CreateTransaction(Cons_TransactionT model)
        {
            await http.PostAsJsonAsync("api/ConsumableAsset/Create-Transaction", model);
        }

        public async Task<Cons_TransactionT> DeleteTransaction(int id)
        {
            var obj = await http.DeleteAsync($"api/ConsumableAsset/Delete-Transaction?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Cons_TransactionT>();
            return response!;
        }

        public async Task<List<Cons_TransactionT>> GetAllTransaction()
        {
            var obj = await http.GetAsync("api/ConsumableAsset/All-Transaction");
            var response = await obj.Content.ReadFromJsonAsync<List<Cons_TransactionT>>();
            return response!;
        }

        public async Task<List<Cons_TransactionT>> GetTransactionById(int id)
        {
            var obj = await http.GetAsync($"api/ConsumableAsset/GetTransactionById?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<List<Cons_TransactionT>>();
            return response!;
        }

        public async Task<Cons_TransactionT> GetSingleTransaction(int id)
        {
            var obj = await http.GetAsync($"api/ConsumableAsset/Single-Transaction?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<Cons_TransactionT>();
            return response!;
        }

        public async Task<Cons_TransactionT> UpdateTransaction(Cons_TransactionT model)
        {
            var obj = await http.PutAsJsonAsync($"api/ConsumableAsset/Update-Transaction", model);
            var response = await obj.Content.ReadFromJsonAsync<Cons_TransactionT>();
            return response!;
        }

        public async Task<int> GetLastTransactionCode()
        {
            var obj = await http.GetAsync($"api/ConsumableAsset/GetLastTransactionCode");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        #endregion TRANSACTIONS
    }
}
