using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restuarant_pruje
{
    
    
        class Masa
        {
            public int Id;
            public int Kapasite;
            public bool DoluMu = false;
            public double Hesap = 0;
            public List<Yemek> Siparisler = new List<Yemek>();
        }
    
}
