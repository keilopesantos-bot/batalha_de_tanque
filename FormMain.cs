using System;
using System.Drawing;
using System.Numerics;
using System.Windows.Forms;

namespace batalhaTanque
{
    public partial class FormMain : Form
    {
        private Arena arena;
        private ParametrosGrupo paramAzul = new ParametrosGrupo();
        private ParametrosGrupo paramVermelho = new ParametrosGrupo();
        private bool pausado = false;
        private int ticksDesdeFim = -1;     // -1 = a batalha ainda não acabou

        public FormMain()
        {
            InitializeComponent();

            // Valores diferentes para o grupo Vermelho (exemplo da planilha)
            paramVermelho.Velocidade = 6;
            paramVermelho.Poder = 6;
            paramVermelho.Visao = 9;
            paramVermelho.AlcanceTiro = 9;
            paramVermelho.Massa = 80;

            arena = new Arena(panelArea.DisplayRectangle.Size, paramAzul, paramVermelho);
        }

        // ----- Animação (CS03 e CS04) -----
        private void timerAnima_Tick(object sender, EventArgs e)
        {
            calculaMover();
            redesenhaArena();
            verificaFim();
        }

        // K7: quando um grupo fica sem tanques, espera 1,5 s (para se ver a última
        // explosão) e pergunta se quer começar outra batalha
        private void verificaFim()
        {
            if (!arena.Terminou) return;
            ticksDesdeFim++;
            if (ticksDesdeFim < 75) return;          // 75 ticks × 20 ms = 1,5 s

            timerAnima.Stop();
            string msg = (arena.Vencedor == "Empate") ? "Empate!"
                       : "Vitória do grupo " + arena.Vencedor + "!";
            DialogResult r = MessageBox.Show(msg + "\n\nComeçar uma nova simulação?",
                "Fim da batalha", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (r == DialogResult.Yes) novaSimulacao();
        }

        private void novaSimulacao()
        {
            arena = new Arena(panelArea.DisplayRectangle.Size, paramAzul, paramVermelho);
            ticksDesdeFim = -1;
            pausado = false;
            pausaToolStripMenuItem.Text = "Pausa";
            timerAnima.Start();
        }

        private void alternaPausa()
        {
            if (arena.Terminou) return;
            pausado = !pausado;
            timerAnima.Enabled = !pausado;
            pausaToolStripMenuItem.Text = pausado ? "Continuar" : "Pausa";
            redesenhaArena();
        }

        private void calculaMover()
        {
            arena.move();
        }

        private void redesenhaArena()
        {
            // Evita erro quando a janela é minimizada (área com tamanho 0)
            if (panelArea.Width == 0 || panelArea.Height == 0) return;

            // Double Buffer para evitar o tremelico (CS03)
            BufferedGraphicsContext currentContext;
            BufferedGraphics myBuffer;
            currentContext = BufferedGraphicsManager.Current;
            myBuffer = currentContext.Allocate(this.panelArea.CreateGraphics(),
                                               this.panelArea.DisplayRectangle);
            Graphics g = myBuffer.Graphics;
            desenhaArena(g);
            myBuffer.Render();
            myBuffer.Dispose();
        }

        private void desenhaArena(Graphics g)
        {
            g.Clear(panelArea.BackColor);
            arena.draw(g);

            if (pausado)
            {
                Font f = new Font("Arial", 24, FontStyle.Bold);
                SizeF tam = g.MeasureString("PAUSA", f);
                g.DrawString("PAUSA", f, Brushes.White,
                    (panelArea.Width - tam.Width) / 2, 12);
                f.Dispose();
            }
        }

        // ----- Eventos do panelArea -----
        private void panelArea_Paint(object sender, PaintEventArgs e)
        {
            desenhaArena(e.Graphics);
        }

        private void panelArea_Resize(object sender, EventArgs e)
        {
            if (arena == null) return;   // o Resize dispara antes do construtor acabar
            arena.Area = panelArea.DisplayRectangle.Size;
            redesenhaArena();
        }

        // ----- Rato (K7) -----
        // Botão esquerdo: escolhe um tanque e mostra os seus dados.
        // Botão direito: põe ou retira um obstáculo.
        private void panelArea_MouseClick(object sender, MouseEventArgs e)
        {
            Vector2 p = new Vector2(e.X, e.Y);

            // ===== TESTES (a retirar quando a IA da Dayse estiver pronta) =====
            // Ctrl + clique num tanque: simula um tiro recebido
            if (Control.ModifierKeys == Keys.Control)
            {
                foreach (Tanque t in arena.Tanques)
                    if (Vector2.Distance(p, t.Pos) < t.Raio)
                    {
                        t.recebeDano(8);
                        break;
                    }
                redesenhaArena();
                return;
            }
            // Shift + botão esquerdo/direito: os azuis/vermelhos disparam para o ponto
            if (Control.ModifierKeys == Keys.Shift)
            {
                Equipa equipa = (e.Button == MouseButtons.Left) ? Equipa.Azul : Equipa.Vermelho;
                foreach (Tanque t in arena.Tanques)
                    if (t.Grupo == equipa) arena.DisparaPara(t, p);
                redesenhaArena();
                return;
            }
            // ===== fim dos testes =====

            if (e.Button == MouseButtons.Left) arena.Seleciona(p);
            else if (e.Button == MouseButtons.Right) arena.AlternaObstaculo(p);
            redesenhaArena();
        }

        // ----- Teclado (K7) -----
        // Espaço: pausa / continua.   Esc: deixa de mostrar o tanque escolhido.
        private void FormMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                alternaPausa();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                arena.Selecionado = null;
                redesenhaArena();
            }
        }

        // ----- Menu Simulação -----
        private void novaSimulacaoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            novaSimulacao();
        }

        private void pausaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            alternaPausa();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ----- Menu Opções -----
        private void parametrosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool estavaAtivo = timerAnima.Enabled;
            timerAnima.Stop();

            FormParametros f = new FormParametros(paramAzul, paramVermelho);
            if (f.ShowDialog(this) == DialogResult.OK)
            {
                // Aplica os novos parâmetros e recomeça a batalha
                paramAzul = f.Azul;
                paramVermelho = f.Vermelho;
                arena = new Arena(panelArea.DisplayRectangle.Size, paramAzul, paramVermelho);
                ticksDesdeFim = -1;
                redesenhaArena();
            }
            else if (estavaAtivo)
            {
                timerAnima.Start();
            }
            f.Dispose();
        }

        // ----- Menu Ajuda -----
        private void comoFuncionaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Dois grupos de tanques (azul e vermelho) lutam de forma autónoma.\n" +
                "Cada jogador configura um grupo e assiste à batalha.\n\n" +
                "Simulação > Nova Simulação: começa uma batalha.\n" +
                "Simulação > Pausa (ou Espaço): pára e retoma a animação.\n" +
                "Opções > Parâmetros dos Grupos: define as capacidades de cada grupo.\n\n" +
                "Botão esquerdo num tanque: mostra os seus dados e alcances (Esc esconde).\n" +
                "Botão direito: põe ou retira um obstáculo.\n\n" +
                "A barra por cima de cada tanque mostra a sua massa.\n" +
                "Ganha o grupo que destruir todos os tanques do adversário.",
                "Como Funciona", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void sobreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Batalha de Tanques\n" +
                "Programação de Interfaces Gráficas — ECGM, IPVC 2026/2027\n\n" +
                "Keila Santos e Dayse",
                "Sobre", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
