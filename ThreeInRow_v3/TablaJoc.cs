using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThreeInRow_v3
{
    public class TablaJoc
    {

        private Simbol[,] tabla;
        private const int Dimensiune = 3;

        public TablaJoc()
        {
            tabla = new Simbol[Dimensiune, Dimensiune];
        }

        public bool puneSimbol(int rand, int coloana, Simbol simbol)
        {
            if (rand < 0 || rand >= Dimensiune || coloana < 0 || coloana >= Dimensiune)
            {
                return false;
            }

            if (tabla[rand, coloana] == Simbol.Niciunul)
            {
                tabla[rand, coloana] = simbol;
                return true;
            }
            return false;
        }

        public Simbol ObtineSimbol(int rand, int coloana)
        {

            if (rand >= 0 && rand <= Dimensiune && coloana >= 0 && coloana < Dimensiune)
            {

                return tabla[rand, coloana];
            }
            return Simbol.Niciunul;

        }



        public Simbol checkWinner()
        {
            int D = Dimensiune;


            for (int i = 0; i < D; i++)
            {

                if (tabla[i, 0] != Simbol.Niciunul && tabla[i, 0] == tabla[i, 1] && tabla[i, 1] == tabla[i, 2])
                {
                    return tabla[i, 0];
                }


                if (tabla[0, i] != Simbol.Niciunul && tabla[0, i] == tabla[1, i] && tabla[1, i] == tabla[2, i])
                {
                    return tabla[0, i];
                }
            }


            if (tabla[0, 0] != Simbol.Niciunul && tabla[0, 0] == tabla[1, 1] && tabla[1, 1] == tabla[2, 2])
            {
                return tabla[0, 0];
            }


            if (tabla[0, 2] != Simbol.Niciunul && tabla[0, 2] == tabla[1, 1] && tabla[1, 1] == tabla[2, 0])
            {
                return tabla[0, 2];
            }

            return Simbol.Niciunul;
        }


        public bool EsteRemiza()
        {

            for (int i = 0; i < Dimensiune; i++)
            {
                for (int j = 0; j < Dimensiune; j++)
                {
                    if (tabla[i, j] == Simbol.Niciunul)
                    {
                        return false;
                    }
                }
            }


            return true;
        }




    }
}
