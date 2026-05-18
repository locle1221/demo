using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace User_Interface
{
    public class SheetRow
    {
        public string Time { get; set; }
        public double pH { get; set; }
        public double TDS { get; set; }
        public double Temp { get; set; }
        public int Water_quality { get; set; }
    }
}
