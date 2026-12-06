    using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP
{
    public interface ITasimaAraci
    {
        int Kapasite { get; set; }
        string GuzergahNo { get; set; }

        string YolcuAl();
        string UcretTahsilEt();
    }
    public class Otobus : ITasimaAraci
    {
        public int Kapasite { get; set; }
        public string GuzergahNo { get; set; }

        public Otobus(string guzergahNo, int kapasite)
        {
            GuzergahNo = guzergahNo;
            Kapasite = kapasite;
        }

        public string YolcuAl()
        {
            return $"[Otobüs - {GuzergahNo}] Ön kapıdan yolcu alındı. (Kapasite: {Kapasite})";
        }

        public string UcretTahsilEt()
        {
            return $"[Otobüs - {GuzergahNo}] Araç içi validatör ile kart okutuldu.";
        }
    }

    public class Metro : ITasimaAraci
    {
        public int Kapasite { get; set; }
        public string GuzergahNo { get; set; }

        public Metro(string guzergahNo, int kapasite)
        {
            GuzergahNo = guzergahNo;
            Kapasite = kapasite;
        }

        public string YolcuAl()
        {
            return $"[Metro - {GuzergahNo}] İstasyon peron kapılarından yolcu alındı. (Kapasite: {Kapasite})";
        }

        public string UcretTahsilEt()
        {
            return $"[Metro - {GuzergahNo}] İstasyon girişindeki turnike ile ücret tahsil edildi.";
        }
    }
}
