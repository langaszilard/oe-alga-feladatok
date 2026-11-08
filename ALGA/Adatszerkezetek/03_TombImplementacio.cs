using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    public class TombVerem<T> : Verem<T>
    {
        public T[] E;
        int n;

        public TombVerem(int size)
        {
            E = new T[size];
            n = 0;
        }

        public bool Ures =>n== 0;

        public T Felso()
        {
            return E[n-1];
        }

        public void Verembe(T ertek)
        {
            if (n==E.Length) 
            {
                throw new NincsHelyKivetel();
            }
            else
            {
                E[n] = ertek;
                n++;
            }


        }


        public T Verembol()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            else 
            {
                n--;
                return E[n];

            }

        }
    }


    public class TombSor<T> : Sor<T>
    {
        public T[] E;
        int n;
        int elso=0;
        int utolso=0;

        public TombSor(int size)
        {
            E = new T[size];
            n = 0;
        }

        public bool Ures =>n==0;

        public T Elso()
        {
            return E[elso];
        }

        public void Sorba(T ertek)
        {
            if (n == E.Length)
            {
                throw new NincsHelyKivetel();
            }
            else
            {
                E[utolso] = ertek;
                utolso = (utolso + 1) % E.Length;
                n++;
            }            
        }

        public T Sorbol()
        {
            if (Ures)
            {
                throw new NincsElemKivetel();
            }
            else 
            {
                T help = E[elso];
                elso = (elso + 1) % E.Length;
                n--;
                return help;
            }
        }

        public class TombLista<T> : Lista<T>
        {
            private T[] E;
            private int n;

            public TombLista(int size)
            {
                E = new T[size];
                n = 0;
            }


            public int Elemszam => throw new NotImplementedException();

            public void Bejar(Action<T> muvelet)
            {
                ;
            }

            public void Beszur(int index, T ertek)
            {
                ;
            }

            public void Hozzafuz(T ertek)
            {
                throw new NotImplementedException();
            }

            public T Kiolvas(int index)
            {
                throw new NotImplementedException();
            }

            public void Modosit(int index, T ertek)
            {
                throw new NotImplementedException();
            }

            public void Torol(T ertek)
            {
                throw new NotImplementedException();
            }
        }






    }





}
