using System;
using System.Drawing;
using System.Windows.Forms;

namespace batalhaTanque
{
    // Diálogo de parâmetros dos dois grupos (requisito: "Zona/Diálogo de parâmetros")
    partial class FormParametros : Form
    {
        private ParametrosGrupo azul, vermelho;          // cópias que o diálogo edita
        private NumericUpDown[] numAzul, numVermelho;     // 9 campos por grupo
        private Label lblInfoAzul, lblInfoVermelho;
        private Button btnOk, btnCancelar;

        private static readonly string[] nomes = {
            "Velocidade (pontos)", "Poder de destruição (pontos)",
            "Alcance de visão (pontos)", "Alcance dos tiros (pontos)",
            "Massa", "Fator de agrupamento", "Fator de perseguição",
            "Fator de fuga", "N.º de tanques" };

        public ParametrosGrupo Azul { get { return azul; } }
        public ParametrosGrupo Vermelho { get { return vermelho; } }

        public FormParametros(ParametrosGrupo a, ParametrosGrupo v)
        {
            InitializeComponent();
            azul = a.Copia();
            vermelho = v.Copia();

            Text = "Parâmetros dos Grupos";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(630, 420);

            Controls.Add(criaGrupo("Grupo Azul", Color.RoyalBlue, azul, 10, out numAzul, out lblInfoAzul));
            Controls.Add(criaGrupo("Grupo Vermelho", Color.Firebrick, vermelho, 320, out numVermelho, out lblInfoVermelho));

            Label regra = new Label();
            regra.Text = "Cada grupo tem " + ParametrosGrupo.ORCAMENTO +
                " pontos para Velocidade, Poder, Visão e Alcance dos tiros.\n" +
                "Mais massa = mais resistência, mas menos aceleração (a = F / m).";
            regra.Location = new Point(10, 335);
            regra.Size = new Size(610, 34);
            Controls.Add(regra);

            btnOk = new Button();
            btnOk.Text = "OK";
            btnOk.Location = new Point(440, 380);
            btnOk.Size = new Size(85, 28);
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Click += new EventHandler(btnOk_Click);
            Controls.Add(btnOk);

            btnCancelar = new Button();
            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new Point(535, 380);
            btnCancelar.Size = new Size(85, 28);
            btnCancelar.DialogResult = DialogResult.Cancel;
            Controls.Add(btnCancelar);

            AcceptButton = btnOk;
            CancelButton = btnCancelar;

            atualizaInfo();
        }

        // Cria a caixa de um grupo com uma etiqueta e um NumericUpDown por parâmetro
        private GroupBox criaGrupo(string titulo, Color cor, ParametrosGrupo p, int x,
                                   out NumericUpDown[] nums, out Label info)
        {
            GroupBox gb = new GroupBox();
            gb.Text = titulo;
            gb.ForeColor = cor;
            gb.Location = new Point(x, 10);
            gb.Size = new Size(300, 315);

            decimal[] valores = { p.Velocidade, p.Poder, p.Visao, p.AlcanceTiro,
                                  (decimal)p.Massa, (decimal)p.FatorAgrupamento,
                                  (decimal)p.FatorPerseguicao, (decimal)p.FatorFuga, p.N };
            nums = new NumericUpDown[nomes.Length];

            for (int i = 0; i < nomes.Length; i++)
            {
                Label lbl = new Label();
                lbl.Text = nomes[i];
                lbl.ForeColor = Color.Black;
                lbl.Location = new Point(10, 27 + i * 28);
                lbl.Size = new Size(185, 20);
                gb.Controls.Add(lbl);

                NumericUpDown n = new NumericUpDown();
                n.Location = new Point(200, 25 + i * 28);
                n.Size = new Size(85, 20);
                if (i < 4)       { n.Minimum = 1;  n.Maximum = 10; }                       // pontos
                else if (i == 4) { n.Minimum = 30; n.Maximum = 150; n.Increment = 5; }      // massa
                else if (i < 8)  { n.Minimum = 0;  n.Maximum = 2; n.DecimalPlaces = 1; n.Increment = 0.1m; } // fatores
                else             { n.Minimum = 1;  n.Maximum = 15; }                       // N
                n.Value = Math.Max(n.Minimum, Math.Min(n.Maximum, valores[i]));
                n.ValueChanged += new EventHandler(campo_ValueChanged);
                gb.Controls.Add(n);
                nums[i] = n;
            }

            info = new Label();
            info.Location = new Point(10, 27 + nomes.Length * 28);
            info.Size = new Size(280, 34);
            gb.Controls.Add(info);
            return gb;
        }

        private void campo_ValueChanged(object sender, EventArgs e)
        {
            atualizaInfo();
        }

        // Mostra pontos usados, aceleração e resistência; bloqueia o OK se exceder o orçamento
        private void atualizaInfo()
        {
            bool okAzul = mostraInfo(numAzul, lblInfoAzul);
            bool okVermelho = mostraInfo(numVermelho, lblInfoVermelho);
            btnOk.Enabled = okAzul && okVermelho;
        }

        private bool mostraInfo(NumericUpDown[] nums, Label info)
        {
            int pontos = (int)(nums[0].Value + nums[1].Value + nums[2].Value + nums[3].Value);
            float massa = (float)nums[4].Value;
            bool valido = pontos <= ParametrosGrupo.ORCAMENTO;

            info.Text = "Pontos: " + pontos + " / " + ParametrosGrupo.ORCAMENTO +
                        (valido ? "" : "  (excede!)") + "\n" +
                        "Aceleração: " + (ParametrosGrupo.FORCA_MOTOR / massa).ToString("0.00") +
                        "   Resistência: " + (massa / 10).ToString("0.0");
            info.ForeColor = valido ? Color.DarkGreen : Color.Red;
            return valido;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            copiaValores(numAzul, azul);
            copiaValores(numVermelho, vermelho);
        }

        private void copiaValores(NumericUpDown[] n, ParametrosGrupo p)
        {
            p.Velocidade = (int)n[0].Value;
            p.Poder = (int)n[1].Value;
            p.Visao = (int)n[2].Value;
            p.AlcanceTiro = (int)n[3].Value;
            p.Massa = (float)n[4].Value;
            p.FatorAgrupamento = (float)n[5].Value;
            p.FatorPerseguicao = (float)n[6].Value;
            p.FatorFuga = (float)n[7].Value;
            p.N = (int)n[8].Value;
        }
    }
}
