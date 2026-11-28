using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jogo21
{
    internal class Banca : Jogador
    {
        private bool escondida = true;

        public Banca() : base("Banca")
        {
        }

        public bool isCartaEscondida()
        {
            return escondida;
        }

        public void revelarCarta()
        {
            escondida = false;
        }

        public override void limparMao()
        {
            base.limparMao();
            escondida = true;
        }

        public int getPontosVisiveis()
        {
            if (escondida && mao.Count > 0)
                return mao[0].getPontos();

            return getPontos();
        }

        public bool devePedir(int ptsJogador)
        {
            if (ptsJogador > 21)
                return false;

            if (getPontos() >= ptsJogador)
                return false;

            return true;
        }
    }
}
