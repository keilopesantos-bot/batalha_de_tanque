using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;

namespace batalhaTanque
{
    // Ambiente da simulação — classe singleton (CS10)
    class Arena
    {
        private static Arena instancia;
        public static Arena Instancia { get { return instancia; } }

        public Size Area;
        public List<Tanque> Tanques = new List<Tanque>();
        public List<Obstaculo> Obstaculos = new List<Obstaculo>();
        public List<Projetil> Projeteis = new List<Projetil>();
        private Random rnd = new Random();

        public Arena(Size s, ParametrosGrupo azul, ParametrosGrupo vermelho)
        {
            instancia = this;
            Area = s;
            // Evita erros se a janela estiver minimizada ao criar a arena
            if (Area.Width < 400 || Area.Height < 200) return;

            criaObstaculos(5);                       // enunciado: pelo menos 5
            criaGrupo(Equipa.Azul, azul);
            criaGrupo(Equipa.Vermelho, vermelho);
        }

        private void criaObstaculos(int n)
        {
            int tentativas = 0;
            while (Obstaculos.Count < n && tentativas < 500)
            {
                tentativas++;
                int r = rnd.Next(25, 50);
                // Longe das laterais onde nascem os tanques
                Vector2 p = new Vector2(rnd.Next(180, Area.Width - 180),
                                        rnd.Next(r + 10, Area.Height - r - 10));
                if (!sobrepoe(p, r + 30))
                    Obstaculos.Add(new Obstaculo(p, r));
            }
        }

        private void criaGrupo(Equipa e, ParametrosGrupo p)
        {
            int xMin = (e == Equipa.Azul) ? 30 : Area.Width - 150;
            int criados = 0, tentativas = 0;
            while (criados < p.N && tentativas < 500)
            {
                tentativas++;
                Vector2 pos = new Vector2(rnd.Next(xMin, xMin + 120), rnd.Next(30, Area.Height - 30));
                if (!sobrepoe(pos, 20) && !tocaTanque(pos))
                {
                    Tanques.Add(new Tanque(e, p, pos));
                    criados++;
                }
            }
        }

        private bool sobrepoe(Vector2 p, float r)
        {
            foreach (Obstaculo o in Obstaculos)
                if (Vector2.Distance(p, o.Pos) < o.Raio + r) return true;
            return false;
        }

        private bool tocaTanque(Vector2 p)
        {
            foreach (Tanque t in Tanques)
                if (Vector2.Distance(p, t.Pos) < t.Raio * 2.5f) return true;
            return false;
        }

        public void move()
        {
            foreach (Tanque t in Tanques)
            {
                t.atualizaRecarga();
                t.move();
            }
            moveProjeteis();
        }

        // ----- Combate -----

        // Dispara na direção para onde o tanque está virado.
        // Devolve false se o tanque ainda está a recarregar.
        public bool Dispara(Tanque t)
        {
            if (!t.PodeDisparar) return false;

            // CS06: do ângulo para um vetor unitário
            Vector2 direcao = new Vector2((float)Math.Cos(t.Angulo), (float)Math.Sin(t.Angulo));
            Projeteis.Add(new Projetil(t, direcao));
            t.iniciaRecarga();
            return true;
        }

        // Vira o tanque para o alvo e dispara
        public bool DisparaPara(Tanque t, Vector2 alvo)
        {
            if (!t.PodeDisparar) return false;

            Vector2 d = alvo - t.Pos;
            t.Angulo = (float)Math.Atan2(d.Y, d.X);
            return Dispara(t);
        }

        private void moveProjeteis()
        {
            // Do fim para o início, para poder remover durante o ciclo
            for (int i = Projeteis.Count - 1; i >= 0; i--)
            {
                Projeteis[i].move();
                if (!Projeteis[i].Ativo) Projeteis.RemoveAt(i);
            }
        }

        public void draw(Graphics g)
        {
            foreach (Obstaculo o in Obstaculos) o.draw(g);
            foreach (Tanque t in Tanques) t.draw(g);
            foreach (Projetil p in Projeteis) p.draw(g);
        }
    }
}
