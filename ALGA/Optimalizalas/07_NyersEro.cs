using System;

namespace OE.ALGA.Optimalizalas
{
    public class HatizsakProblema
    {
        public int N { get; }
        public int Wmax { get; }
        public int[] w { get; }
        public float[] p { get; }

        public HatizsakProblema(int n, int wmax, int[] w, float[] p)
        {
            N = n;
            Wmax = wmax;
            this.w = w;
            this.p = p;
        }


        public float OsszErtek(bool[]X)
        {
            float s=0;
            for (int i = 0; i < N; i++) 
            {
                if (X[i])
                {
                    s = s + p[i];
                }
            }
            return s;
        }

        public int OsszSuly(bool[] X)
        {
            int s = 0;
            for (int i = 0; i < N; i++)
            {
                if (X[i])
                {
                    s = s + w[i];
                }
            }
            return s;
        }
        public bool Ervenyes(bool[] X)
        {
            if (OsszSuly(X) <= OsszErtek(X))
            {
                return true;
            }
            return false;
        }
    }

    public class NyersEro<T>
    {
        int m;
        Func<int, T> generator;
        Func<T, float> josag;
        public int LepesSzam { get; private set; }
        public NyersEro(int m, Func<int, T> generator, Func<T, float> josag)
        {
            this.m = m;
            this.generator = generator;
            this.josag = josag;
        }

        public T OptimalisMegoldas()
        {
            T o = generator(1);
            for (int i = 2; i <= m; i++)
            {
                T x = generator(i);
                LepesSzam++;
                if (josag(x) > josag(o))
                {
                    o = x;
                }
            }
            return o;
        }


    }





}
