using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShareLibrary.Models.Dummy
{
    public class ParamModels
    {
        public int ParameterId { get; set; }
        public string ReturnString { get; set; } = string.Empty;
        public byte[] ReturnBytes { get; set; } = new byte[0];
    }
}
