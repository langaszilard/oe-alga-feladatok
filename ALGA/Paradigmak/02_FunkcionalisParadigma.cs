using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;

namespace OE.ALGA.Paradigmak
{
    public class FeltetelesFeladatTarolo<T> : FeladatTarolo<T>, IEnumerable<T> where T : IVegrehajthato
    {
        public Predicate<T> BejaroFeltetel { get; set; }
        public FeltetelesFeladatTarolo(int kapacitas) : base(kapacitas)
        {
        }
        public void FeltetelesVegrehajtas(Func<T, bool> feltetel)
        {
            for (int i = 0; i < n; i++)
            {
                if (feltetel(tarolo[i]))
                {
                    tarolo[i].Vegrehajtas();
                }
            }
        }

        public override IEnumerator<T> GetEnumerator()
        {
            return new FeltetesFeladatTaroloBejaro<T>(tarolo, n, BejaroFeltetel);
        }
    }

    public class FeltetesFeladatTaroloBejaro<T> : IEnumerator<T>
    {
        readonly T[] tarolo;
        readonly int n;
        int idx;
        Predicate<T> predicate;

        public FeltetesFeladatTaroloBejaro(T[] tarolo, int n, Predicate<T> predicate)
        {
            this.tarolo = tarolo;
            this.n = n;
            this.predicate = predicate;
            idx = -1;
        }

        public T Current => tarolo[idx];

        object IEnumerator.Current => Current;

        public void Dispose()
        {

        }

        public bool MoveNext()
        {
            if (idx == n - 1)
            {
                return false;
            }
            else if (predicate != null)
            {
                idx++;
                if (predicate(tarolo[idx]))
                {
                    return true;
                }
                else
                {
                    return MoveNext();
                }
            }
            else
            {
                idx++;
                return true;
            }
        }
        public void Reset()
        {
            idx = -1;
        }
    }
}
