using ShareLibrary.Models.MasterDataM;
using ShareLibrary.Models.StaticDataM;

namespace HrisAppNet8.Client.GlobalService
{
    public class TableCons
    {
        //STATIC DATA
        public static List<StatusT> STATUS { get; set; } = [];

        //MASTER DATA
        public List<AreaT> AREAS { get; set; } = [];
        public List<DivisionT> DIVISIONS { get; set; } = [];
        public List<DepartmentT> DEPARTMENTS { get; set; } = [];
        public List<SectionT> SECTIONS { get; set; } = [];
        public List<PositionT> POSITIONS { get; set; } = [];
        public List<PosMPExternalT> POSEXTERNALS { get; set; } = [];
    }
}
