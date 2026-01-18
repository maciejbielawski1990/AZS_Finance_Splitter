using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static AZS_Finanse_Splitter.CsvReader;

namespace AZS_Finanse_Splitter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string s = "2312.23";
            //string t = "1234,24";

            ////double d = double.Parse(s);
            //double x = double.Parse(t, System.Globalization.NumberStyles.Any);
            string incomeFileName = @"Input\Przychody.csv";
            string outComeFileName = @"Input\Koszty.csv";
            string othersFileName = @"Input\Inwestycje.csv";

            CsvData inComeCsv = new CsvReader().Read(incomeFileName,';');
            CsvData outComeCsv = new CsvReader().Read(outComeFileName,';');
            CsvData othersCsv = new CsvReader().Read(othersFileName, ';');


            Converter converter = new Converter(inComeCsv, outComeCsv, othersCsv);
            List<Entity> result = new List<Entity>();
            try
            {
                result = converter.ConvertData();
                Console.WriteLine("Znaleziono następujące błędy");
                foreach (string error in converter.Errors)
                {
                    Console.WriteLine(error);
                }
            }
            catch
            {
                Console.WriteLine("Fatal error");
            }

            Calculator calc = new Calculator(result);
            calc.run(); 
            calc.summary();
            Console.WriteLine("Koniec");
            Console.ReadKey();

        }
    }
}
