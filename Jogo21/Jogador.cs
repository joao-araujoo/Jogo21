using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jogo21
{
    internal class Jogador
    {
        protected List<Carta> mao = new List<Carta>();
        private string nome;
        private int vitorias = 0;

        public Jogador(string nome)
        {
            this.nome = nome;
        }

        public string getNome()
        {
            return nome;
        }

        public int getVitorias()
        {
            return vitorias;
        }

        public void adicionarVitoria()
        {
            vitorias++;
        }

        public void receberCarta(Carta c)
        {
            mao.Add(c);
        }

        public virtual void limparMao()
        {
            mao.Clear();
        }

        public Carta getCarta(int i)
        {
            return mao[i];
        }

        public int getQtdCartas()
        {
            return mao.Count;
        }

        public int getPontos()
        {
            int soma = 0;
            int qtdAs = 0;

            foreach (Carta c in mao)
            {
                soma += c.getPontos();
                if (c.isAs()) qtdAs++;
            }

            while (soma > 21 && qtdAs > 0)
            {
                soma -= 10;
                qtdAs--;
            }

            return soma;
        }

        public bool estourou()
        {
            return getPontos() > 21;
        }
    }
}
