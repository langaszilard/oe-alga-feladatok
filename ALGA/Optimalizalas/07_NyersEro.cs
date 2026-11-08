using System;

namespace OE.ALGA.Optimalizalas
{
    public class HatizsakProblema
    {
        public HatizsakProblema(int n, int wmax, int[] w, float[] p)
        {
            this.n = n;
            Wmax = wmax;
            this.w = w;
            this.p = p;
        }

        public int n { get; }
        public int Wmax { get; }
        public int[] w { get; }
        public float[] p { get; }



        public int OsszSuly(bool[] pakolas)
        {
            int sum = 0;

            for (int i = 0; i < n; i++)
            {
                if (pakolas[i])
                    sum += w[i];
            }

            return sum;
        }

        public double OsszErtek(bool[] pakolas)
        {
            double sum = 0;

            for (int i = 0; i < n; i++)
            {
                if (pakolas[i])
                    sum += p[i];
            }

            return sum;
        }

        public bool Ervenyes(bool[] pakolas)
        {
            return OsszSuly(pakolas) <= Wmax;
        }
    }
    public class NyersEro<T>
    {
        private int m;
        private Func<int, T> generator;
        private Func<T, double> josag;

        public int LepesSzam { get; private set; }

        public NyersEro(int m, Func<int, T> generator, Func<T, double> josag)
        {
            this.m = m;
            this.generator = generator;
            this.josag = josag;
            LepesSzam = 0;
        }

        public T OptimalisMegoldas()
        {
            LepesSzam = 0;

            T optimalis = generator(1);
            double maxJosag = josag(optimalis);

            for (int i = 2; i <= m; i++)
            {
                T aktualis = generator(i);
                double aktualisJosag = josag(aktualis);

                LepesSzam++;

                if (aktualisJosag > maxJosag)
                {
                    optimalis = aktualis;
                    maxJosag = aktualisJosag;
                }
            }

            return optimalis;
        }
    }



    public class NyersEroHatizsakPakolas
    {
        private HatizsakProblema problema;

        private bool[] optimalisPakolas = Array.Empty<bool>();

        private bool optimalizalva = false;

        public int LepesSzam { get; private set; }

        public NyersEroHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
            LepesSzam = 0;
        }

        public bool[] Generator(int i)
        {
            int n = problema.n;
            int szam = i - 1;
            bool[] pakolas = new bool[n];

            for (int j = 0; j < n; j++)
            {
                pakolas[j] = szam % 2 == 1;
                szam = szam / 2;
            }

            return pakolas;
        }

        public double Josag(bool[] pakolas)
        {
            if (!problema.Ervenyes(pakolas))
            {
                return -1;
            }

            return problema.OsszErtek(pakolas);
        }

        public bool[] OptimalisMegoldas()
        {
            if (optimalizalva)
            {
                return (bool[])optimalisPakolas.Clone();
            }

            if (problema.n >= 31)
            {
                throw new ArgumentException("Tul sok targy.");
            }

            int m = 1 << problema.n;

            NyersEro<bool[]> megoldo =
                new NyersEro<bool[]>(m, Generator, Josag);

            optimalisPakolas = megoldo.OptimalisMegoldas();

            LepesSzam = megoldo.LepesSzam;

            optimalizalva = true;

            return (bool[])optimalisPakolas.Clone();
        }

        public double OptimalisErtek()
        {
            if (!optimalizalva)
            {
                OptimalisMegoldas();
            }

            return problema.OsszErtek(optimalisPakolas);
        }
    }

}