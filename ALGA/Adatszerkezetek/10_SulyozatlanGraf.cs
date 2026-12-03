using System;

namespace OE.ALGA.Adatszerkezetek
{
    // 10. heti labor feladat - Tesztek: 10_SulyozatlanGrafTesztek.cs

    public class EgeszGrafEl : GrafEl<int>, IComparable<EgeszGrafEl>
    {

        public int Honnan { get; }

        public int Hova { get; }

        public EgeszGrafEl(int honnan, int hova)
        {
            Honnan = honnan;
            Hova = hova;
        }


        public int CompareTo(EgeszGrafEl? other)
        {
            if (other == null) throw new ArgumentNullException();
            if (this.Honnan != other.Honnan) return this.Honnan.CompareTo(other.Honnan);
            if (this.Honnan == other.Honnan) return this.Hova.CompareTo(other.Hova);
            return 0;
        }
    }


    public class CsucsmatrixSulyozatlanEgeszGraf : SulyozatlanGraf<int, EgeszGrafEl>
    {
        public int n;
        bool[,] M;

        public CsucsmatrixSulyozatlanEgeszGraf(int n)
        {
            this.n = n;
            this.M = new bool[n, n];

        }

        public int CsucsokSzama => n;

        public int ElekSzama
        {
            get
            {
                int x = 0;

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (M[i, j]) x++;
                    }
                }
                return x;
            }
        }




        public Halmaz<int> Csucsok
        {
            get
            {
                FaHalmaz<int> halmaz = new FaHalmaz<int>();
                for (int i = 0; i < n; i++)
                {
                    halmaz.Beszur(i);
                }

                return halmaz;
            }
        }

        public Halmaz<EgeszGrafEl> Elek
        {
            get
            {
                FaHalmaz<EgeszGrafEl> halmaz = new FaHalmaz<EgeszGrafEl>();

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (M[i, j])
                        {
                            halmaz.Beszur(new EgeszGrafEl(i, j));
                        }
                    }
                }
                return halmaz;
            }
        }


        public Halmaz<int> Szomszedai(int csucs)
        {
            FaHalmaz<int> szomszedok = new FaHalmaz<int>();
            for (int i = 0; i < n; i++)
            {
                if (M[csucs, i])
                {
                    szomszedok.Beszur(i);
                }
            }
            return szomszedok;
        }

        public void UjEl(int honnan, int hova)
        {
            this.M[honnan, hova] = true;
        }

        public bool VezetEl(int honnan, int hova)
        {
            return this.M[honnan, hova];
        }
    }
    public class GrafBejarasok
    {
        public static Halmaz<V> SzelessegiBejaras<V, E>(
            Graf<V, E> g,
            V start,
            Action<V> muvelet)
            where V : IComparable<V>
        {
            FaHalmaz<V> F = new FaHalmaz<V>();
            Sor<V> S = new TombSor<V>(g.CsucsokSzama);

            F.Beszur(start);
            S.Sorba(start);

            while (!S.Ures)
            {
                V k = S.Sorbol();

                muvelet(k);

                g.Szomszedai(k).Bejar(szomszed =>
                {
                    if (!F.Eleme(szomszed))
                    {
                        F.Beszur(szomszed);
                        S.Sorba(szomszed);
                    }
                });
            }

            return F;
        }

        public static Halmaz<V> MelysegiBejaras<V, E>(
            Graf<V, E> g,
            V start,
            Action<V> muvelet)
            where V : IComparable<V>
        {
            FaHalmaz<V> F = new FaHalmaz<V>();

            MelysegiBejarasRekurzio(g, start, F, muvelet);

            return F;
        }

        public static void MelysegiBejarasRekurzio<V, E>(
            Graf<V, E> g,
            V k,
            Halmaz<V> F,
            Action<V> muvelet)
        {
            F.Beszur(k);

            muvelet(k);

            g.Szomszedai(k).Bejar(szomszed =>
            {
                if (!F.Eleme(szomszed))
                {
                    MelysegiBejarasRekurzio(
                        g,
                        szomszed,
                        F,
                        muvelet
                    );
                }
            });
        }
    }
}