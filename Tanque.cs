using System;
using System.Numerics;

namespace batalhaTanque
{
    enum Equipa { Azul, Vermelho }

    // Parte comum do Tanque. A Dayse acrescenta aqui o IBoid e o SteerManager.
    // O desenho está em TanqueDesenho.cs (mesma classe, graças ao "partial").
    partial class Tanque
    {
        public Vector2 Pos, Velo;
        public float Massa, MassaMax, Angulo;
        public Equipa Grupo;
        public ParametrosGrupo Param;
        public bool Vivo = true;
        public float Raio = 16;

        public Tanque(Equipa e, ParametrosGrupo p, Vector2 pos)
        {
            Grupo = e;
            Param = p;
            Pos = pos;
            MassaMax = Massa = p.Massa;
            Velo = new Vector2(0);
            // Azul olha para a direita, Vermelho para a esquerda
            Angulo = (e == Equipa.Azul) ? 0 : (float)Math.PI;
        }

        public void move()
        {
            // Provisório: a Dayse substitui isto pelo SteerManager
            Pos += Velo;
            if (Velo.Length() > 0.01f)
                Angulo = (float)Math.Atan2(Velo.Y, Velo.X);   // CS06
        }
    }
}
