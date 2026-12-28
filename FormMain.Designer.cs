namespace batalhaTanque
{
    partial class FormMain
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuPrincipal = new System.Windows.Forms.MenuStrip();
            this.simulacaoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.novaSimulacaoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pausaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sairToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.opcoesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.parametrosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ajudaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.comoFuncionaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sobreToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panelArea = new System.Windows.Forms.Panel();
            this.timerAnima = new System.Windows.Forms.Timer(this.components);
            this.menuPrincipal.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuPrincipal
            // 
            this.menuPrincipal.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.simulacaoToolStripMenuItem,
            this.opcoesToolStripMenuItem,
            this.ajudaToolStripMenuItem});
            this.menuPrincipal.Location = new System.Drawing.Point(0, 0);
            this.menuPrincipal.Name = "menuPrincipal";
            this.menuPrincipal.Size = new System.Drawing.Size(1312, 30);
            this.menuPrincipal.TabIndex = 0;
            this.menuPrincipal.Text = "menuPrincipal";
            // 
            // simulacaoToolStripMenuItem
            // 
            this.simulacaoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.novaSimulacaoToolStripMenuItem,
            this.pausaToolStripMenuItem,
            this.sairToolStripMenuItem});
            this.simulacaoToolStripMenuItem.Name = "simulacaoToolStripMenuItem";
            this.simulacaoToolStripMenuItem.Size = new System.Drawing.Size(92, 26);
            this.simulacaoToolStripMenuItem.Text = "Simulação";
            // 
            // novaSimulacaoToolStripMenuItem
            // 
            this.novaSimulacaoToolStripMenuItem.Name = "novaSimulacaoToolStripMenuItem";
            this.novaSimulacaoToolStripMenuItem.Size = new System.Drawing.Size(200, 26);
            this.novaSimulacaoToolStripMenuItem.Text = "Nova Simulação";
            this.novaSimulacaoToolStripMenuItem.Click += new System.EventHandler(this.novaSimulacaoToolStripMenuItem_Click);
            // 
            // pausaToolStripMenuItem
            // 
            this.pausaToolStripMenuItem.Name = "pausaToolStripMenuItem";
            this.pausaToolStripMenuItem.Size = new System.Drawing.Size(200, 26);
            this.pausaToolStripMenuItem.Text = "Pausa";
            this.pausaToolStripMenuItem.Click += new System.EventHandler(this.pausaToolStripMenuItem_Click);
            // 
            // sairToolStripMenuItem
            // 
            this.sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            this.sairToolStripMenuItem.Size = new System.Drawing.Size(200, 26);
            this.sairToolStripMenuItem.Text = "Sair";
            this.sairToolStripMenuItem.Click += new System.EventHandler(this.sairToolStripMenuItem_Click);
            // 
            // opcoesToolStripMenuItem
            // 
            this.opcoesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.parametrosToolStripMenuItem});
            this.opcoesToolStripMenuItem.Name = "opcoesToolStripMenuItem";
            this.opcoesToolStripMenuItem.Size = new System.Drawing.Size(73, 26);
            this.opcoesToolStripMenuItem.Text = "Opções";
            // 
            // parametrosToolStripMenuItem
            // 
            this.parametrosToolStripMenuItem.Name = "parametrosToolStripMenuItem";
            this.parametrosToolStripMenuItem.Size = new System.Drawing.Size(254, 26);
            this.parametrosToolStripMenuItem.Text = "Parâmetros dos Grupos...";
            this.parametrosToolStripMenuItem.Click += new System.EventHandler(this.parametrosToolStripMenuItem_Click);
            // 
            // ajudaToolStripMenuItem
            // 
            this.ajudaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.comoFuncionaToolStripMenuItem,
            this.sobreToolStripMenuItem});
            this.ajudaToolStripMenuItem.Name = "ajudaToolStripMenuItem";
            this.ajudaToolStripMenuItem.Size = new System.Drawing.Size(62, 26);
            this.ajudaToolStripMenuItem.Text = "Ajuda";
            // 
            // comoFuncionaToolStripMenuItem
            // 
            this.comoFuncionaToolStripMenuItem.Name = "comoFuncionaToolStripMenuItem";
            this.comoFuncionaToolStripMenuItem.Size = new System.Drawing.Size(195, 26);
            this.comoFuncionaToolStripMenuItem.Text = "Como Funciona";
            this.comoFuncionaToolStripMenuItem.Click += new System.EventHandler(this.comoFuncionaToolStripMenuItem_Click);
            // 
            // sobreToolStripMenuItem
            // 
            this.sobreToolStripMenuItem.Name = "sobreToolStripMenuItem";
            this.sobreToolStripMenuItem.Size = new System.Drawing.Size(195, 26);
            this.sobreToolStripMenuItem.Text = "Sobre";
            this.sobreToolStripMenuItem.Click += new System.EventHandler(this.sobreToolStripMenuItem_Click);
            // 
            // panelArea
            // 
            this.panelArea.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.panelArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelArea.Location = new System.Drawing.Point(0, 30);
            this.panelArea.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelArea.Name = "panelArea";
            this.panelArea.Size = new System.Drawing.Size(1312, 784);
            this.panelArea.TabIndex = 1;
            this.panelArea.Paint += new System.Windows.Forms.PaintEventHandler(this.panelArea_Paint);
            this.panelArea.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panelArea_MouseClick);
            this.panelArea.Resize += new System.EventHandler(this.panelArea_Resize);
            // 
            // timerAnima
            // 
            this.timerAnima.Interval = 20;
            this.timerAnima.Tick += new System.EventHandler(this.timerAnima_Tick);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1312, 814);
            this.Controls.Add(this.panelArea);
            this.Controls.Add(this.menuPrincipal);
            this.KeyPreview = true;
            this.MainMenuStrip = this.menuPrincipal;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MinimumSize = new System.Drawing.Size(1061, 728);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Batalha de Tanques";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormMain_KeyDown);
            this.menuPrincipal.ResumeLayout(false);
            this.menuPrincipal.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuPrincipal;
        private System.Windows.Forms.ToolStripMenuItem simulacaoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem novaSimulacaoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pausaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sairToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem opcoesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem parametrosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ajudaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem comoFuncionaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sobreToolStripMenuItem;
        private System.Windows.Forms.Panel panelArea;
        private System.Windows.Forms.Timer timerAnima;
    }
}
