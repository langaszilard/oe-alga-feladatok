using System;

namespace OE.ALGA.Adatszerkezetek
{
    // 11. heti labor feladat - Tesztek: 11_KupacTesztek.cs

    public class Kupac<T>
    {
        protected T[] E { get; set; }

        public int n { get; protected set; }

        public Func<T, T, bool> nagyobbPrioritas { get; set; }

        public Kupac(T[] e, int db, Func<T, T, bool> nagyobbPrioritas)
        {
            E = e;
            n = db;
            this.nagyobbPrioritas = nagyobbPrioritas;

            KupacotEpit();
        }

        public static int Bal(int i)
        {
            return 2 * i + 1;
        }

        public static int Jobb(int i)
        {
            return 2 * i + 2;
        }

        public static int Szulo(int i)
        {
            return (i - 1) / 2;
        }

        protected void Kupacol(int i)
        {
            int max = i;

            int b = Bal(i);
            int j = Jobb(i);

            if (b < n && nagyobbPrioritas(E[b], E[max]))
            {
                max = b;
            }

            if (j < n && nagyobbPrioritas(E[j], E[max]))
            {
                max = j;
            }

            if (max != i)
            {
                T temp = E[i];
                E[i] = E[max];
                E[max] = temp;

                Kupacol(max);
            }
        }

        protected void KupacotEpit()
        {
            for (int i = n / 2 - 1; i >= 0; i--)
            {
                Kupacol(i);
            }
        }
    }


    public class KupacRendezes<T> : Kupac<T> where T : IComparable<T>
    {
        public KupacRendezes(T[] e)
            : base(e, e.Length, (x, y) => x.CompareTo(y) > 0)
        {
        }

        public void Rendezes()
        {
            KupacotEpit();

            for (int i = n - 1; i >= 1; i--)
            {
                T temp = E[0];
                E[0] = E[i];
                E[i] = temp;

                n--;

                Kupacol(0);
            }
        }
    }


    public class KupacPrioritasosSor<T> : Kupac<T>, PrioritasosSor<T>
    {
        public bool Ures
        {
            get
            {
                return n == 0;
            }
        }

        public KupacPrioritasosSor(
            int meret,
            Func<T, T, bool> nagyobbPrioritas)
            : base(new T[meret], 0, nagyobbPrioritas)
        {
        }

        private void KulcsotFelvisz(int i)
        {
            while (i > 0)
            {
                int sz = Szulo(i);

                if (nagyobbPrioritas(E[i], E[sz]))
                {
                    T temp = E[i];
                    E[i] = E[sz];
                    E[sz] = temp;

                    i = sz;
                }
                else
                {
                    break;
                }
            }
        }

        public void Sorba(T ertek)
        {
            if (n >= E.Length)
            {
                throw new NincsHelyKivetel();
            }

            E[n] = ertek;
            n++;

            KulcsotFelvisz(n - 1);
        }

        public T Sorbol()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }

            T max = E[0];

            E[0] = E[n - 1];

            n--;

            if (n > 0)
            {
                Kupacol(0);
            }

            return max;
        }

        public T Elso()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }

            return E[0];
        }

        public void Frissit(T elem)
        {
            int i = 0;

            while (i < n && !E[i].Equals(elem))
            {
                i++;
            }

            if (i >= n)
            {
                throw new NincsElemKivetel();
            }

            KulcsotFelvisz(i);
            Kupacol(i);
        }
    }
}