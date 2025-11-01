using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAMENSG225
{
    class Vector
    {

        const int MAX = 101;
        private int[] v;
        private int n;

        public Vector()
        {
            n = 0;
            v = new int[MAX];
        }

        public void CargarRnd(int n1, int a, int b)
        {
            Random r = new Random();
            int i;
            n = n1;

            for (i = 1; i <= n; i++)
            {
                v[i] = r.Next(a, b);
            }
        }

        public string Descargar()
        {
            string s = "";
            int i;

            for (i = 1; i <= n; i++)
            {
                s = s + v[i] + "\x0009";
            }

            return s;
        }


        //EXAMEN

        //pregunta 1
        public void ejer1_InvertirMultiplos(int m)
        {
            int izq = m;
            int der = (n / m) * m;


            while (izq < der)
            {

                int aux = v[izq];
                v[izq] = v[der];
                v[der] = aux;


                izq = izq + m;
                der = der - m;
            }
        }



        //pregunta 2

        public void ejer2_SegmentarParImparRango(int a, int b)
        {
            int k = a;


            for (int i = a; i <= b; i++)
            {
                if (v[i] % 2 == 0)  // par
                {
                    Inter(i, k);
                    k++;
                }
            }



            OrdenarAscRango(a, k - 1);
            OrdenarAscRango(k, b);
        }
        public void Inter(int p1, int p2)
        {
            int aux;
            aux = v[p1];
            v[p1] = v[p2];
            v[p2] = aux;
        }


        public void OrdenarAscRango(int a, int b)
        {
            for (int i = a; i <= b - 1; i++)
            {
                for (int j = i + 1; j <= b; j++)
                {
                    if (v[j] < v[i])
                    {
                        Inter(i, j);
                    }
                }
            }
        }



    }
}
