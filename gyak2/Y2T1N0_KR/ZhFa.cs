//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace OE.ALGA.Adatszerkezetek.Y2T1N0_KR
//{
//    internal class ZhFa
//    {
//        public class FaElem<T> where T : IComparable
//        {
//            public T tart;
//            public FaElem<T> bal;
//            public FaElem<T> jobb;
//            public int darabszam;                       // a)

//            public FaElem(T tart, FaElem<T> bal, FaElem<T> jobb)
//            {
//                this.tart = tart;
//                this.bal = bal;
//                this.jobb = jobb;
//                darabszam = 1;
//            }
//        }

//        // b) beszúrás
//        protected static FaElem<T> RBeszur(FaElem<T> p, T ertek)
//        {
//            if (p == null)
//                return new FaElem<T>(ertek, null, null);

//            int o = p.tart.CompareTo(ertek);
//            if (o > 0) p.bal = RBeszur(p.bal, ertek);
//            else if (o < 0) p.jobb = RBeszur(p.jobb, ertek);
//            else p.darabszam++;              // már benne van: csak számolunk
//            return p;
//        }

//        // c) törlés
//        protected static FaElem<T> RTorol(FaElem<T> p, T ertek)
//        {
//            if (p == null)
//                throw new NincsElemKivetel();

//            int o = p.tart.CompareTo(ertek);
//            if (o > 0) p.bal = RTorol(p.bal, ertek);
//            else if (o < 0) p.jobb = RTorol(p.jobb, ertek);
//            else
//            {
//                if (p.darabszam > 1)                    // több példány: csak csökkentünk
//                {
//                    p.darabszam--;
//                    return p;
//                }
//                if (p.bal == null) return p.jobb;
//                if (p.jobb == null) return p.bal;
//                p.bal = DuplaTorles(p, p.bal);
//            }
//            return p;
//        }

//        protected static FaElem<T> DuplaTorles(FaElem<T> e, FaElem<T> r)
//        {
//            if (r.jobb != null)
//            {
//                r.jobb = DuplaTorles(e, r.jobb);
//                return r;
//            }
//            e.tart = r.tart;
//            e.darabszam = r.darabszam;                  // FONTOS: a darabszám is átmegy!
//            return r.bal;
//        }

//        // d) elemszám és magasság
//        protected static int RElemszam(FaElem<T> p)
//        {
//            if (p == null) return 0;
//            return p.darabszam + RElemszam(p.bal) + RElemszam(p.jobb);
//        }

//        protected static int RMagassag(FaElem<T> p)
//        {
//            if (p == null) return 0;
//            return 1 + Math.Max(RMagassag(p.bal), RMagassag(p.jobb));
//        }

//        public int Elemszam => RElemszam(gyoker);
//        public int Magassag => RMagassag(gyoker);
//    }
//}
