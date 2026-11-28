using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jogo21
{
    internal class Jogo
    {
        private Baralho baralho;
        private Jogador jogador;
        private Banca banca;
        private bool vezJogador = false;
        private bool acabou = false;
        private bool ganhou = false;
        private string msg = "";

        public Jogo()
        {
            jogador = new Jogador("Você");
            banca = new Banca();
        }

        public Jogador getJogador()
        {
            return jogador;
        }

        public Banca getBanca()
        {
            return banca;
        }

        public bool isVezJogador()
        {
            return vezJogador;
        }

        public bool isFimDeJogo()
        {
            return acabou;
        }

        public bool isJogadorVencedor()
        {
            return ganhou;
        }

        public string getResultado()
        {
            return msg;
        }

        public void novaPartida()
        {
            baralho = new Baralho();
            baralho.embaralhar();

            jogador.limparMao();
            banca.limparMao();

            jogador.receberCarta(baralho.puxarCarta());
            banca.receberCarta(baralho.puxarCarta());
            jogador.receberCarta(baralho.puxarCarta());
            banca.receberCarta(baralho.puxarCarta());

            vezJogador = true;
            acabou = false;
            ganhou = false;
            msg = "";
        }

        public Carta jogadorPede()
        {
            Carta c = baralho.puxarCarta();
            jogador.receberCarta(c);

            if (jogador.estourou())
            {
                banca.revelarCarta();
                finalizar();
            }

            return c;
        }

        public void jogadorPara()
        {
            vezJogador = false;
            banca.revelarCarta();
        }

        public bool bancaVaiPedir()
        {
            return banca.devePedir(jogador.getPontos());
        }

        public Carta bancaPede()
        {
            Carta c = baralho.puxarCarta();
            banca.receberCarta(c);

            if (banca.estourou())
                finalizar();

            return c;
        }

        public void bancaPara()
        {
            finalizar();
        }

        private void finalizar()
        {
            vezJogador = false;
            acabou = true;

            int pj = jogador.getPontos();
            int pb = banca.getPontos();

            if (pj > 21)
            {
                msg = "Você estourou com " + pj + "! A banca venceu.";
                ganhou = false;
            }
            else if (pb > 21)
            {
                msg = "A banca estourou com " + pb + "! Você venceu!";
                ganhou = true;
            }
            else if (pj > pb)
            {
                msg = "Você venceu por " + pj + " a " + pb + "!";
                ganhou = true;
            }
            else if (pb > pj)
            {
                msg = "A banca venceu por " + pb + " a " + pj + ".";
                ganhou = false;
            }
            else
            {
                msg = "Empate em " + pj + "! Quando empata a banca vence.";
                ganhou = false;
            }

            if (ganhou)
                jogador.adicionarVitoria();
            else
                banca.adicionarVitoria();
        }
    }
}
