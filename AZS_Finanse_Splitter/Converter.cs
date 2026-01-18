using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static AZS_Finanse_Splitter.CsvReader;

namespace AZS_Finanse_Splitter
{
    internal class Converter
    {
        public Converter(CsvData inComeCsv, CsvData outComeCsv, CsvData othersCsv)
        {
            income = inComeCsv;
            outcome = outComeCsv;
            others = othersCsv;
        }

        public List<string> Errors = new List<string>();

        public List<Entity> ConvertData()
        {
            List<Entity> entities = new List<Entity>();
            foreach (var row in income.Rows)
            {
                Entity entity = new Entity();

                if (row.Count() == 10)
                {
                    try
                    {
                        entity.Date = row[1];
                        entity.User = row[2];
                        entity.ExternalDocument = row[3];
                        entity.IxternalDocument = row[4];
                        entity.Description = row[5];
                        entity.Account = row[7];

                        string tmpValue = row[9].Replace('.', ',');
                        entity.Value = double.Parse(tmpValue, NumberStyles.Any);

                        entity.Type = Entity.TransactionType.InCome;
                        entities.Add(entity);
                    }

                    catch
                    {
                        Errors.Add("Nieoczekiwany błąd krytyczny w KOSZTY dla: " + PrintRow(row));
                        continue;
                    }
                }
                else if (row.Count() == 11)
                {
                    Errors.Add("Za duży rozmiar wiersza w KOSZTY - połączono element 6 i 7 " + PrintRow(row));
                    try
                    {
                        entity.Date = row[1];
                        entity.User = row[2];
                        entity.ExternalDocument = row[3];
                        entity.IxternalDocument = row[4];
                        entity.Description = row[5] + row[6];
                        entity.Account = row[8];

                        string tmpValue = row[10].Replace('.', ',');
                        entity.Value = double.Parse(tmpValue, NumberStyles.Any);

                        entity.Type = Entity.TransactionType.InCome;
                        entity.section = GetSection(entity);
                        entities.Add(entity);
                    }

                    catch
                    {
                        Errors.Add("Nieoczekiwany błąd krytyczny dla KOSZTY: " + PrintRow(row));
                    }
                    
                }   
            }

            foreach (var row in outcome.Rows)
            {
                Entity entity = new Entity();
                if (row.Count() == 9)
                {
                    try
                    {
                        entity.Date = row[1];
                        entity.User = row[2];
                        entity.IxternalDocument = row[3];
                        entity.Description = row[5];
                        entity.Account = row[7];

                        string tmpValue = row[8].Replace('.', ',');
                        entity.Value = -double.Parse(tmpValue, NumberStyles.Any);

                        entity.Type = Entity.TransactionType.OutCome;
                        entity.section = GetSection(entity);
                        entities.Add(entity);
                    }
                    catch
                    {
                        Errors.Add("Nieoczekiwany błąd krytyczny w PRZYCHODY dla: " + PrintRow(row));
                    }
                }
                else 
                {
                    Errors.Add("Za duży rozmiar wiersza w PRZYCHODY - połączono element 6 i 7: " + PrintRow(row));
                    try
                    {
                        entity.Date = row[1];
                        entity.User = row[2];
                        entity.IxternalDocument = row[3];
                        entity.Description = row[5] + row[6];
                        entity.Account = row[8];

                        string tmpValue = row[9].Replace('.', ',');
                        entity.Value = -double.Parse(tmpValue, NumberStyles.Any);

                        entity.Type = Entity.TransactionType.OutCome;
                        entity.section = GetSection(entity);
                    }
                    catch
                    {
                        Errors.Add("Nieoczekiwany błąd krytyczny w PRZYCHDODY dla: " + PrintRow(row));

                    }
                }
                
                entities.Add(entity);

            }

            foreach (var row in others.Rows)
            {
              
                Entity entity = new Entity();
                entity.Date = row[1];
                entity.User = row[3];
                entity.Account = row[7];
                string tmpValue = row[8].Replace('.', ',');
                entity.Value = -double.Parse(tmpValue, NumberStyles.Any);
                //entity.ExternalDocument = row[3];
                entity.IxternalDocument = row[4];
                entity.Description = row[5];
                entity.Type = Entity.TransactionType.OutCome;

                entity.section = Entity.SectionType.Inwestycje;

                entities.Add(entity);

              
            }

            return entities;
        }

        private Entity.SectionType GetSection(Entity entity)
        {
            string account = entity.Account;
            if (account == null)
                return Entity.SectionType.None;
            if (isBridge(account))
                return Entity.SectionType.Brydz;
            if (isChess(account))
                return Entity.SectionType.Szachy;
            if (isCycling(account))
                return Entity.SectionType.Kolarstwo;
            if (isRowing(account))
                return Entity.SectionType.Wioslarstwo;
            if (isSzermierka(account))
                return Entity.SectionType.Szermierka;
            if (isGlobal(account))
                return Entity.SectionType.Ogolne;

            return Entity.SectionType.None;

        }


        private bool isGlobal(string account)
        {
            string[] code = account.Split('-');
            if (code[1] == "00")
                return true;

            return false;
        }
        private bool isBridge(string account)
        {
            string[] code = account.Split('-');
            if (code[1] == "05")
                return true;

            return false;
        }

        private bool isCycling(string account)
        {
            string[] code = account.Split('-');
            if (code[1] == "13")
                return true;

            return false;
        }

        private bool isChess(string account)
        {
            string[] code = account.Split('-');
            if (code[1] == "31")
                return true;

            return false;
        }

        private bool isSzermierka(string account)
        {
            string[] code = account.Split('-');
            if (code[1] == "32")
                return true;

            return false;
        }

        private bool isRowing(string account)
        {
            string[] code = account.Split('-');
            if (code[1] == "35")
                return true;

            return false;
        }

        private string PrintRow(string[] rows)
        {
            string result = "";
            foreach (var row in rows)
            {
                result += row;
            }
            return result;
        }

        private CsvData income;
        private CsvData outcome;
        private CsvData others;



    }
}
