using ShareLibrary.Interfaces.IMasterData;
using ShareLibrary.Models.MasterDataM;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.MasterDataS
{
    public class PositionService(HttpClient http) : IPosition
    {
        private readonly HttpClient http = http;

        #region POSITION
        public async Task CreateObj(PositionT model)
        {
            await http.PostAsJsonAsync("api/Position/Create-Obj", model);
        }

        public async Task<PositionT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/Position/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<PositionT>();
            return response!;
        }

        public async Task<List<PositionT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/Position/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<PositionT>>();
            return response!;
        }

        public async Task<PositionT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/Position/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<PositionT>();
            return response!;
        }
        public async Task<PositionT> GetSingleObjByEmpId(int id)
        {
            var obj = await http.GetAsync($"api/Position/GetSingleObjByEmpId?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<PositionT>();
            return response!;
        }

        public async Task<PositionT> UpdateObj(PositionT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Position/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<PositionT>();
            return response!;
        }
        #endregion


        #region MP EXTERNAL
        public async Task CreateMPExternal(PosMPExternalT model)
        {
            await http.PostAsJsonAsync("api/Position/Create-MPExternal", model);
        }

        public async Task<PosMPExternalT> DeleteMPExternal(int id)
        {
            var obj = await http.DeleteAsync($"api/Position/Delete-MPExternal?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<PosMPExternalT>();
            return response!;
        }

        public async Task<List<PosMPExternalT>> GetAllMPExternal()
        {
            var obj = await http.GetAsync("api/Position/All-MPExternal");
            var response = await obj.Content.ReadFromJsonAsync<List<PosMPExternalT>>();
            return response!;
        }

        public async Task<PosMPExternalT> GetSingleMPExternal(int id)
        {
            var obj = await http.GetAsync($"api/Position/Single-MPExternal?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<PosMPExternalT>();
            return response!;
        }

        public async Task<PosMPExternalT> UpdateMPExternal(PosMPExternalT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Position/Update-MPExternal", model);
            var response = await obj.Content.ReadFromJsonAsync<PosMPExternalT>();
            return response!;
        }
        #endregion


        #region EDUC
        public async Task CreateEduc(PositionEducT model)
        {
            await http.PostAsJsonAsync("api/Position/Create-Educ", model);
        }

        public async Task<PositionEducT> DeleteEduc(int id)
        {
            var obj = await http.DeleteAsync($"api/Position/Delete-Educ?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<PositionEducT>();
            return response!;
        }

        public async Task<List<PositionEducT>> GetAllEduc(string poscode)
        {
            var obj = await http.GetAsync($"api/Position/All-Educ?poscode={poscode}");
            var response = await obj.Content.ReadFromJsonAsync<List<PositionEducT>>();
            return response!;
        }

        public async Task<int> GetExistEduc(string vercode)
        {
            var obj = await http.GetAsync($"api/Position/Exist-Educ?vercode={vercode}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<PositionEducT> UpdateEduc(PositionEducT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Position/Update-Educ", model);
            var response = await obj.Content.ReadFromJsonAsync<PositionEducT>();
            return response!;
        }
        #endregion


        #region WORK EXP
        public async Task CreateWorkExp(PositionWorkExpT model)
        {
            await http.PostAsJsonAsync("api/Position/Create-WorkExp", model);
        }

        public async Task<PositionWorkExpT> DeleteWorkExp(int id)
        {
            var obj = await http.DeleteAsync($"api/Position/Delete-WorkExp?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<PositionWorkExpT>();
            return response!;
        }

        public async Task<List<PositionWorkExpT>> GetAllWorkExp(string poscode)
        {
            var obj = await http.GetAsync($"api/Position/All-WorkExp?poscode={poscode}");
            var response = await obj.Content.ReadFromJsonAsync<List<PositionWorkExpT>>();
            return response!;
        }

        public async Task<int> GetExistWorkExp(string vercode)
        {
            var obj = await http.GetAsync($"api/Position/Exist-WorkExp?vercode={vercode}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<PositionWorkExpT> UpdateWorkExp(PositionWorkExpT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Position/Update-WorkExp", model);
            var response = await obj.Content.ReadFromJsonAsync<PositionWorkExpT>();
            return response!;
        }
        #endregion


        #region TECH
        public async Task CreateTech(PositionTechSkillT model)
        {
            await http.PostAsJsonAsync("api/Position/Create-Tech", model);
        }

        public async Task<PositionTechSkillT> DeleteTech(int id)
        {
            var obj = await http.DeleteAsync($"api/Position/Delete-Tech?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<PositionTechSkillT>();
            return response!;
        }

        public async Task<List<PositionTechSkillT>> GetAllTech(string poscode)
        {
            var obj = await http.GetAsync($"api/Position/All-Tech?poscode={poscode}");
            var response = await obj.Content.ReadFromJsonAsync<List<PositionTechSkillT>>();
            return response!;
        }

        public async Task<int> GetExistTech(string vercode)
        {
            var obj = await http.GetAsync($"api/Position/Exist-Tech?vercode={vercode}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<PositionTechSkillT> UpdateTech(PositionTechSkillT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Position/Update-Tech", model);
            var response = await obj.Content.ReadFromJsonAsync<PositionTechSkillT>();
            return response!;
        }
        #endregion


        #region KNOWLEDGE
        public async Task CreateKnow(PositionKnowledgeT model)
        {
            await http.PostAsJsonAsync("api/Position/Create-Know", model);
        }

        public async Task<PositionKnowledgeT> DeleteKnow(int id)
        {
            var obj = await http.DeleteAsync($"api/Position/Delete-Know?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<PositionKnowledgeT>();
            return response!;
        }

        public async Task<List<PositionKnowledgeT>> GetAllKnow(string poscode)
        {
            var obj = await http.GetAsync($"api/Position/All-Know?poscode={poscode}");
            var response = await obj.Content.ReadFromJsonAsync<List<PositionKnowledgeT>>();
            return response!;
        }

        public async Task<int> GetExistKnow(string vercode)
        {
            var obj = await http.GetAsync($"api/Position/Exist-Know?vercode={vercode}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<PositionKnowledgeT> UpdateKnow(PositionKnowledgeT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Position/Update-Know", model);
            var response = await obj.Content.ReadFromJsonAsync<PositionKnowledgeT>();
            return response!;
        }
        #endregion



        #region APP
        public async Task CreateApp(PositionComAppT model)
        {
            await http.PostAsJsonAsync("api/Position/Create-App", model);
        }

        public async Task<PositionComAppT> DeleteApp(int id)
        {
            var obj = await http.DeleteAsync($"api/Position/Delete-App?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<PositionComAppT>();
            return response!;
        }

        public async Task<List<PositionComAppT>> GetAllApp(string poscode)
        {
            var obj = await http.GetAsync($"api/Position/All-App?poscode={poscode}");
            var response = await obj.Content.ReadFromJsonAsync<List<PositionComAppT>>();
            return response!;
        }

        public async Task<int> GetExistApp(string vercode)
        {
            var obj = await http.GetAsync($"api/Position/Exist-App?vercode={vercode}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<PositionComAppT> UpdateApp(PositionComAppT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Position/Update-App", model);
            var response = await obj.Content.ReadFromJsonAsync<PositionComAppT>();
            return response!;
        }
        #endregion



        #region POSITION
        public async Task CreateSubPos(SubPositionT model)
        {
            await http.PostAsJsonAsync("api/Position/Create-SubPos", model);
        }

        public async Task<SubPositionT> DeleteSubPos(int id)
        {
            var obj = await http.DeleteAsync($"api/Position/Delete-SubPos?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<SubPositionT>();
            return response!;
        }

        public async Task<List<SubPositionT>> GetAllSubPos()
        {
            var obj = await http.GetAsync("api/Position/All-SubPos");
            var response = await obj.Content.ReadFromJsonAsync<List<SubPositionT>>();
            return response!;
        }

        public async Task<List<SubPositionT>> GetAllSubPosByPos(string code)
        {
            var obj = await http.GetAsync($"api/Position/All-SubPos-ByPos?code={code}");
            var response = await obj.Content.ReadFromJsonAsync<List<SubPositionT>>();
            return response!;
        }

        public async Task<int> GetExistingSubPosCount(int posid)
        {
            var obj = await http.GetAsync($"api/Position/GetExistingSubPosCount?posid={posid}");
            var response = await obj.Content.ReadFromJsonAsync<int>();
            return response!;
        }

        public async Task<SubPositionT> GetSingleSubPos(int id)
        {
            var obj = await http.GetAsync($"api/Position/Single-SubPos?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<SubPositionT>();
            return response!;
        }

        public async Task<SubPositionT> UpdateSubPos(SubPositionT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Position/Update-SubPos", model);
            var response = await obj.Content.ReadFromJsonAsync<SubPositionT>();
            return response!;
        }
        #endregion
    }
}
