using System;
using System.Linq;

namespace OE.ALGA.Adatszerkezetek
{
    public class EgeszGrafEl : GrafEl<int>, IComparable<EgeszGrafEl>
    {
        public int Honnan { get; private set; }

        public int Hova { get; private set; }

        public EgeszGrafEl(int honnan, int hova)
        {
            Honnan = honnan;
            Hova = hova;
        }

        public int CompareTo(EgeszGrafEl? obj)
        {
            if (obj == null) throw new ArgumentNullException();
            if (obj is not EgeszGrafEl) throw new ArgumentNullException();
            if (obj is EgeszGrafEl other)
            {
                if (this.Honnan != other.Honnan)
                {
                    return this.Honnan.CompareTo(other.Honnan);
                }
                if (this.Hova != other.Hova)
                {
                    return this.Hova.CompareTo(other.Hova);
                }
            }
            return 0;

        }
    }

    public class CsucsmatrixSulyozatlanEgeszGraf : SulyozatlanGraf<int, EgeszGrafEl>
    {
        int n;
        bool[,] M;

        public CsucsmatrixSulyozatlanEgeszGraf(int n, bool[,] m)
        {
            this.n = n;
            M = m;
        }

        public int CsucsokSzama => this.n;

        public int ElekSzama => 0;

        public Halmaz<int> Csucsok => throw new NotImplementedException();

        public Halmaz<EgeszGrafEl> Elek => throw new NotImplementedException();

        public Halmaz<int> Szomszedai(int csucs)
        {
            throw new NotImplementedException();
        }

        public void UjEl(int honnan, int hova)
        {
            throw new NotImplementedException();
        }

        public bool VezetEl(int honnan, int hova)
        {
            throw new NotImplementedException();
        }
    }





}
