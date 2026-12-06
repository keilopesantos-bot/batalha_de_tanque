using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace batalhaTanque
{
    // Parte da Keila: desenho do tanque e da barra de massa
    partial class Tanque
    {
        public void draw(Graphics g)
        {
            Color cor = (Grupo == Equipa.Azul) ? Color.RoyalBlue : Color.Firebrick;
            Color escura = Color.FromArgb(cor.R / 2, cor.G / 2, cor.B / 2);

            // CS03: rodar à volta do centro do tanque e depois mover para a posição
            g.ResetTransform();
            g.RotateTransform(Angulo * 180f / (float)Math.PI);
            g.TranslateTransform(Pos.X, Pos.Y, MatrixOrder.Append);

            SolidBrush pincel = new SolidBrush(cor);
            SolidBrush pincelTorre = new SolidBrush(escura);
            Pen canhao = new Pen(Color.Black, 4);

            g.FillRectangle(Brushes.DimGray, -16, -14, 32, 5);   // lagarta esquerda
            g.FillRectangle(Brushes.DimGray, -16, 9, 32, 5);     // lagarta direita
            g.FillRectangle(pincel, -14, -10, 28, 20);           // casco
            g.DrawLine(canhao, 0, 0, 24, 0);                     // canhão (aponta em X)
            g.FillEllipse(pincelTorre, -7, -7, 14, 14);          // torre

            pincel.Dispose();
            pincelTorre.Dispose();
            canhao.Dispose();
            g.ResetTransform();

            desenhaBarraMassa(g);
        }

        // Requisito: "visualizar a massa" — barra de verde a vermelho
        private void desenhaBarraMassa(Graphics g)
        {
            float frac = Massa / MassaMax;
            if (frac < 0) frac = 0;
            if (frac > 1) frac = 1;

            float largura = 32, x = Pos.X - largura / 2, y = Pos.Y - 26;
            Color c = Color.FromArgb((int)(255 * (1 - frac)), (int)(255 * frac), 0);
            SolidBrush b = new SolidBrush(c);

            g.FillRectangle(Brushes.Black, x - 1, y - 1, largura + 2, 7);
            g.FillRectangle(b, x, y, largura * frac, 5);
            b.Dispose();
        }
    }
}
