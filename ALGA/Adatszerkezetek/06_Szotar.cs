using System;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    public class SzotarElem<K, T>
    {
        public K kulcs;
        public T tart;

        public SzotarElem(K kulcs, T tart)
        {
            this.kulcs = kulcs;
            this.tart = tart;
        }
    }

    public class HasitoSzotarTulcsordulasiTerulettel<K, T> : Szotar<K, T>
    {
        private SzotarElem<K, T>[] E;
        private Func<K, int> h;
        private LinkedList<SzotarElem<K, T>> U;

        public HasitoSzotarTulcsordulasiTerulettel(int meret, Func<K, int> hasitoFuggveny)
        {
            if (meret <= 0) throw new ArgumentException("A meretnek pozitiv szamnak kell lennie.", nameof(meret));

            E = new SzotarElem<K, T>[meret];
            U = new LinkedList<SzotarElem<K, T>>();

            h = x =>
            {
                int hash = hasitoFuggveny(x);
                return (hash % E.Length + E.Length) % E.Length;
            };
        }

        public HasitoSzotarTulcsordulasiTerulettel(int meret)
            : this(meret, x => x != null ? x.GetHashCode() : 0)
        {
        }

        private SzotarElem<K, T>? KulcsKeres(K kulcs)
        {
            if (kulcs == null) return null;

            int index = h(kulcs);

            if (E[index] != null && EqualityComparer<K>.Default.Equals(E[index]!.kulcs, kulcs))
            {
                return E[index];
            }

            foreach (var elem in U)
            {
                if (EqualityComparer<K>.Default.Equals(elem.kulcs, kulcs))
                {
                    return elem;
                }
            }

            return null;
        }

        public void Beir(K kulcs, T tart)
        {
            var levoElem = KulcsKeres(kulcs);
            if (levoElem != null)
            {
                levoElem.tart = tart;
                return;
            }

            var ujElem = new SzotarElem<K, T>(kulcs, tart);
            int index = h(kulcs);

            if (E[index] == null)
            {
                E[index] = ujElem;
            }
            else
            {
                U.AddLast(ujElem);
            }
        }

        public T Kiolvas(K kulcs)
        {
            var elem = KulcsKeres(kulcs);
            if (elem != null)
            {
                return elem.tart;
            }

            throw new HibasKulcsKivetel();
        }

        public void Torol(K kulcs)
        {
            if (kulcs == null)
            {
                throw new HibasKulcsKivetel();
            }

            int index = h(kulcs);

            if (E[index] != null && EqualityComparer<K>.Default.Equals(E[index]!.kulcs, kulcs))
            {
                E[index] = null!;
                return;
            }

            var node = U.First;
            while (node != null)
            {
                if (EqualityComparer<K>.Default.Equals(node.Value.kulcs, kulcs))
                {
                    U.Remove(node);
                    return;
                }
                node = node.Next;
            }

            throw new HibasKulcsKivetel();
        }
    }
}
