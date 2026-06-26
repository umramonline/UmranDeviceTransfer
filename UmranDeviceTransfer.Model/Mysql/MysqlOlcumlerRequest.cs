using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UmranDeviceTransfer.Core.Model;

namespace UmranDeviceTransfer.Model.Mysql
{
    public class MysqlOlcumlerListRequest : ReturnSearchBase<GeneralListResponse<MysqlOlcumleriListModel>>
    {
        public virtual DateTime Tarih { get; set; }
        public virtual DateTime Tarih2 { get; set; }
        public virtual string Plaka { get; set; }
        public virtual string Sasi { get; set; }

    }
    public class MysqlOlcumleriListModel
    {
        public virtual int Id { get; set; }
        public virtual DateTime Tarih { get; set; }
        public virtual string Plaka { get; set; }
        public virtual string Sasi { get; set; }
        public virtual string SuspansiyonDone { get; set; } // Suspansiyon Yapıldı mı
        public virtual string SuspansiyonData { get; set; } //Sol Ön Sağ Ön
        public virtual string SuspansiyonData2 { get; set; } //Sol Arka Sağ Arka
        public virtual string YanalData { get; set; } //Ön
        public virtual string YanalData2 { get; set; } //Arka
        public virtual string YanalDone { get; set; } // Yanal Yapıldı mı
        public virtual string FirenDone { get; set; } // Fren Yapıldı mı
        public virtual string FirenData { get; set; } // Fren Yapıldı mı
        public virtual string FirenData2 { get; set; } // Fren Yapıldı mı
        public virtual string FirenData3 { get; set; } // Fren Yapıldı mı
    }
}
