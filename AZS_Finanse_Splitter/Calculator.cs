using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace AZS_Finanse_Splitter
{
    internal class Calculator
    {
        public Calculator(List<Entity> entities) { Entities = entities; }

        public List<Dotacja> addKlubPro()
        {
            List<Dotacja> klubPro = new List<Dotacja>();
            klubPro.Add(new Dotacja(Entity.SectionType.Brydz, 0.0));
            klubPro.Add(new Dotacja(Entity.SectionType.Kolarstwo, 0.0));
            klubPro.Add(new Dotacja(Entity.SectionType.Szachy, 0.0));
            klubPro.Add(new Dotacja(Entity.SectionType.Szermierka, 0.0));
            klubPro.Add(new Dotacja(Entity.SectionType.Wioslarstwo, 0.0));

            return klubPro;
        }

        public List<Dotacja> addKosztyOgolne()
        {
            List<Dotacja> klubPro = new List<Dotacja>();
            klubPro.Add(new Dotacja(Entity.SectionType.Brydz, 19192.0));
            klubPro.Add(new Dotacja(Entity.SectionType.Kolarstwo, 5483.0));
            klubPro.Add(new Dotacja(Entity.SectionType.Szachy, 19192.0));
            klubPro.Add(new Dotacja(Entity.SectionType.Szermierka, 0.0));
            klubPro.Add(new Dotacja(Entity.SectionType.Wioslarstwo, 71254.0));

            return klubPro;
        }

        public List<Dotacja> addMcsGsp()
        {
            List<Dotacja> mcsGsp = new List<Dotacja>();
            mcsGsp.Add(new Dotacja(Entity.SectionType.Brydz, 83000.0));
            mcsGsp.Add(new Dotacja(Entity.SectionType.Kolarstwo, 55500.0));
            mcsGsp.Add(new Dotacja(Entity.SectionType.Szachy, 29500.0));
            mcsGsp.Add(new Dotacja(Entity.SectionType.Szermierka, 0.0));
            mcsGsp.Add(new Dotacja(Entity.SectionType.Wioslarstwo, 70000.0));

            return mcsGsp;
        }

        public List<Dotacja> addBilansOtwarcia()
        {
            List<Dotacja> bilansOtwarcia = new List<Dotacja>();
            bilansOtwarcia.Add(new Dotacja(Entity.SectionType.Brydz, 32626.66));
            bilansOtwarcia.Add(new Dotacja(Entity.SectionType.Kolarstwo, 7310.89));
            bilansOtwarcia.Add(new Dotacja(Entity.SectionType.Szachy, 17304.71));
            bilansOtwarcia.Add(new Dotacja(Entity.SectionType.Szermierka, 5264.21));
            bilansOtwarcia.Add(new Dotacja(Entity.SectionType.Wioslarstwo, -15901.63));

            return bilansOtwarcia;
        }

        public void run()
        {
            Console.WriteLine("Suma przychodow: " + Entities.Where(o => o.Type == Entity.TransactionType.InCome).ToList().Sum(o => o.Value));
            Console.WriteLine("Suma kosztow: " + Entities.Where(o => o.Type == Entity.TransactionType.OutCome).ToList().Sum(o => o.Value));

            var wioslarstwo = Entities.Where(o => o.section == Entity.SectionType.Wioslarstwo).ToList();
            PrintEntities(wioslarstwo, "wioslarstwo.csv");

            var brydz = Entities.Where(o => o.section == Entity.SectionType.Brydz).ToList();
            PrintEntities(brydz, "brydz.csv");

            var szachy = Entities.Where(o => o.section == Entity.SectionType.Szachy).ToList();
            PrintEntities(szachy, "szachy.csv");

            var szermierka = Entities.Where(o => o.section == Entity.SectionType.Szermierka).ToList();
            PrintEntities(szermierka, "szermierka.csv");

            var kolarstwo = Entities.Where(o => o.section == Entity.SectionType.Kolarstwo).ToList();
            PrintEntities(kolarstwo, "kolarstwo.csv");

            var ogolne = Entities.Where(o => o.section == Entity.SectionType.Ogolne).ToList();
            PrintEntities(ogolne, "ogolne.csv");
        }

        public void summary()
        {

            var bilans = addBilansOtwarcia();
            var klubPro = addKlubPro();
            var mcsGsp = addMcsGsp();
            var kosztyOgolne = addKosztyOgolne();
            StreamWriter sw = new StreamWriter("summary.csv");


            sw.WriteLine("Sekcja;Bilans otwarcia;Przychody 2025;Koszty 2025;Klub Pro;MCS i GSP; Wynik finansowy;Proporcja; KO;Z KO; Proporcja z KO;Uwagi");

            var brydz = Entities.Where(o => o.section == Entity.SectionType.Brydz).ToList();
            sw.WriteLine("Brydz;" + PrintSummary(brydz, Entity.SectionType.Brydz, bilans, klubPro, mcsGsp, kosztyOgolne));

            var kolarstwo = Entities.Where(o => o.section == Entity.SectionType.Kolarstwo).ToList();
            sw.WriteLine("Kolarstwo;" + PrintSummary(kolarstwo, Entity.SectionType.Kolarstwo, bilans, klubPro, mcsGsp, kosztyOgolne));

            var szachy = Entities.Where(o => o.section == Entity.SectionType.Szachy).ToList();
            sw.WriteLine("Szachy;" + PrintSummary(szachy, Entity.SectionType.Szachy, bilans, klubPro, mcsGsp, kosztyOgolne));

            var szermierka = Entities.Where(o => o.section == Entity.SectionType.Szermierka).ToList();
            sw.WriteLine("Szermierka;" + PrintSummary(szermierka, Entity.SectionType.Szermierka, bilans, klubPro, mcsGsp, kosztyOgolne));

            var wioslarstwo = Entities.Where(o => o.section == Entity.SectionType.Wioslarstwo).ToList();
            sw.WriteLine("Wioślarstwo;" + PrintSummary(wioslarstwo, Entity.SectionType.Wioslarstwo, bilans, klubPro, mcsGsp, kosztyOgolne));

            var ogolne = Entities.Where(o => o.section == Entity.SectionType.Ogolne).ToList();
            sw.WriteLine("Ogólne;" + PrintSummary(ogolne, Entity.SectionType.Ogolne));

            var inwestycje = Entities.Where(o => o.section == Entity.SectionType.Inwestycje).ToList();
            sw.WriteLine("Inwestycje;" + PrintSummary(inwestycje, Entity.SectionType.Inwestycje));


            sw.Close();
        }
        private string PrintSummary(List<Entity> entities, Entity.SectionType section, List<Dotacja> bilansOtwarciaList, List<Dotacja> klubProList, List<Dotacja> mcsGspList, List<Dotacja> kosztyOgolneList)
        {
            string result="";
            //result += section.ToString() +";";
            double bilansOtwarcia = bilansOtwarciaList.Where(o => o.Section == section).First().Value;
            result += bilansOtwarcia + ";";

            double income = entities.Where(o => o.Type == Entity.TransactionType.InCome).Sum(o => o.Value);
            result += income + ";";
            double outcome = entities.Where(o => o.Type == Entity.TransactionType.OutCome).Sum(o => o.Value);
            result += outcome + ";";

            double klubPro = klubProList.Where(o => o.Section == section).First().Value;
            result += klubPro + ";";

            double mcsGsp = mcsGspList.Where(o => o.Section == section).First().Value;
            result += mcsGsp + ";";



            double sum = bilansOtwarcia + klubPro + mcsGsp + income + outcome;
            result += sum + ";";

            double proporcja = bilansOtwarcia + 0.75 * klubPro + 0.75 * mcsGsp + income + outcome;
            result += proporcja + ";";

            double kosztyOgolne = kosztyOgolneList.Where(o => o.Section == section).First().Value;
            result += kosztyOgolne+ ";";

            result += sum - kosztyOgolne + ";";

            double proporcjaKO = proporcja - 0.75 * kosztyOgolne;
            result += proporcjaKO + ";";

            result += "=c2+d2";
            
            return result;  
        }

        private string PrintSummary(List<Entity> entities, Entity.SectionType section)
        {
            string result = "";
            //result += section.ToString() +";";

            result += entities.Where(o => o.Type == Entity.TransactionType.InCome).Sum(o => o.Value) + ";";
            result += entities.Where(o => o.Type == Entity.TransactionType.OutCome).Sum(o => o.Value) + ";";

            return result;
        }

        private void PrintEntities(List<Entity> entities, string filename)
        {
            StreamWriter sw = new StreamWriter(filename);

            foreach (var entity in entities) {
                sw.WriteLine(entity.Date + ";" + entity.User + ";" + entity.ExternalDocument + ";" + entity.IxternalDocument + ";" + entity.Description + ";" + entity.Type.ToString() + ";" + entity.Value);

            }

            sw.WriteLine("Bilans: " + entities.Sum(o => o.Value));
            sw.WriteLine("Przychody: "+ entities.Where(o=>o.Type == Entity.TransactionType.InCome).Sum(o => o.Value));
            sw.WriteLine("Koszty: " + entities.Where(o => o.Type == Entity.TransactionType.OutCome).Sum(o => o.Value));


            sw.Close();
        }

        private List<Entity> Entities;

    }
}
