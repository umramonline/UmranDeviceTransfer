using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UmranDeviceTransfer.Model.Ekspertiz
{
    public class UpdateEkspertizBrakeRequest
    {
        
        public string Token { get; set; } // Araç plakası (required)
        public string Plaka { get; set; } // Araç plakası (required)
        public string SaseNo { get; set; } // Araç şase numarası (required)
        public string BranchCode { get; set; } // Bayi kodu (required)
        public DateTime BelgeTarihi { get; set; } // Ekspertiz belgesi tarihi (required)
        public string YanalKaymaOn { get; set; } // Ön yanal kayma değeri (nullable)
        public string YanalKaymaArka { get; set; } // Arka yanal kayma değeri (nullable)
        public string MaxKuvvetOn1 { get; set; } // Ön aks birinci maksimum kuvvet (nullable)
        public string MaxKuvvetOn2 { get; set; } // Ön aks ikinci maksimum kuvvet (nullable)
        public string MaxKuvvetArka1 { get; set; } // Arka aks birinci maksimum kuvvet (nullable)
        public string MaxKuvvetArka2 { get; set; } // Arka aks ikinci maksimum kuvvet (nullable)
        public string DengesizlikOraniOn { get; set; } // Ön aks dengesizlik oranı (nullable)
        public string DengesizlikOraniArka { get; set; } // Arka aks dengesizlik oranı (nullable)
        public string YalpaOraniOn1 { get; set; } // Ön aks birinci yalpa oranı (nullable)
        public string YalpaOraniOn2 { get; set; } // Ön aks ikinci yalpa oranı (nullable)
        public string YalpaOraniArka1 { get; set; } // Arka aks birinci yalpa oranı (nullable)
        public string YalpaOraniArka2 { get; set; } // Arka aks ikinci yalpa oranı (nullable)
        public string SuspansiyonOn1 { get; set; } // Ön aks birinci süspansiyon değeri (nullable)
        public string SuspansiyonOn2 { get; set; } // Ön aks ikinci süspansiyon değeri (nullable)
        public string SuspansiyonArka1 { get; set; } // Arka aks birinci süspansiyon değeri (nullable)
        public string SuspansiyonArka2 { get; set; } // Arka aks ikinci süspansiyon değeri (nullable)
        public string OnDingilBostaA { get; set; } // Ön dingil boşta A değeri (nullable)
        public string OnDingilBostaB { get; set; } // Ön dingil boşta B değeri (nullable)
        public string ArkaDingilBostaA { get; set; } // Arka dingil boşta A değeri (nullable)
        public string ArkaDingilBostaB { get; set; } // Arka dingil boşta B değeri (nullable)
        public string ElFreniKuvvetA { get; set; } // El freni kuvvet A değeri (nullable)
        public string ElFreniKuvvetB { get; set; } // El freni kuvvet B değeri (nullable)
        public string ElFreniDengesizlikOrani { get; set; } // El freni dengesizlik oranı (nullable)
    }
}
