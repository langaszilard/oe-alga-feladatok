using System;

namespace OE.ALGA.Adatszerkezetek
{
    public class SulyozottEgeszGrafEl : EgeszGrafEl, SulyozottGrafEl<int>
    {
        public SulyozottEgeszGrafEl(int honnan, int hova) : base(honnan, hova)
        {
            this.Suly = Suly; 
        }

        public float Suly { get; }
    }

    public class CsucsmatrixSulyozottEgeszGraf : SulyozottGraf<int, SulyozottEgeszGrafEl>
    {
        public int n;
        public float[,] M;

        public CsucsmatrixSulyozottEgeszGraf(int n)
        {
            this.n = n;
            for (int i = 0; i < n; i++) 
            {
                for (int j = 0; j < n; j++)
                {
                    M[i, j] = float.NaN;
                }
            }
        }

        public int CsucsokSzama => n;

        public int ElekSzama => 0;

        public Halmaz<int> Csucsok => new FaHalmaz<int>();

        public Halmaz<SulyozottEgeszGrafEl> Elek => throw new NotImplementedException();

        public float Suly(int honnan, int hova)
        {
            throw new NotImplementedException();
        }

        public Halmaz<int> Szomszedai(int csucs)
        {
            FaHalmaz<int> vissza = new FaHalmaz<int>();
             
            return vissza;
        }

        public void UjEl(int honnan, int hova, float suly)
        {
            M[honnan, hova] = suly;
        }

        public bool VezetEl(int honnan, int hova)
        {
            return !float.IsNaN(M[honnan,hova]);
        }
    }
    public class Utkereses
    {
        //public static Szotar<ValueTuple,float> Dijkstra<V,E>(SulyozottGraf<V,E> g,V start)
        //{
            
        //}
    }


}
