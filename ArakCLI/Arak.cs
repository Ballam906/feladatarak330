using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArakCLI
{
    public class Arak
    {
        public int December {  get; private set; }
        public int Januar { get; private set; }
        public string Kod { get; private set; }
        public string Megnevezes { get; private set; }

        public int Valtozas()
        {
            int valtozas = December - Januar;
            return valtozas;
        }

        public Arak(string sor)
        {
            string[] temp = sor.Split("\t");
            Kod = temp[0];
            string[] meg = temp[1].Split(",");
            Megnevezes = meg[0];
            Januar = Convert.ToInt32(temp[2]);
            December = Convert.ToInt32(temp[3]);
        }

        public Arak(int december, int januar, string kod, string megnevezes)
        {
            December = december;
            Januar = januar;
            Kod = kod;
            Megnevezes = megnevezes;
        }
    }
}
