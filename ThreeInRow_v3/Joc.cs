using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThreeInRow_v3
{
   public class Joc
    {

        private TablaJoc tabla;
        private Player jucatorX;
        private Player jucatorO;
        private Player currentPlayer;



        public Player JucatorCurent => currentPlayer;
        public TablaJoc Tabla => tabla;


        public Joc(Player x, Player o)
        {

            this.jucatorX = x;
            this.jucatorO = o;
            this.tabla = new TablaJoc();
            this.currentPlayer = x;



        }




        private void changePlayer()
        {

            currentPlayer = (currentPlayer == jucatorX) ? jucatorO : jucatorX;
        }



        public Simbol IncearcaMutare(int r, int c)
        {

            bool mutareValida = tabla.puneSimbol(r, c, currentPlayer.Simbol);

            if (mutareValida)
            {

                Simbol castigator = tabla.checkWinner();
                if (castigator != Simbol.Niciunul)
                {

                    return castigator;

                }

                if (tabla.EsteRemiza())
                {

                    return Simbol.Niciunul;

                }

                changePlayer();

            }
            return Simbol.Niciunul;

        }


    }

}

