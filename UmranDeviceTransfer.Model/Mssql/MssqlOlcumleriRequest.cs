using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UmranDeviceTransfer.Core.Model;

namespace UmranDeviceTransfer.Model.Mssql
{
    public class MssqlOlcumlerListRequest : ReturnSearchBase<GeneralListResponse<MssqlOlcumleriListModel>>
    {
        public virtual DateTime Tarih { get; set; }
        public virtual DateTime Tarih2 { get; set; }
        public virtual string Plaka { get; set; }
        public virtual string Sasi { get; set; }

    }
    public class MssqlOlcumleriListModel
    {
        public virtual int Id { get; set; }
        public virtual DateTime Tarih { get; set; }
        public virtual string Plaka { get; set; }
        public virtual string Sasi { get; set; }
        public virtual string Suspansiyon { get; set; } // Suspansiyon Yapıldı mı
        public virtual string Fren { get; set; } //Sol Ön Sağ Ön
        public virtual string ElFreni { get; set; } //Sol Arka Sağ Arka
        public virtual string YanalKayma { get; set; } //Ön
       
    }
    public class MssqlDynoOlcumleriListModel
    {
        public virtual int Id { get; set; }
        public virtual DateTime Tarih { get; set; }
        public virtual string Plaka { get; set; }
        public virtual string Sasi { get; set; }
        public virtual string Guc { get; set; } // Suspansiyon Yapıldı mı
        public virtual string Tork { get; set; } //Sol Ön Sağ Ön
        public virtual string Kayip { get; set; } //Sol Arka Sağ Arka
        public virtual string Hiz { get; set; } //Ön
        public virtual string RPM { get; set; } //Ön
        public virtual string Test { get; set; } //Ön
        public virtual string Veriler { get; set; } //Ön

    }
}
