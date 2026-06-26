using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UmranDeviceTransfer.Model.Mssql;
using UmranDeviceTransfer.Model.Mysql;
using UmranDeviceTransfer.Repository.Base;
using UmranDeviceTransfer.Core.Extensions;
using UmranDeviceTransfer.Model.Ekspertiz;
namespace UmranDeviceTransfer.Repository.Mssql
{
    public class MssqlRepository:BaseRepository<MssqlRepository>
    {

        public string[] VerileriAyristir(string data)
        {
            string[] sections = data.Split('%');

            return sections;
        }
        public UpdateEkspertizBrakeRequest MssqlOlcumleriGetir(MssqlOlcumlerListRequest request)
        {
            var model = new UpdateEkspertizBrakeRequest();
            var data = MssqlOlcumleriListe(request);
            if (data.Any())
            {
                var suspansiyon = VerileriAyristir(data[0].Suspansiyon);
                var yanalKayma = VerileriAyristir(data[0].YanalKayma);
                var fren = VerileriAyristir(data[0].Fren);
                var elFren = VerileriAyristir(data[0].ElFreni);


                model.Plaka = data[0].Plaka;
                model.SaseNo = data[0].Sasi;
                model.BelgeTarihi = data[0].Tarih;

                model.SuspansiyonOn1 = suspansiyon[0];
                model.SuspansiyonOn2 = suspansiyon[1];
                model.SuspansiyonArka1 = suspansiyon[2];
                model.SuspansiyonArka2 = suspansiyon[3];


                model.YanalKaymaOn = yanalKayma[0].Replace("m/1000m", "");
                model.YanalKaymaArka = yanalKayma[2].Replace("m/1000m", "");


                model.MaxKuvvetOn1 = fren[2];
                model.MaxKuvvetOn2 = fren[3];
                model.MaxKuvvetArka1 = fren[0];
                model.MaxKuvvetArka2 = fren[1];

                model.ElFreniKuvvetA = elFren[0];
                model.ElFreniKuvvetB = elFren[1];
                model.ElFreniDengesizlikOrani= elFren[4];
                model.DengesizlikOraniArka= fren[5];
                model.DengesizlikOraniOn= fren[4];

            }
            return model;
        }
        public List<MssqlOlcumleriListModel> MssqlOlcumleriListe(MssqlOlcumlerListRequest model)
        {
            try
            {
                StringBuilder filtre = new StringBuilder();
                string orderby = string.Empty;
                var tarih1 = model.Tarih.ToString("yyyy-MM-dd");
                var tarih2 = model.Tarih2.ToString("yyyy-MM-dd");
                filtre.Append(" WHERE  CAST(CONVERT(DATETIME, s.tarih, 105) AS DATE) >= :tarih1 AND CAST(CONVERT(DATETIME, s.tarih, 105) AS DATE) <=:tarih2 ");

                if (model.Plaka.IsNotNullOrWhiteSpace()) filtre.Append(" AND s.Plaka=:Plaka ");
                if (model.Sasi.IsNotNullOrWhiteSpace()) filtre.Append(" AND SUBSTRING(s.bilgi, CHARINDEX('%%', s.bilgi) + 3, CHARINDEX('%', s.bilgi, CHARINDEX('%%', s.bilgi) + 3) - CHARINDEX('%%', s.bilgi) - 3)=:Sasi ");

                var sql = @"SELECT CONVERT(DATETIME, s.tarih, 104) Tarih,s.Plaka,
                    SUBSTRING(s.bilgi, CHARINDEX('%%', s.bilgi) + 3, CHARINDEX('%', s.bilgi, CHARINDEX('%%', s.bilgi) + 3) - CHARINDEX('%%', s.bilgi) - 3) AS Sasi,
                    s.Deger Suspansiyon,f.Fren,F.ElFreni,y.Deger YanalKayma FROM Suspansiyon s
                    LEFT JOIN Fren f ON f.bilgi=s.bilgi
                    LEFT JOIN YanalKayma y ON y.bilgi=s.bilgi ";


                filtre.Append(@"  GROUP  BY  CONVERT(DATETIME, s.tarih, 104),s.Plaka,
                    SUBSTRING(s.bilgi, CHARINDEX('%%', s.bilgi) + 3, CHARINDEX('%', s.bilgi, CHARINDEX('%%', s.bilgi) + 3) - CHARINDEX('%%', s.bilgi) - 3),
                    s.Deger,f.Fren,F.ElFreni,y.Deger ");

                orderby = " ORDER BY CONVERT(DATETIME, s.tarih, 104) DESC ";

                string sonsql = sql + filtre.ToString() + orderby;
                return
                   Session()
                       .CreateSQLQuery(sonsql)
                        .SetParameterIfExist("tarih1", tarih1 + " 00:00:00")
                       .SetParameterIfExist("tarih2", tarih2 + " 23:59:59")
                         .SetParameterIfExist("Plaka", model.Plaka)
                         .SetParameterIfExist("Sasi", model.Sasi)
                       .ToTransformedList<MssqlOlcumleriListModel>();
            }
            catch (System.Exception ex)
            {
                throw;
            }

        }
        public List<MssqlDynoOlcumleriListModel> MssqlDynoOlcumleriListe(MssqlOlcumlerListRequest model)
        {
            try
            {
                StringBuilder filtre = new StringBuilder();
                string orderby = string.Empty;
                var tarih1 = model.Tarih.ToString("yyyy-MM-dd");
                var tarih2 = model.Tarih2.ToString("yyyy-MM-dd");
                filtre.Append(" WHERE  CAST(CONVERT(DATETIME, d.tarih, 105) AS DATE) >= :tarih1 AND CAST(CONVERT(DATETIME, d.tarih, 105) AS DATE) <=:tarih2 ");

                if (model.Plaka.IsNotNullOrWhiteSpace()) filtre.Append(" AND d.Plaka=:Plaka ");
                if (model.Sasi.IsNotNullOrWhiteSpace()) filtre.Append(" AND SUBSTRING(d.bilgi, CHARINDEX('%%%', d.bilgi) + 3, CHARINDEX('%', d.bilgi, CHARINDEX('%%%', d.bilgi) + 3) - CHARINDEX('%%%', d.bilgi) - 3)=:Sasi ");

                var sql = @"SELECT CONVERT(DATETIME, d.tarih, 104) Tarih,d.Plaka,
                    SUBSTRING(d.bilgi, CHARINDEX('%%%', d.bilgi) + 3, CHARINDEX('%', d.bilgi, CHARINDEX('%%%', d.bilgi) + 3) - CHARINDEX('%%%', d.bilgi) - 3) AS Sasi,
                    d.Guc,d.Tork,d.Kayip,d.Hiz,d.RPM,d.Test,d.Veriler FROM Dinamometre d
                  ";


                orderby = " ORDER BY CONVERT(DATETIME, d.tarih, 104) DESC ";

                string sonsql = sql + filtre.ToString() + orderby;
                return
                   Session()
                       .CreateSQLQuery(sonsql)
                        .SetParameterIfExist("tarih1", tarih1 + " 00:00:00")
                       .SetParameterIfExist("tarih2", tarih2 + " 23:59:59")
                         .SetParameterIfExist("Plaka", model.Plaka)
                         .SetParameterIfExist("Sasi", model.Sasi)
                       .ToTransformedList<MssqlDynoOlcumleriListModel>();
            }
            catch (System.Exception ex)
            {
                throw;
            }

        }
        public UpdateEkspertizDynoRequest MssqDynolOlcumleriGetir(MssqlOlcumlerListRequest request)
        {
            var model = new UpdateEkspertizDynoRequest();
            var data = MssqlDynoOlcumleriListe(request);
            if (data.Any())
            {
                var hiz = VerileriAyristir(data[0].Hiz);
                var Rpm = VerileriAyristir(data[0].RPM);
                var toplamGuc = VerileriAyristir(data[0].Guc);
                var hesaplananGuc = VerileriAyristir(data[0].Test);
                var kayip = VerileriAyristir(data[0].Test);


                model.Plaka = data[0].Plaka;
                model.SaseNo = data[0].Sasi;
                model.BelgeTarihi = data[0].Tarih;

                model.Hiz = hiz[0];
                model.Rpm = Rpm[0];
                model.OlculenMaxGucKw
                    
                    = toplamGuc[0];
                model.OlculenMaxGucHp = toplamGuc[3];
                model.HesaplananMaxGucKw = hesaplananGuc[2];
                model.HesaplananMaxGucHp =(Convert.ToInt32(hesaplananGuc[2])*1.34).ToString();

                model.KayipGucKw = kayip[1];
                model.KayipGucHp = (Convert.ToInt32(toplamGuc[3])-Convert.ToDecimal(model.HesaplananMaxGucHp)).ToString();

            }
            return model;
        }

    }
}
