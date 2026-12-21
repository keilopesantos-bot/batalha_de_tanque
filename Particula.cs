using System;
using System.Drawing;
using System.Numerics;

namespace batalhaTanque
{
    // Partícula base (CS07): posição, velocidade, aceleração e tempo de vida.
    // O tempo de vida começa em 255 e serve também de transparência (alfa).
    class Particula
    {
        protected Vector2 pos, velo, acel;
        protected float lifeSpan;
        protected float tamanho;
        protected Color cor;

        // Um único gerador para todas as partículas: se cada partícula criasse o seu
        // Random com a hora, as partículas criadas no mesmo instante seriam iguais
        protected static Random rnd = new Random();

        public Particula(Vector2 p, Color c)
        {
            pos = p;
            cor = c;
            acel = new Vector2(0, 0);
            lifeSpan = 255;
            tamanho = 4;
            // Direção aleatória, como nas coordenadas polares (CS06)
            double ang = rnd.NextDouble() * Math.PI * 2;
            float vel = (float)(rnd.NextDouble() * 3.0 + 1.0);
            velo = new Vector2((float)Math.Cos(ang), (float)Math.Sin(ang)) * vel;
        }

        public virtual void move()
        {
            velo += acel;
            pos += velo;
            lifeSpan -= 6;
        }

        public virtual void draw(Graphics g)
        {
            g.ResetTransform();
            SolidBrush pincel = new SolidBrush(Color.FromArgb(alfa(), cor));
            g.FillEllipse(pincel, pos.X - tamanho / 2, pos.Y - tamanho / 2, tamanho, tamanho);
            pincel.Dispose();
        }

        public bool isDead()
        {
            return lifeSpan <= 0;
        }

        // lifeSpan limitado a 0..255 para poder ser usado como alfa
        protected int alfa()
        {
            return (int)Math.Max(0, Math.Min(255, lifeSpan));
        }
    }

    // Faísca da explosão: rápida, trava aos poucos e apaga-se depressa
    class Faisca : Particula
    {
        public Faisca(Vector2 p) : base(p, rnd.Next(2) == 0 ? Color.Orange : Color.Yellow)
        {
            velo *= 2.2f;
            tamanho = rnd.Next(4, 9);
        }

        public override void move()
        {
            velo *= 0.94f;          // atrito (CS04)
            base.move();
            lifeSpan -= 4;          // vive menos que as outras
        }
    }

    // Fumo: sobe devagar, cresce e fica cada vez mais transparente
    class Fumo : Particula
    {
        public Fumo(Vector2 p) : base(p, Color.FromArgb(45, 45, 45))
        {
            velo *= 0.25f;
            acel = new Vector2(0, -0.02f);   // "força" para cima, ao contrário da gravidade
            tamanho = rnd.Next(8, 14);
            lifeSpan = 200;                  // começa já um pouco transparente
        }

        public override void move()
        {
            base.move();
            lifeSpan += 3;                   // apaga-se mais devagar que a base
            tamanho += 0.3f;
        }
    }

    // Destroço: pedaço do tanque que voa e roda (como a PartiPoli do CS07)
    class Destroco : Particula
    {
        private float angle, aVelo;

        public Destroco(Vector2 p, Color c) : base(p, c)
        {
            angle = 0.0f;
            aVelo = rnd.Next(-15, 15);
            tamanho = rnd.Next(7, 12);
        }

        public override void move()
        {
            velo *= 0.96f;
            base.move();
            lifeSpan += 3;
            angle += aVelo;
        }

        public override void draw(Graphics g)
        {
            // Transformadas (CS03): rodar à volta do centro e depois mover
            g.ResetTransform();
            g.RotateTransform(angle);
            g.TranslateTransform(pos.X, pos.Y, System.Drawing.Drawing2D.MatrixOrder.Append);
            SolidBrush pincel = new SolidBrush(Color.FromArgb(alfa(), cor));
            g.FillRectangle(pincel, -tamanho / 2, -tamanho / 4, tamanho, tamanho / 2);
            pincel.Dispose();
            g.ResetTransform();
        }
    }
}
