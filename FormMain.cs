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

        // TESTE: botão esquerdo dispara o grupo Azul, botão direito o Vermelho.
        // Ctrl + clique num tanque: simula um tiro recebido (teste do K5).
        // A retirar quando a IA passar a disparar sozinha.
        private void panelArea_MouseClick(object sender, MouseEventArgs e)
        {
            if (Control.ModifierKeys == Keys.Control)
            {
                Vector2 p = new Vector2(e.X, e.Y);
                foreach (Tanque t in arena.Tanques)
                    if (Vector2.Distance(p, t.Pos) < t.Raio)
                    {
                        t.recebeDano(8);
                        break;
                    }
                redesenhaArena();
                return;
            }

            Equipa equipa;
            if (e.Button == MouseButtons.Left) equipa = Equipa.Azul;
            else if (e.Button == MouseButtons.Right) equipa = Equipa.Vermelho;
            else return;

            Vector2 alvo = new Vector2(e.X, e.Y);
            foreach (Tanque t in arena.Tanques)
                if (t.Grupo == equipa) arena.DisparaPara(t, alvo);

            redesenhaArena();
        }

        // ----- Menu Simulação -----
        private void novaSimulacaoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            arena = new Arena(panelArea.DisplayRectangle.Size, paramAzul, paramVermelho);
            timerAnima.Start();
        }

        private void pausaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            timerAnima.Enabled = !timerAnima.Enabled;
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
                "Dois grupos de tanques (azul e vermelho) lutam de forma autónoma.\n\n" +
                "Simulação > Nova Simulação: começa uma batalha.\n" +
                "Simulação > Pausa: pára e retoma a animação.\n" +
                "Opções > Parâmetros dos Grupos: define as capacidades de cada grupo.\n\n" +
                "A barra por cima de cada tanque mostra a sua massa.",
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
