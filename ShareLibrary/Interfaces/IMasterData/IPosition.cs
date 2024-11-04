using ShareLibrary.Models.MasterDataM;

namespace ShareLibrary.Interfaces.IMasterData
{
    public interface IPosition
    {
        Task CreateObj(PositionT model);
        Task<PositionT> UpdateObj(PositionT model);
        Task<PositionT> DeleteObj(int id);
        Task<List<PositionT>> GetAllObj();
        Task<PositionT> GetSingleObj(int id);
        Task<PositionT> GetSingleObjByEmpId(int id);

        Task CreateMPExternal(PosMPExternalT model);
        Task<PosMPExternalT> UpdateMPExternal(PosMPExternalT model);
        Task<PosMPExternalT> DeleteMPExternal(int id);
        Task<List<PosMPExternalT>> GetAllMPExternal();
        Task<PosMPExternalT> GetSingleMPExternal(int id);

        Task CreateEduc(PositionEducT model);
        Task<PositionEducT> UpdateEduc(PositionEducT model);
        Task<PositionEducT> DeleteEduc(int id);
        Task<List<PositionEducT>> GetAllEduc(string poscode);
        Task<int> GetExistEduc(string vercode);

        Task CreateWorkExp(PositionWorkExpT model);
        Task<PositionWorkExpT> UpdateWorkExp(PositionWorkExpT model);
        Task<PositionWorkExpT> DeleteWorkExp(int id);
        Task<List<PositionWorkExpT>> GetAllWorkExp(string poscode);
        Task<int> GetExistWorkExp(string vercode);

        Task CreateTech(PositionTechSkillT model);
        Task<PositionTechSkillT> UpdateTech(PositionTechSkillT model);
        Task<PositionTechSkillT> DeleteTech(int id);
        Task<List<PositionTechSkillT>> GetAllTech(string poscode);
        Task<int> GetExistTech(string vercode);

        Task CreateKnow(PositionKnowledgeT model);
        Task<PositionKnowledgeT> UpdateKnow(PositionKnowledgeT model);
        Task<PositionKnowledgeT> DeleteKnow(int id);
        Task<List<PositionKnowledgeT>> GetAllKnow(string poscode);
        Task<int> GetExistKnow(string vercode);

        Task CreateApp(PositionComAppT model);
        Task<PositionComAppT> UpdateApp(PositionComAppT model);
        Task<PositionComAppT> DeleteApp(int id);
        Task<List<PositionComAppT>> GetAllApp(string poscode);
        Task<int> GetExistApp(string vercode);



        Task CreateSubPos(SubPositionT model);
        Task<SubPositionT> UpdateSubPos(SubPositionT model);
        Task<SubPositionT> DeleteSubPos(int id);
        Task<List<SubPositionT>> GetAllSubPos();
        Task<List<SubPositionT>> GetAllSubPosByPos(string code);
        Task<int> GetExistingSubPosCount(int posid);
        Task<SubPositionT> GetSingleSubPos(int id);
    }
}
