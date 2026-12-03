using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    public class TombVerem<T> : Verem<T>
    {
        private T[] E;
        private int n;

        public bool Ures => n == 0;

        public TombVerem(int meret)
        {
            E = new T[meret];
            n = 0;
        }

        public void Verembe(T ertek)
        {
            if (n == E.Length)
                throw new NincsHelyKivetel();

            E[n++] = ertek;
        }

        public T Verembol()
        {
            if (Ures)
                throw new NincsElemKivetel();

            return E[--n];
        }

        public T Felso()
        {
            if (Ures)
                throw new NincsElemKivetel();

            return E[n - 1];
        }
    }

    public class TombSor<T> : Sor<T>
    {
        private T[] E;
        private int e;
        private int u;
        private int n;

        public bool Ures => n == 0;

        public TombSor(int meret)
        {
            E = new T[meret];
            e = 0;
            u = 0;
            n = 0;
        }

        public void Sorba(T ertek)
        {
            if (n == E.Length)
                throw new NincsHelyKivetel();

            E[u] = ertek;
            u = (u + 1) % E.Length;
            n++;
        }

        public T Sorbol()
        {
            if (Ures)
                throw new NincsElemKivetel();

            T ertek = E[e];
            e = (e + 1) % E.Length;
            n--;

            return ertek;
        }

        public T Elso()
        {
            if (Ures)
                throw new NincsElemKivetel();

            return E[e];
        }
    }

    public class TombLista<T> : Lista<T>, IEnumerable<T>
    {
        private T[] E;
        private int n;

        public int Elemszam => n;

        public TombLista() : this(4)
        {
        }

        public TombLista(int meret)
        {
            E = new T[meret];
            n = 0;
        }

        public T Kiolvas(int index)
        {
            if (index < 0 || index >= n)
                throw new HibasIndexKivetel();

            return E[index];
        }

        public void Modosit(int index, T ertek)
        {
            if (index < 0 || index >= n)
                throw new HibasIndexKivetel();

            E[index] = ertek;
        }

        public void Hozzafuz(T ertek)
        {
            Beszur(n, ertek);
        }

        public void Beszur(int index, T ertek)
        {
            if (index < 0 || index > n)
                throw new HibasIndexKivetel();

            if (n == E.Length)
            {
                int ujMeret = E.Length == 0 ? 1 : E.Length * 2;
                T[] ujE = new T[ujMeret];

                for (int i = 0; i < n; i++)
                    ujE[i] = E[i];

                E = ujE;
            }

            for (int i = n; i > index; i--)
                E[i] = E[i - 1];

            E[index] = ertek;
            n++;
        }

        public void Torol(T ertek)
        {
            int i = 0;

            while (i < n)
            {
                if (EqualityComparer<T>.Default.Equals(E[i], ertek))
                {
                    for (int j = i; j < n - 1; j++)
                        E[j] = E[j + 1];

                    n--;
                    E[n] = default!;
                }
                else
                {
                    i++;
                }
            }
        }

        public void Bejar(Action<T> muvelet)
        {
            for (int i = 0; i < n; i++)
                muvelet(E[i]);
        }

        public TombListaBejaro<T> GetEnumerator()
        {
            return new TombListaBejaro<T>(E, n);
        }

        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class TombListaBejaro<T> : IEnumerator<T>
    {
        private T[] E;
        private int n;
        private int aktualisIndex;

        public T Current => E[aktualisIndex];

        object IEnumerator.Current => Current!;

        public TombListaBejaro(T[] E, int n)
        {
            this.E = E;
            this.n = n;
            aktualisIndex = -1;
        }

        public bool MoveNext()
        {
            if (aktualisIndex + 1 >= n)
                return false;

            aktualisIndex++;
            return true;
        }

        public void Reset()
        {
            aktualisIndex = -1;
        }

        public void Dispose()
        {
        }
    }
}