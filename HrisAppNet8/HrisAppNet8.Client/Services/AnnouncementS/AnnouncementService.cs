using ShareLibrary.Interfaces.IAnnouncement;
using ShareLibrary.Models.AnnouncementM;
using System.Net.Http.Json;

namespace HrisAppNet8.Client.Services.AnnouncementS
{
    public class AnnouncementService(HttpClient http) : IAnnouncementM
    {
        private readonly HttpClient http = http;

        public async Task CreateObj(AnnouncementT model)
        {
            await http.PostAsJsonAsync("api/Announcement/Create-Obj", model);
        }

        public async Task<AnnouncementT> DeleteObj(int id)
        {
            var obj = await http.DeleteAsync($"api/Announcement/Delete-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AnnouncementT>();
            return response!;
        }

        public async Task<List<AnnouncementT>> GetAllObj()
        {
            var obj = await http.GetAsync("api/Announcement/All-Obj");
            var response = await obj.Content.ReadFromJsonAsync<List<AnnouncementT>>();
            return response!;
        }
        public async Task<List<AnnouncementT>> GetActiveObj()
        {
            var obj = await http.GetAsync("api/Announcement/GetActiveObj");
            var response = await obj.Content.ReadFromJsonAsync<List<AnnouncementT>>();
            return response!;
        }

        public async Task<AnnouncementT> GetSingleObj(int id)
        {
            var obj = await http.GetAsync($"api/Announcement/Single-Obj?id={id}");
            var response = await obj.Content.ReadFromJsonAsync<AnnouncementT>();
            return response!;
        }

        public async Task<AnnouncementT> UpdateObj(AnnouncementT model)
        {
            var obj = await http.PutAsJsonAsync($"api/Announcement/Update-Obj", model);
            var response = await obj.Content.ReadFromJsonAsync<AnnouncementT>();
            return response!;
        }
    }
}
