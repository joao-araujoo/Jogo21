using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Jogo21
{
    public partial class Form1 : Form
    {
        private Jogo jogo = new Jogo();
        private string pasta = "deck_2";
        private Dictionary<string, Image> imagens = new Dictionary<string, Image>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string caminho = Path.Combine(Application.StartupPath, pasta);

            comecarPartida();
        }

        private void btnPedir_Click(object sender, EventArgs e)
        {
            Carta c = jogo.jogadorPede();
            int pts = jogo.getJogador().getPontos();
            addLog("Você recebeu " + c + " (" + pts + ")");
            atualizar();

            if (jogo.isFimDeJogo())
                mostrarResultado();
            else if (pts == 21)
                vezDaBanca();
        }

        private void btnParar_Click(object sender, EventArgs e)
        {
            vezDaBanca();
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            comecarPartida();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Banca banca = jogo.getBanca();
            int ptsJogador = jogo.getJogador().getPontos();

            if (jogo.bancaVaiPedir())
            {
                addLog("Banca tem " + banca.getPontos() + " e você " + ptsJogador + ", ela pede carta");
                Carta c = jogo.bancaPede();
                addLog("Banca recebeu " + c + " (" + banca.getPontos() + ")");
                atualizar();

                if (jogo.isFimDeJogo())
                {
                    timer1.Stop();
                    mostrarResultado();
                }
            }
            else
            {
                timer1.Stop();
                addLog("Banca tem " + banca.getPontos() + " e você " + ptsJogador + ", ela para");
                jogo.bancaPara();
                atualizar();
                mostrarResultado();
            }
        }

        private void comecarPartida()
        {
            timer1.Stop();
            listBox1.Items.Clear();

            jogo.novaPartida();
            Jogador jogador = jogo.getJogador();
            Banca banca = jogo.getBanca();

            addLog("Novo jogo!");
            addLog("Você recebeu " + jogador.getCarta(0) + " e " + jogador.getCarta(1) + " (" + jogador.getPontos() + ")");
            addLog("Banca mostra " + banca.getCarta(0) + " e uma carta virada");
            atualizar();

            if (jogador.getPontos() == 21)
                vezDaBanca();
        }

        private void vezDaBanca()
        {
            int pts = jogo.getJogador().getPontos();
            if (pts == 21)
                addLog("Você fez 21! Agora é a vez da banca");
            else
                addLog("Você parou com " + pts);

            jogo.jogadorPara();
            Banca banca = jogo.getBanca();
            addLog("Banca virou a carta: " + banca.getCarta(1) + " (" + banca.getPontos() + ")");
            atualizar();

            timer1.Start();
        }

        private void atualizar()
        {
            Jogador jogador = jogo.getJogador();
            Banca banca = jogo.getBanca();

            desenharCartas(painelJogador, jogador, false);
            desenharCartas(painelBanca, banca, banca.isCartaEscondida());

            lblPtsJogador.Text = "Pontos: " + jogador.getPontos();
            if (banca.isCartaEscondida())
                lblPtsBanca.Text = "Pontos: " + banca.getPontosVisiveis() + " + ?";
            else
                lblPtsBanca.Text = "Pontos: " + banca.getPontos();

            lblPlacar.Text = "Você " + jogador.getVitorias() + " x " + banca.getVitorias() + " Banca";

            btnPedir.Enabled = jogo.isVezJogador();
            btnParar.Enabled = jogo.isVezJogador();

            if (!jogo.isFimDeJogo())
            {
                lblMsg.ForeColor = Color.White;
                if (jogo.isVezJogador())
                    lblMsg.Text = "Sua vez! Peça uma carta ou pare.";
                else
                    lblMsg.Text = "Vez da banca..";
            }
        }

        private void mostrarResultado()
        {
            lblMsg.Text = jogo.getResultado();
            if (jogo.isJogadorVencedor())
                lblMsg.ForeColor = Color.Gold;
            else
                lblMsg.ForeColor = Color.LightSalmon;

            addLog(jogo.getResultado());
        }

        private void desenharCartas(FlowLayoutPanel painel, Jogador j, bool esconder)
        {
            while (painel.Controls.Count > 0)
                painel.Controls[0].Dispose();

            int qtd = j.getQtdCartas();
            int larg = 100;
            if (qtd > 6)
                larg = painel.Width / qtd - 10;

            for (int i = 0; i < qtd; i++)
            {
                PictureBox pic = new PictureBox();
                pic.Size = new Size(larg, larg * 145 / 100);
                pic.SizeMode = PictureBoxSizeMode.StretchImage;
                pic.Margin = new Padding(5);

                if (esconder && i == 1)
                    pic.Image = pegarImagem("back.png");
                else
                    pic.Image = pegarImagem(j.getCarta(i).getNomeImagem());

                painel.Controls.Add(pic);
            }
        }

        private Image pegarImagem(string nome)
        {
            if (!imagens.ContainsKey(nome))
                imagens[nome] = Image.FromFile(Path.Combine(Application.StartupPath, pasta, nome));

            return imagens[nome];
        }

        private void addLog(string msg)
        {
            listBox1.Items.Add(msg);
            listBox1.TopIndex = listBox1.Items.Count - 1;
        }
    }
}
