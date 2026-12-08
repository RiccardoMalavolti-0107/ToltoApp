using System;
using System.Collections.Generic;
using System.Text;

namespace ToltoApp
{
    internal class Toltoallomas
    {
        public string Azonosito;
        public string Varos;
        public string Tipus;
        public int TeljesitmenyKW;
        public int NapiToltesDb;
        public int ArFtKWh;
        public bool Uzemel;

        public Toltoallomas(string azonosito, string varos, string tipus, int teljesitmenyKW, int napiToltesDb, int arFtKWh, bool uzemel) 
        {
            azonosito = Azonosito;
            varos = Varos;
            tipus = Tipus;
            teljesitmenyKW = TeljesitmenyKW;
            napiToltesDb = NapiToltesDb;
            arFtKWh = ArFtKWh;
            uzemel = uzemel;
        }
        public override string ToString()
        {
            return "" +
                $"{Azonosito} - {Varos} ({Tipus}, {TeljesitmenyKW} kW) | Napi töltés: {NapiToltesDb} db | Ár: {ArFtKWh} Ft/kWh";
        }
    }
}
