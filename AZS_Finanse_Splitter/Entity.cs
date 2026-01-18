using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AZS_Finanse_Splitter
{
    public class Entity
    {
        // Pole przechowujące dane
        public string Date { get; set; }

        public string User { get; set; }

        public string Description { get; set; }

        public double Value { get; set; }

        public string Account { get; set; }
        public string ExternalDocument { get; set; }
        public string IxternalDocument { get; set; }

        public int Count { get; set; }

        public enum TransactionType { InCome, OutCome };
        public enum SectionType { None, Brydz, Kolarstwo, Szachy, Szermierka, Wioslarstwo, Ogolne, Inwestycje };

        public TransactionType Type { get; set; }

        public SectionType section { get; set; }


       

        // Konstruktor do inicjalizacji obiektu
        public Entity()
        {
            count++;
            Count = count;

        }

        static int count = 0;
    }

    public class Dotacja
    {
        public Entity.SectionType Section { get; set; }
        public double Value { get; set; }

        public Dotacja(Entity.SectionType section, double value)
        {
            Section = section;
            Value = value;
        }
    }
}
