using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class Iller
    {
        public int ID { get; set; }
        public string MenuId { get; set; }
        public string Isim { get; set; }
        public string Foto { get; set; }
        public bool Durum { get; set; }
        public string DurumStr { get; set; }
    }
}
