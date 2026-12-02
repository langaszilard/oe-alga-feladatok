using System;
using System.Security.Cryptography.X509Certificates;

namespace OE.ALGA.Optimalizalas
{
    public class VisszalepesesOptimalizacio<T>
    {
        protected int n;
        protected int[] M;
        protected T[,] R;
        protected Func<int,T,bool> ft;
        protected Func<int, T, T[],bool> fk;
        protected Func<T[], float> josag;

        public VisszalepesesOptimalizacio(int n, int[] m, T[,] r, Func<int, T, bool> ft, Func<int, T, T[], bool> fk, Func<T[], float> josag)
        {
            this.n = n;
            M = m;
            R = r;
            this.ft = ft;
            this.fk = fk;
            this.josag = josag;
            this.LepesSzam = 0;
        }
        public int LepesSzam { get; protected set; }

        public T[] OptimalisMegoldas()
        {
            bool van = false;
            T[] E = new T[n];
            T[] O = new T[n];
            Backtrack(0, E, ref van, O);
            return O;
        }

        protected virtual void Backtrack(int szint, T[] E,ref bool van, T[] O)
        {
            int i = -1;
            while (i < M[szint]-1)
            {
                this.LepesSzam++;
                i++;

                if (ft(szint, R[szint,i]))
                {
                    if (fk(szint, R[szint,i], E))
                    {                    
                        E[szint]=R[szint,i];
                        if (szint == n - 1)
                        {
                            if (!van || josag(E) > josag(O))
                            {
                                Array.Copy(E, O, E.Length);
                            }
                            van = true;
                        }
                        else
                        {
                            Backtrack(szint + 1, E, ref van, O);
                        }
                    }
                }
            }
        }
    }
    //public class VisszalepesesHatizsakPakolas
    //{
    //    HatizsakProblema problema;

    //    public VisszalepesesHatizsakPakolas(HatizsakProblema problema)
    //    {
    //        this.problema = problema;
    //    }

    //    public int LepesSzam { get; private set; }

    //    public bool[] OptimalisMegoldas()
    //    {
    //        bool[,] R = new bool[problema.n, 2];
    //        int[] M = new int[problema.n];

    //        for (int i = 0; i < problema.n; i++)
    //        {
    //            R[i, 0] = true;
    //            R[i, 1] = false;
    //        }
    //        VisszalepesesOptimalizacio<bool> visszalepesesOptimalizacio = new VisszalepesesOptimalizacio<bool>(problema.n, M, R, (szint, ertek) => true, (szint, ertek, E) =>
    //        {
    //            var jel = problema.OsszSuly(E); if (ertek)
    //            {
    //                jel += problema.w[szint];
    //            }
    //            return jel<=problema.Wmax;
    //        },(r => problema.OsszErtek(R)));
    //        var temp= visszalepesesOptimalizacio.OptimalisMegoldas();
    //        LepesSzam=visszalepesesOptimalizacio.LepesSzam;

    //        return temp;
    //    }
    //    public int OptimalisErtek()
    //    {
    //        bool[] oe = OptimalisMegoldas();
    //        return (int)problema.OsszErtek(oe);
    //    }
    //}
    public class SzetvalasztasEsKorlatozasOptimalizacio()
    {

    }

















}
