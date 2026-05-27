using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABUTEN12.Models
{
    public class FileService
    {
        public List<double> ReadNumbers(string path)
        {
            return File.ReadAllText(path)
                .Split(new[] { ' ', '\n', '\r', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => double.Parse(x, CultureInfo.InvariantCulture))
                .ToList();
        }
    }
}
