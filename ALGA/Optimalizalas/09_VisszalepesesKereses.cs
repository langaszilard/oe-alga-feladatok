using Microsoft.Win32.SafeHandles;
using System;

namespace OE.ALGA.Optimalizalas
{
    // 9. heti labor feladat - Tesztek: 09VisszalepesesKeresesTesztek.cs

    public class VisszalepesesOptimalizacio<T>
    {
        protected int n;
        protected int[] M;
        protected T[,] R;
        protected Func<int, T, bool> ft;
        protected Func<int, T, T[], bool> fk;
        protected Func<T[], double> josag;
        public int LepesSzam { get; protected set; }

        public VisszalepesesOptimalizacio(int n, int[] m, T[,] r, Func<int, T, bool> ft, Func<int, T, T[], bool> fk, Func<T[], double> josag)
        {
            this.n = n;
            M = m;
            R = r;
            this.ft = ft;
            this.fk = fk;
            this.josag = josag;
            this.LepesSzam = 0;
        }

        protected virtual void Backtrack(int szint, T[] E, ref bool van, T[] o)
        {
            int i = -1;
            while (i < M[szint] - 1)
            {
                this.LepesSzam++;
                i++;
                if (ft(szint, R[szint, i]))
                {
                    if (fk(szint, R[szint, i], E))
                    {
                        E[szint] = R[szint, i];
                        if (szint == n - 1)
                        {
                            if (!van || josag(E) > josag(o))
                            {
                                Array.Copy(E, o, E.Length);
                            }
                            van = true;
                        }
                        else
                        {
                            Backtrack(szint + 1, E, ref van, o);
                        }
                    }
                }
            }
        }

        public T[] OptimalisMegoldas()
        {
            bool van = false;
            T[] E = new T[n];
            T[] o = new T[n];
            Backtrack(0, E, ref van, o);
            return o;
        }
    }

    public class VisszalepesesHatizsakPakolas
    {
        protected HatizsakProblema problema;

        public VisszalepesesHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        public int LepesSzam { get; set; }

        public virtual bool[] OptimalisMegoldas()
        {
            int[] M = new int[problema.n];
            bool[,] R = new bool[problema.n, 2];

            for (int i = 0; i < problema.n; i++)
            {
                R[i, 0] = true;
                R[i, 1] = false;
                M[i] = 2;
            }

            VisszalepesesOptimalizacio<bool> opt = new VisszalepesesOptimalizacio<bool>(problema.n, M, R,
                (szint, ertek) => true,
                (szint, ertek, E) =>
                {
                    var jel = problema.OsszSuly(E);
                    if (ertek)
                    {
                        jel += problema.w[szint];
                    }
                    return jel <= problema.Wmax;
                },
                (r) => (float)problema.OsszErtek(r));

            var temp = opt.OptimalisMegoldas();
            LepesSzam = opt.LepesSzam;
            return temp;
        }

        public int OptimalisErtek()
        {
            bool[] pakolas = OptimalisMegoldas();
            return (int)problema.OsszErtek(pakolas);
        }
    }

    public class SzetvalasztasEsKorlatozasOptimalizacio<T> : VisszalepesesOptimalizacio<T>
    {
        protected Func<int, T[], double> fb;

        public SzetvalasztasEsKorlatozasOptimalizacio(
            int n, int[] m, T[,] r,
            Func<int, T, bool> ft,
            Func<int, T, T[], bool> fk,
            Func<T[], double> josag,
            Func<int, T[], double> fb)
            : base(n, m, r, ft, fk, josag)
        {
            this.fb = fb;
        }

        protected override void Backtrack(int szint, T[] E, ref bool van, T[] o)
        {
            int i = -1;
            while (i < M[szint] -1 )
            {
                
                this.LepesSzam++;
                i++;
                if (ft(szint, R[szint, i]))
                {
                    if (fk(szint, R[szint, i], E))
                    {
                        E[szint] = R[szint, i];
                        if (szint == n - 1)
                        {
                            if (!van || josag(E) > josag(o))
                            {
                                Array.Copy(E, o, E.Length);
                            }
                            van = true;
                        }
                        else
                        {
                            for (int j = szint + 1; j < n; j++)
                            {
                                E[j] = default(T)!;
                            }

                            double currentVal = josag(E);
                            double upperBound = currentVal + fb(szint, E);

                            if (!van || upperBound > josag(o))
                            {
                                Backtrack(szint + 1, E, ref van, o);
                            }
                        }
                    }
                }
            }
        }
    }

    public class SzetvalasztasEsKorlatozasHatizsakPakolas : VisszalepesesHatizsakPakolas
    {
        public SzetvalasztasEsKorlatozasHatizsakPakolas(HatizsakProblema problema) : base(problema)
        {
        }

        public override bool[] OptimalisMegoldas()
        {
            int[] M = new int[problema.n];
            bool[,] R = new bool[problema.n, 2];

            for (int i = 0; i < problema.n; i++)
            {
                R[i, 0] = true;
                R[i, 1] = false;
                M[i] = 2;
            }

            SzetvalasztasEsKorlatozasOptimalizacio<bool> opt = new SzetvalasztasEsKorlatozasOptimalizacio<bool>(
                problema.n, M, R,
                (szint, ertek) => true,
                (szint, ertek, E) =>
                {
                    var jel = problema.OsszSuly(E);
                    if (ertek)
                    {
                        jel += problema.w[szint];
                    }
                    return jel <= problema.Wmax;
                },
                (r) => (float)problema.OsszErtek(r),
                (szint, E) =>
                {

                    float currentWeight = 0;
                    for (int i = 0; i <= szint; i++)
                    {
                        if (E[i]) currentWeight += problema.w[i];
                    }

                    float remainingWeight = problema.Wmax - currentWeight;
                    float bound = 0;

                    for (int i = szint + 1; i < problema.n; i++)
                    {
                        if (problema.w[i] <= remainingWeight)
                        {
                            remainingWeight -= problema.w[i];
                            bound += problema.p[i];
                        }
                        else
                        {
                            bound += problema.p[i] * (remainingWeight / problema.w[i]);
                            break;
                        }
                    }
                    return bound;
                });

            var temp = opt.OptimalisMegoldas();
            LepesSzam = opt.LepesSzam;
            return temp;
        }
    }
}