using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UmranDeviceTransfer.Core.Model;

namespace UmranDeviceTransfer.Model.Mysql
{
    public class MssqlOlcumlerEntity : BaseEntity<MssqlOlcumlerEntity>, Core.SessionStorage.IHasKey
    {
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
    public class KullaniciBolumYetkileriMap : BaseClassMap<MssqlOlcumlerEntity>
    {
        public KullaniciBolumYetkileriMap()
        {
            Table("temp_test_data");
            Id(x => x.Id, "id").GeneratedBy.Native();
            Map(x => x.Tarih).Column("tarih");
            Map(x => x.Plaka).Column("arac_plk");
            Map(x => x.Sasi).Column("arac_sasi");
            Map(x => x.SuspansiyonDone).Column("suspansiyon_done");
            Map(x => x.SuspansiyonData).Column("suspansiyon_data");
            Map(x => x.SuspansiyonData2).Column("suspansiyon_data2");
            Map(x => x.YanalDone).Column("yanal_done");
            Map(x => x.YanalData).Column("yanal_data");
            Map(x => x.YanalData2).Column("yanal_data2");
            Map(x => x.FirenDone).Column("firen_done");
            Map(x => x.FirenData).Column("firen_data");
            Map(x => x.FirenData2).Column("firen_data2");
            Map(x => x.FirenData3).Column("firen_data3");
        }
    }
}
