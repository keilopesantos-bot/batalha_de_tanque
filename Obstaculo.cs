using System.Drawing;
using System.Numerics;

namespace batalhaTanque
{
    class Obstaculo
    {
        public Vector2 Pos;
        public float Raio;

        public Obstaculo(Vector2 p, float r)
        {
            Pos = p;
            Raio = r;
        }

        public void draw(Graphics g)
        {
            g.ResetTransform();
            g.FillEllipse(Brushes.SaddleBrown, Pos.X - Raio, Pos.Y - Raio, Raio * 2, Raio * 2);
            g.DrawEllipse(Pens.Black, Pos.X - Raio, Pos.Y - Raio, Raio * 2, Raio * 2);
        }
    }
}
