using System.Collections.Generic;
using System.Drawing;
using System.Numerics;

namespace batalhaTanque
{
    // Sistema de partículas (CS07): guarda todas as partículas e remove as mortas.
    // Em vez de um emissor fixo, as partículas nascem quando algo acontece
    // (um tanque é destruído, um projétil acerta, um tanque danificado deita fumo).
    class SistemaParticulas
    {
        private List<Particula> particulas = new List<Particula>();

        // Explosão quando um tanque é destruído: faíscas, destroços da cor da equipa e fumo
        public void explosao(Vector2 p, Color corEquipa)
        {
            for (int i = 0; i < 60; i++) particulas.Add(new Faisca(p));
            for (int i = 0; i < 10; i++) particulas.Add(new Destroco(p, corEquipa));
            for (int i = 0; i < 25; i++) particulas.Add(new Fumo(p));
        }

        // Pequeno impacto quando um projétil acerta num tanque
        public void impacto(Vector2 p)
        {
            for (int i = 0; i < 8; i++) particulas.Add(new Faisca(p));
        }

        // Uma partícula de fumo (tanques muito danificados)
        public void fumo(Vector2 p)
        {
            particulas.Add(new Fumo(p));
        }

        public void move()
        {
            // Do fim para o início, para poder remover durante o ciclo (CS07)
            for (int i = particulas.Count - 1; i >= 0; i--)
            {
                particulas[i].move();
                if (particulas[i].isDead())
                    particulas.RemoveAt(i);
            }
        }

        public void draw(Graphics g)
        {
            foreach (Particula p in particulas)
                p.draw(g);
        }

        public int Quantidade { get { return particulas.Count; } }
    }
}
