using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;

namespace OE.ALGA.Paradigmak
{
    // 1. heti labor feladat - Tesztek: 01_ImperativParadigmaTesztek.cs

    public interface IVegrehajthato
    {
        void Vegrehajtas();
    }

    public interface IFuggo
    {
        public bool FuggosegTeljesul { get; }
    }
    public class TaroloMegteltKivetel : Exception { }
    public class FeladatTarolo<T>:IEnumerable<T> where T : IVegrehajthato
    {
        protected T[] tarolo;
        protected int n;
        public FeladatTarolo(int kapacitas)
        {
            tarolo = new T[kapacitas];
            n = 0;
        }
        public void Felvesz(T feladat)
        {
            if (n >= tarolo.Length)
            {
                throw new TaroloMegteltKivetel();
            }
            tarolo[n++] = feladat;
        }
        public virtual void MindentVegrehajt()
        {
            for (int i = 0; i < n; i++)
            {
                tarolo[i].Vegrehajtas();
            }
        }
        public virtual IEnumerator<T> GetEnumerator()
        {
            return new FeladatTaroloBejaro<T>(tarolo, n);
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator(); 
        }


    }
    public class FuggoFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato, IFuggo 
    {
        public FuggoFeladatTarolo(int kapacitas) : base(kapacitas) { }


        public override void MindentVegrehajt()
        {
            for (int i = 0; i < n; i++)
            {
                if (tarolo[i].FuggosegTeljesul)
                {
                    tarolo[i].Vegrehajtas();
                }
            }
        }

    }
    class FeladatTaroloBejaro<T> : IEnumerator<T>
    {
        readonly T[] tarolo;
        readonly int n;

        public FeladatTaroloBejaro(T[] tarolo, int n)
        {
            this.tarolo = tarolo;
            this.n = n;
        }
        int aktualisTindex = -1;

        public T Current
        {
            get
            {
                return tarolo[aktualisTindex];
            }
        }

        object IEnumerator.Current => Current;

        public void Dispose()
        {

        }
        public bool MoveNext()
        {
            if (aktualisTindex == n - 1)
                return false;
            else
            {
                aktualisTindex++;
                return true;
            }
        }
        public void Reset()
        {
            aktualisTindex = -1;
        }
    }
}

