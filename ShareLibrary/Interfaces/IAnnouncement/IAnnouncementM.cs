using ShareLibrary.Models.AnnouncementM;

namespace ShareLibrary.Interfaces.IAnnouncement
{
    public interface IAnnouncementM
    {
        Task CreateObj(AnnouncementT model);
        Task<AnnouncementT> UpdateObj(AnnouncementT model);
        Task<AnnouncementT> DeleteObj(int id);
        Task<List<AnnouncementT>> GetAllObj();
        Task<AnnouncementT> GetSingleObj(int id);
    }
}
