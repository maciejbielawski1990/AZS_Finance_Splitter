using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace AZS_Finanse_Splitter
{
    internal class CsvReader
    {
        public CsvData Read(string path, char SEPARATOR = ',')
        {
            var streamReader = new StreamReader(path);
            //const char SEPARATOR = ',';

            //var columns = streamReader.ReadLine().Split(SEPARATOR);

            var rows = new List<string[]>();
            while (!streamReader.EndOfStream)
            {
                var cellsInRow = streamReader.ReadLine().Split(SEPARATOR);
                rows.Add(cellsInRow);
            }

            return new CsvData(rows);
        }

        public class CsvData
        {
            //public string[] Columns { get; }
            public IEnumerable<string[]> Rows { get; }
            public CsvData(IEnumerable<string[]> rows)
            {
                //Columns = columns;
                Rows = rows;
            }
        }
    }
}
