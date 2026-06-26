using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using UmranDeviceTransfer.Model.Ekspertiz;
using UmranDeviceTransfer.Model.Login;
using UmranDeviceTransfer.Repository.Base;

namespace UmranDeviceTransfer.Repository.Ekspertiz
{
    public class EkspertizRepository:BaseRepository<EkspertizRepository>
    {
        public UpdateEkspertizResponse EkspertizUpdate(UpdateEkspertizBrakeRequest model)
        {
            Core.HttpClients.CoreHttpClient httpClient = new Core.HttpClients.CoreHttpClient("application/json", model.Token);
            var formData = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("plaka", model.Plaka),
                new KeyValuePair<string, string>("sase_no", model.SaseNo),
                new KeyValuePair<string, string>("branch_code", model.BranchCode),
                new KeyValuePair<string, string>("belge_tarihi", model.BelgeTarihi.ToString("yyyy-MM-dd")),
                new KeyValuePair<string, string>("yanal_kayma_on", model.YanalKaymaOn),
                new KeyValuePair<string, string>("yanal_kayma_arka", model.YanalKaymaArka),
                new KeyValuePair<string, string>("max_kuvvet_on_1", model.MaxKuvvetOn1),
                new KeyValuePair<string, string>("max_kuvvet_on_2", model.MaxKuvvetOn2),
                new KeyValuePair<string, string>("max_kuvvet_arka_1", model.MaxKuvvetArka1),
                new KeyValuePair<string, string>("max_kuvvet_arka_2", model.MaxKuvvetArka2),
                new KeyValuePair<string, string>("dengesizlik_orani_on", model.DengesizlikOraniOn),
                new KeyValuePair<string, string>("dengesizlik_orani_arka", model.DengesizlikOraniArka),
                new KeyValuePair<string, string>("yalpa_orani_on_1", model.YalpaOraniOn1),
                new KeyValuePair<string, string>("yalpa_orani_on_2", model.YalpaOraniOn2),
                new KeyValuePair<string, string>("yalpa_orani_arka_1", model.YalpaOraniArka1),
                new KeyValuePair<string, string>("yalpa_orani_arka_2", model.YalpaOraniArka2),
                new KeyValuePair<string, string>("suspansiyon_on_1", model.SuspansiyonOn1),
                new KeyValuePair<string, string>("suspansiyon_on_2", model.SuspansiyonOn2),
                new KeyValuePair<string, string>("suspansiyon_arka_1", model.SuspansiyonArka1),
                new KeyValuePair<string, string>("suspansiyon_arka_2", model.SuspansiyonArka2),
                new KeyValuePair<string, string>("on_dingil_bosta_a", model.OnDingilBostaA),
                new KeyValuePair<string, string>("on_dingil_bosta_b", model.OnDingilBostaB),
                new KeyValuePair<string, string>("arka_dingil_bosta_a", model.ArkaDingilBostaA),
                new KeyValuePair<string, string>("arka_dingil_bosta_b", model.ArkaDingilBostaB),
                new KeyValuePair<string, string>("el_freni_kuvvet_a", model.ElFreniKuvvetA),
                new KeyValuePair<string, string>("el_freni_kuvvet_b", model.ElFreniKuvvetB),
                new KeyValuePair<string, string>("el_freni_dengesizlik_orani", model.ElFreniDengesizlikOrani),
            });


            var result = httpClient.PostAsync("https://umram.online/api/update-expertise-brake", formData);
            var data = JsonConvert.DeserializeObject<UpdateEkspertizResponse>(result.Result.ToString());
            return data;
        }
        public UpdateEkspertizResponse EkspertizDynoUpdate(UpdateEkspertizDynoRequest model)
        {
            Core.HttpClients.CoreHttpClient httpClient = new Core.HttpClients.CoreHttpClient("application/json", model.Token);
            var formData = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("plaka", model.Plaka),
                new KeyValuePair<string, string>("sase_no", model.SaseNo),
                new KeyValuePair<string, string>("branch_code", model.BranchCode),
                new KeyValuePair<string, string>("belge_tarihi", model.BelgeTarihi.ToString("yyyy-MM-dd")),
                new KeyValuePair<string, string>("measured_kw", model.OlculenMaxGucKw),
                new KeyValuePair<string, string>("measured_hp", model.OlculenMaxGucHp),
                new KeyValuePair<string, string>("calculated_kw", model.HesaplananMaxGucKw),
                new KeyValuePair<string, string>("calculated_hp", model.HesaplananMaxGucHp),
                new KeyValuePair<string, string>("calculated_rpm", model.Rpm),
                new KeyValuePair<string, string>("transfer_kw", model.KayipGucKw),
                new KeyValuePair<string, string>("transfer_hp", model.KayipGucHp),
                new KeyValuePair<string, string>("transfer_rpm", model.Hiz),

            });


            var result = httpClient.PostAsync("https://umram.online/api/update-expertise-dyno", formData);
            var data = JsonConvert.DeserializeObject<UpdateEkspertizResponse>(result.Result.ToString());
            return data;
        }

    }
}
