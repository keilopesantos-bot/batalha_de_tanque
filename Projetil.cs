using System.Drawing;
using System.Numerics;

namespace batalhaTanque
{
    // Projétil disparado por um tanque
    class Projetil
    {
        public const float VELOCIDADE = 8;   // píxeis por tick
        public const float RAIO = 3;

        public Vector2 Pos, Velo;
        public Equipa Grupo;                 // para saber quem é inimigo
        public int Poder;                    // vai servir para o dano
        public bool Ativo = true;
        private float percorrido = 0, alcance;

        // direcao tem de ser um vetor unitário (comprimento 1)
        public Projetil(Tanque t, Vector2 direcao)
        {
            Grupo = t.Grupo;
            Poder = t.Param.Poder;
            alcance = t.Param.AlcanceTiroPx;
            Pos = t.Pos + direcao * 24;      // sai da ponta do canhão
            Velo = direcao * VELOCIDADE;
        }

        public void move()
        {
            Pos += Velo;
            percorrido += VELOCIDADE;
            if (percorrido >= alcance) Ativo = false;
        }

        public void draw(Graphics g)
        {
            g.ResetTransform();
            g.FillEllipse(Brushes.Gold, Pos.X - RAIO, Pos.Y - RAIO, RAIO * 2, RAIO * 2);
        }
    }
}
