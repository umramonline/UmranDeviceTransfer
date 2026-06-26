using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UmranDeviceTransfer.Model.Ekspertiz
{
    public class UpdateEkspertizDynoRequest
    {
        public string Token { get; set; } // Araç plakası (required)
        public string Plaka { get; set; } // Araç plakası (required)
        public string SaseNo { get; set; } // Araç şase numarası (required)
        public string BranchCode { get; set; } // Bayi kodu (required)
        public DateTime BelgeTarihi { get; set; } // Ekspertiz belgesi tarihi (required)
        public string Hiz { get; set; } // Ön yanal kayma değeri (nullable)
        public string Rpm { get; set; } // Ön yanal kayma değeri (nullable)
        public string OlculenMaxGucKw { get; set; }
        public string OlculenMaxGucHp { get; set; }
        public string HesaplananMaxGucKw { get; set; }
        public string HesaplananMaxGucHp { get; set; }
        public string KayipGucKw { get; set; }
        public string KayipGucHp { get; set; }
    }
}
