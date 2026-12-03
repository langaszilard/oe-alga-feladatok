using System;
using OE.ALGA.Adatszerkezetek;

namespace OE.ALGA.Adatszerkezetek
{
    // 12. heti labor feladat - Tesztek: 12_SulyozottGrafTesztek.cs

    public class SulyozottEgeszGrafEl : EgeszGrafEl, SulyozottGrafEl<int>
    {
        public int Honnan => base.Honnan;
        public int Hova => base.Hova;
        public float Suly { get; }

        float SulyozottGrafEl<int>.Suly => Suly;

        public SulyozottEgeszGrafEl(int honnan, int hova, float s) : base(honnan, hova)
        {
            Suly = s;
        }
    }

    public class CsucsmatrixSulyozottEgeszGraf : SulyozottGraf<int, SulyozottEgeszGrafEl>
    {
        private int n;
        public float[,] M;
        public int CsucsokSzama
        {
            get
            {
                return n;
            }
        }
        public int ElekSzama
        {
            get
            {
                int count = 0;
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (M[i, j] != 0)
                        {
                            count++;
                        }
                    }
                }
                return count;
            }
        }

        Halmaz<int> Graf<int, SulyozottEgeszGrafEl>.Csucsok
        {
            get
            {
                FaHalmaz<int> csucsok = new FaHalmaz<int>();
                for (int i = 0; i < n; i++)
                {
                    csucsok.Beszur(i);
                }

                return csucsok;
            }
        }

        Halmaz<SulyozottEgeszGrafEl> Graf<int, SulyozottEgeszGrafEl>.Elek
        {
            get
            {
                return Elek;
            }
        }

        public Halmaz<int> Csucsok
        {
            get
            {
                FaHalmaz<int> csucsok = new FaHalmaz<int>();
                for (int i = 0; i < n; i++)
                {
                    csucsok.Beszur(i);
                }

                return csucsok;
            }
        }

        public Halmaz<SulyozottEgeszGrafEl> Elek
        {
            get
            {
                FaHalmaz<SulyozottEgeszGrafEl> elek = new FaHalmaz<SulyozottEgeszGrafEl>();

                for (int i = 0; i < M.GetLength(0); i++)
                {
                    for (int j = 0; j < M.GetLength(1); j++)
                    {
                        if (M[i, j] != 0)
                        {
                            elek.Beszur(new SulyozottEgeszGrafEl(i, j, (int)M[i, j]));
                        }
                    }
                }

                return elek;
            }
        }

        public CsucsmatrixSulyozottEgeszGraf(int csucsokSzama)
        {
            n = csucsokSzama;
            M = new float[n, n];
        }

        public void UjEl(int honnan, int hova, float suly)
        {
            M[honnan, hova] = suly;
        }

        public float Suly(int honnan, int hova)
        {
            if (!VezetEl(honnan, hova))
            {
                throw new NincsElKivetel();
            }
            return M[honnan, hova];
        }

        public bool VezetEl(int honnan, int hova)
        {
            return M[honnan, hova] != 0;
        }

        public Halmaz<int> Szomszedai(int csucs)
        {
            FaHalmaz<int> szomszedok = new FaHalmaz<int>();

            for (int i = 0; i < n; i++)
            {
                if (M[csucs, i] != 0)
                {
                    szomszedok.Beszur(i);
                }
            }

            return szomszedok;
        }
    }

    public class Utkereses
    {
        public static Szotar<V, float> Dijkstra<V, E>(SulyozottGraf<V, E> g, V start)
        {
            var szotar = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);


            HasitoSzotarTulcsordulasiTerulettel<V, bool> feldolgozott =
                new HasitoSzotarTulcsordulasiTerulettel<V, bool>(
                    g.CsucsokSzama
                );

            g.Csucsok.Bejar(x =>
            {
                szotar.Beir(x, float.PositiveInfinity);
                feldolgozott.Beir(x, false);
            });

            szotar.Beir(start, 0.0f);

            for (int i = 0; i < g.CsucsokSzama; i++)
            {
                V aktualis = default(V);
                float legkisebb = float.PositiveInfinity;
                bool talalt = false;

                g.Csucsok.Bejar(x =>
                {
                    if (!feldolgozott.Kiolvas(x))
                    {
                        float tavolsagX = szotar.Kiolvas(x);

                        if (!talalt || tavolsagX < legkisebb)
                        {
                            legkisebb = tavolsagX;
                            aktualis = x;
                            talalt = true;
                        }
                    }
                });

                if (!talalt || float.IsPositiveInfinity(legkisebb))
                {
                    break;
                }

                feldolgozott.Beir(aktualis, true);

                g.Szomszedai(aktualis).Bejar(szomszed =>
                {
                    if (!feldolgozott.Kiolvas(szomszed))
                    {
                        float ujTavolsag =
                            szotar.Kiolvas(aktualis)
                            + g.Suly(aktualis, szomszed);

                        if (ujTavolsag < szotar.Kiolvas(szomszed))
                        {
                            szotar.Beir(szomszed, ujTavolsag);
                        }
                    }
                });
            }

            return szotar;
        }
    }

    public class FeszitofaKereses
    {
        public static Szotar<V, V> Prim<V, E>(SulyozottGraf<V, E> g, V start)
        {
            HasitoSzotarTulcsordulasiTerulettel<V, float> kulcs =
                new HasitoSzotarTulcsordulasiTerulettel<V, float>(
                    g.CsucsokSzama
                );

            HasitoSzotarTulcsordulasiTerulettel<V, V> szulo =
                new HasitoSzotarTulcsordulasiTerulettel<V, V>(
                    g.CsucsokSzama
                );

            HasitoSzotarTulcsordulasiTerulettel<V, bool> feldolgozott =
                new HasitoSzotarTulcsordulasiTerulettel<V, bool>(
                    g.CsucsokSzama
                );

            g.Csucsok.Bejar(x =>
            {
                kulcs.Beir(x, float.PositiveInfinity);
                feldolgozott.Beir(x, false);
            });

            kulcs.Beir(start, 0.0f);

            for (int i = 0; i < g.CsucsokSzama; i++)
            {
                V aktualis = default(V);
                float legkisebb = float.PositiveInfinity;
                bool talalt = false;

                g.Csucsok.Bejar(x =>
                {
                    if (!feldolgozott.Kiolvas(x))
                    {
                        float aktualisKulcs = kulcs.Kiolvas(x);

                        if (!talalt || aktualisKulcs < legkisebb)
                        {
                            legkisebb = aktualisKulcs;
                            aktualis = x;
                            talalt = true;
                        }
                    }
                });

                if (!talalt)
                {
                    break;
                }

                feldolgozott.Beir(aktualis, true);

                g.Szomszedai(aktualis).Bejar(szomszed =>
                {
                    if (!feldolgozott.Kiolvas(szomszed))
                    {
                        float suly = g.Suly(aktualis, szomszed);

                        if (suly < kulcs.Kiolvas(szomszed))
                        {
                            kulcs.Beir(szomszed, suly);
                            szulo.Beir(szomszed, aktualis);
                        }
                    }
                });
            }

            return szulo;
        }

        public static Halmaz<E> Kruskal<V, E>(SulyozottGraf<V, E> g) where E : SulyozottGrafEl<V>, IComparable<E>
        {
            FaHalmaz<E> eredmeny = new FaHalmaz<E>();

            E[] elek = new E[g.ElekSzama];

            int index = 0;

            g.Elek.Bejar(e =>
            {
                elek[index] = e;
                index++;
            });

            for (int i = 0; i < elek.Length - 1; i++)
            {
                for (int j = i + 1; j < elek.Length; j++)
                {
                    if (elek[j].Suly < elek[i].Suly)
                    {
                        E seged = elek[i];
                        elek[i] = elek[j];
                        elek[j] = seged;
                    }
                }
            }

            HasitoSzotarTulcsordulasiTerulettel<V, V> szulo =
                new HasitoSzotarTulcsordulasiTerulettel<V, V>(
                    g.CsucsokSzama
                );

            g.Csucsok.Bejar(x =>
            {
                szulo.Beir(x, x);
            });

            Func<V, V> Gyoker = (x) =>
            {
                V aktualis = x;

                while (!szulo.Kiolvas(aktualis).Equals(aktualis))
                {
                    aktualis = szulo.Kiolvas(aktualis);
                }

                return aktualis;
            };

            for (int i = 0; i < elek.Length; i++)
            {
                E el = elek[i];

                V honnan = Gyoker(el.Honnan);
                V hova = Gyoker(el.Hova);

                if (!honnan.Equals(hova))
                {
                    eredmeny.Beszur(el);

                    szulo.Beir(honnan, hova);
                }
            }

            return eredmeny;
        }
    }
}