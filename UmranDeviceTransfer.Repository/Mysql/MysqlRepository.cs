using System.Collections.Generic;
using UmranDeviceTransfer.Model.Mysql;
using UmranDeviceTransfer.Repository.Base;
using UmranDeviceTransfer.Core.Extensions;
using System.Text;
using UmranDeviceTransfer.Model.Ekspertiz;
using NHibernate.Criterion;
using Google.Protobuf.WellKnownTypes;
using System;

namespace UmranDeviceTransfer.Repository.Mysql
{
    public class MysqlRepository : BaseRepository<MysqlRepository>
    {
        public string[] VerileriAyristir(string data)
        {
            string[] sections = data.Split('#');

            return sections;
        }
        public UpdateEkspertizBrakeRequest MysqlOlcumGetir(int Id)
        {
            var model=new UpdateEkspertizBrakeRequest();  
           var data=MssqlOlcumlerEntity.GetById(Id); 
            if (data!=null)
            {
                var suspansiyonOn = VerileriAyristir(data.SuspansiyonData);
                var suspansiyonArka = VerileriAyristir(data.SuspansiyonData2);
                var firenOn = VerileriAyristir(data.FirenData);
                var firenArka = VerileriAyristir(data.FirenData2);
                var elFireni = VerileriAyristir(data.FirenData3);

                model.Plaka = data.Plaka;
                model.SaseNo = data.Sasi;
                model.BelgeTarihi = data.Tarih;
                if (data.SuspansiyonDone == "YAPILDI")
                {
                    model.SuspansiyonOn1 = suspansiyonOn[0];
                    model.SuspansiyonOn2 = suspansiyonOn[1];
                    model.SuspansiyonArka1 = suspansiyonArka[0];
                    model.SuspansiyonArka2 = suspansiyonArka[1];
                }
                if (data.YanalDone == "YAPILDI")
                {
                    model.YanalKaymaOn = data.YanalData;
                    model.YanalKaymaArka = data.YanalData2;
                }
                if (data.FirenDone == "YAPILDI")
                {
                    model.MaxKuvvetOn1 = firenOn[0];
                    model.MaxKuvvetOn2 = firenOn[1];
                    model.MaxKuvvetArka1 = firenArka[0];
                    model.MaxKuvvetArka2 = firenArka[1];
                    model.ElFreniKuvvetA = elFireni[0];
                    model.ElFreniKuvvetB = elFireni[1];
                    #region ElFreniDengesizlikOrani 
                    if (Convert.ToDouble(model.ElFreniKuvvetA) > Convert.ToDouble(model.ElFreniKuvvetB))
                    {
                        double num5 = Math.Round(100.0 - 100.0 * Convert.ToDouble(model.ElFreniKuvvetB) / Convert.ToDouble(model.ElFreniKuvvetA));
                        model.ElFreniDengesizlikOrani = Math.Round(100.0 - 100.0 * Convert.ToDouble(model.ElFreniKuvvetB) / Convert.ToDouble(model.ElFreniKuvvetA)).ToString();
                        if (!(num5 > 29.0))
                        {
                        }
                    }
                    if (Convert.ToDouble(model.ElFreniKuvvetB) > Convert.ToDouble(model.ElFreniKuvvetA))
                    {
                        double num6 = Math.Round(100.0 - 100.0 * Convert.ToDouble(model.ElFreniKuvvetA) / Convert.ToDouble(model.ElFreniKuvvetB));
                        model.ElFreniDengesizlikOrani = Math.Round(100.0 - 100.0 * Convert.ToDouble(model.ElFreniKuvvetA) / Convert.ToDouble(model.ElFreniKuvvetB)).ToString();
                        if (!(num6 > 29.0))
                        {
                        }
                    }
                    if (Convert.ToDouble(model.ElFreniKuvvetB) == Convert.ToDouble(model.ElFreniKuvvetA))
                    {
                        model.ElFreniDengesizlikOrani = "0";
                    }
                    #endregion
                    #region DengesizlikOraniArka
                    if (Convert.ToDouble(model.MaxKuvvetArka1) > Convert.ToDouble(model.MaxKuvvetArka2))
                    {
                        double num = Math.Round(100.0 - 100.0 * Convert.ToDouble(model.MaxKuvvetArka2) / Convert.ToDouble(model.MaxKuvvetArka1));
                        model.DengesizlikOraniArka = Math.Round(100.0 - 100.0 * Convert.ToDouble(model.MaxKuvvetArka2) / Convert.ToDouble(model.MaxKuvvetArka1)).ToString();
                    }
                    if (Convert.ToDouble(model.MaxKuvvetArka2) > Convert.ToDouble(model.MaxKuvvetArka1))
                    {
                        double num2 = Math.Round(100.0 - 100.0 * Convert.ToDouble(model.MaxKuvvetArka1) / Convert.ToDouble(model.MaxKuvvetArka2));
                        model.DengesizlikOraniArka = Math.Round(100.0 - 100.0 * Convert.ToDouble(model.MaxKuvvetArka1) / Convert.ToDouble(model.MaxKuvvetArka2)).ToString();
                        if (!(num2 > 29.0))
                        {
                        }
                    }
                    if (Convert.ToDouble(model.MaxKuvvetArka1) == Convert.ToDouble(model.MaxKuvvetArka2))
                    {
                        model.DengesizlikOraniArka = "0";
                    }
                }

            }
            #endregion
                    #region DengesizlikOraniOn
            if (Convert.ToDouble(model.MaxKuvvetOn1) > Convert.ToDouble(model.MaxKuvvetOn2))
            {
                double num3 = Math.Round(100.0 - 100.0 * Convert.ToDouble(model.MaxKuvvetOn2) / Convert.ToDouble(model.MaxKuvvetOn1));
                model.DengesizlikOraniOn = Math.Round(100.0 - 100.0 * Convert.ToDouble(model.MaxKuvvetOn2) / Convert.ToDouble(model.MaxKuvvetOn1)).ToString();
                if (!(num3 > 29.0))
                {
                }
            }
            if (Convert.ToDouble(model.MaxKuvvetOn2) > Convert.ToDouble(model.MaxKuvvetOn1))
            {
                double num4 = Math.Round(100.0 - 100.0 * Convert.ToDouble(model.MaxKuvvetOn1) / Convert.ToDouble(model.MaxKuvvetOn2));
                model.DengesizlikOraniOn = Math.Round(100.0 - 100.0 * Convert.ToDouble(model.MaxKuvvetOn1) / Convert.ToDouble(model.MaxKuvvetOn2)).ToString();
                if (!(num4 > 29.0))
                {
                }
            }
            if (Convert.ToDouble(model.MaxKuvvetOn2) == Convert.ToDouble(model.MaxKuvvetOn1))
            {
                model.DengesizlikOraniOn = "0";
            }
            #endregion

            return model;
        }
        public List<MysqlOlcumleriListModel> MysqlOlcumleriListe(MysqlOlcumlerListRequest model)
        {
            try
            {
                StringBuilder filtre = new StringBuilder();
                string orderby = string.Empty;
                var tarih1 = model.Tarih.ToString("yyyy-MM-dd");
                var tarih2 = model.Tarih2.ToString("yyyy-MM-dd");
                filtre.Append(" WHERE  STR_TO_DATE(t.tarih, '%d.%m.%Y %H:%i:%s') >= :tarih1 AND STR_TO_DATE(t.tarih, '%d.%m.%Y %H:%i:%s') <=:tarih2 ");

                if (model.Plaka.IsNotNullOrWhiteSpace()) filtre.Append(" AND t.arac_plk=:Plaka ");
                if (model.Sasi.IsNotNullOrWhiteSpace()) filtre.Append(" AND t.arac_sasi=:Sasi ");

                var sql = @"SELECT 
                        t.id Id,
                        t.arac_plk Plaka,
                        t.arac_sasi Sasi,
                        t.firen_data FirenData,
                        t.firen_data2 FirenData2,
                        t.firen_data3 FirenData3,
                        t.firen_done FirenDone,
                        t.suspansiyon_data SuspansiyonData,
                        t.suspansiyon_data2 SuspansiyonData2,
                        t.suspansiyon_done SuspansiyonDone,
                        t.yanal_data YanalData,
                        t.yanal_data2 YanalData2,
                        t.yanal_done YanalDone,
                        STR_TO_DATE(t.tarih, '%d.%m.%Y %H:%i:%s') Tarih FROM temp_test_data  t ";

                orderby = " order by t.tarih DESC ";

                string sonsql = sql + filtre.ToString() + orderby;
                return
                   Session()
                       .CreateSQLQuery(sonsql)
                        .SetParameterIfExist("tarih1", tarih1 + " 00:00:00")
                       .SetParameterIfExist("tarih2", tarih2 + " 23:59:59")
                         .SetParameterIfExist("Plaka", model.Plaka)
                         .SetParameterIfExist("Sasi", model.Sasi)
                       .ToTransformedList<MysqlOlcumleriListModel>();
            }
            catch (System.Exception ex)
            {
                throw;
            }
            
        }

    }
}
