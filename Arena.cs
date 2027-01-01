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
        public SistemaParticulas Particulas = new SistemaParticulas();   // K6: explosões e fumo
        public Tanque Selecionado = null;                                 // K7: tanque escolhido com o rato
        private bool iniciada = false;                                    // true depois de criar os grupos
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
            iniciada = true;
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
                // y a partir de 70 px, para os tanques não nascerem por baixo do placar
                Vector2 pos = new Vector2(rnd.Next(xMin, xMin + 120), rnd.Next(70, Area.Height - 30));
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
                t.recupera();
                t.move();

                // Dispara se o inimigo está ao alcance e não está a fugir
                if (t.Inimigo != null && !t.QuaseDestruido &&
                    Vector2.Distance(t.Pos, t.Inimigo.Pos) <= t.Param.AlcanceTiroPx)
                    DisparaPara(t, t.Inimigo.Pos);

                // Tanques com menos de metade da massa deitam fumo (de vez em quando)
                if (t.Massa < t.MassaMax * 0.5f && rnd.Next(4) == 0)
                    Particulas.fumo(t.Pos);
            }
            moveProjeteis();
            removeDestruidos();
            Particulas.move();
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
                Projetil p = Projeteis[i];
                p.move();

                // Acertou num tanque inimigo? (colisão entre círculos: distância < soma dos raios)
                Tanque atingido = tanqueAtingido(p);
                if (atingido != null)
                {
                    atingido.recebeDano(p.Poder);
                    Particulas.impacto(p.Pos);
                    p.Ativo = false;
                }

                // Os projéteis também param nos obstáculos e ao sair da arena (CS04, fronteiras)
                if (bateObstaculo(p) || saiuArea(p)) p.Ativo = false;

                if (!p.Ativo) Projeteis.RemoveAt(i);
            }
        }

        private Tanque tanqueAtingido(Projetil p)
        {
            foreach (Tanque t in Tanques)
                if (t.Vivo && t.Grupo != p.Grupo &&
                    Vector2.Distance(p.Pos, t.Pos) < t.Raio + Projetil.RAIO)
                    return t;
            return null;
        }

        // Os obstáculos são quadrados de lado 2 × Raio: o projétil bate quando está
        // dentro do quadrado (diferença em X e em Y menor que metade do lado)
        private bool bateObstaculo(Projetil p)
        {
            foreach (Obstaculo o in Obstaculos)
                if (dentroDoQuadrado(p.Pos, o, Projetil.RAIO)) return true;
            return false;
        }

        private bool dentroDoQuadrado(Vector2 p, Obstaculo o, float margem)
        {
            return Math.Abs(p.X - o.Pos.X) < o.Raio + margem &&
                   Math.Abs(p.Y - o.Pos.Y) < o.Raio + margem;
        }

        private bool saiuArea(Projetil p)
        {
            return p.Pos.X < 0 || p.Pos.X > Area.Width ||
                   p.Pos.Y < 0 || p.Pos.Y > Area.Height;
        }

        // Retira do cenário os tanques sem massa (do fim para o início, CS04)
        private void removeDestruidos()
        {
            for (int i = Tanques.Count - 1; i >= 0; i--)
            {
                if (!Tanques[i].Vivo)
                {
                    Color cor = (Tanques[i].Grupo == Equipa.Azul) ? Color.RoyalBlue : Color.Firebrick;
                    Particulas.explosao(Tanques[i].Pos, cor);
                    if (Tanques[i] == Selecionado) Selecionado = null;
                    Tanques.RemoveAt(i);
                }
            }
        }

        // Quantos tanques ainda restam de uma equipa (para o fim de jogo, K7)
        public int Restantes(Equipa e)
        {
            int n = 0;
            foreach (Tanque t in Tanques)
                if (t.Vivo && t.Grupo == e) n++;
            return n;
        }

        // ----- Fim de jogo (K7) -----

        // A batalha termina quando um dos grupos fica sem tanques
        public bool Terminou
        {
            get { return iniciada && (Restantes(Equipa.Azul) == 0 || Restantes(Equipa.Vermelho) == 0); }
        }

        public string Vencedor
        {
            get
            {
                if (!Terminou) return "";
                if (Restantes(Equipa.Azul) > 0) return "Azul";
                if (Restantes(Equipa.Vermelho) > 0) return "Vermelho";
                return "Empate";
            }
        }

        // ----- Interação com o rato (K7) -----

        // Botão esquerdo: escolhe o tanque clicado (ou nenhum, se clicar fora)
        public void Seleciona(Vector2 p)
        {
            Selecionado = null;
            foreach (Tanque t in Tanques)
                if (Vector2.Distance(p, t.Pos) < t.Raio + 4)
                {
                    Selecionado = t;
                    break;
                }
        }

        // Botão direito: retira o obstáculo clicado, ou põe um novo num espaço livre
        public void AlternaObstaculo(Vector2 p)
        {
            for (int i = Obstaculos.Count - 1; i >= 0; i--)
                if (dentroDoQuadrado(p, Obstaculos[i], 0))
                {
                    Obstaculos.RemoveAt(i);
                    return;
                }

            const float RAIO_NOVO = 30;
            bool dentro = p.X > RAIO_NOVO && p.X < Area.Width - RAIO_NOVO &&
                          p.Y > RAIO_NOVO && p.Y < Area.Height - RAIO_NOVO;
            if (dentro && !sobrepoe(p, RAIO_NOVO + 5) && !tocaTanque(p))
                Obstaculos.Add(new Obstaculo(p, RAIO_NOVO));
        }

        // ----- Desenho -----

        public void draw(Graphics g)
        {
            foreach (Obstaculo o in Obstaculos) o.draw(g);
            foreach (Tanque t in Tanques) t.draw(g);
            foreach (Projetil p in Projeteis) p.draw(g);
            Particulas.draw(g);

            g.ResetTransform();
            desenhaSelecao(g);
            desenhaPlacar(g);
            if (Terminou) desenhaFim(g);
        }

        // Contagem de tanques de cada grupo (canto superior esquerdo)
        private void desenhaPlacar(Graphics g)
        {
            Font f = new Font("Arial", 12, FontStyle.Bold);
            SolidBrush fundo = new SolidBrush(Color.FromArgb(120, Color.Black));
            g.FillRectangle(fundo, 8, 8, 190, 28);
            g.DrawString("Azul: " + Restantes(Equipa.Azul), f, Brushes.LightSkyBlue, 14, 12);
            g.DrawString("Vermelho: " + Restantes(Equipa.Vermelho), f, Brushes.Salmon, 88, 12);
            fundo.Dispose();
            f.Dispose();
        }

        // Tanque escolhido: contorno, alcances e ficha com os dados
        private void desenhaSelecao(Graphics g)
        {
            Tanque t = Selecionado;
            if (t == null || !t.Vivo) return;

            // Contorno tracejado à volta do tanque
            Pen contorno = new Pen(Color.White, 2);
            contorno.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            g.DrawEllipse(contorno, t.Pos.X - t.Raio - 8, t.Pos.Y - t.Raio - 8,
                          (t.Raio + 8) * 2, (t.Raio + 8) * 2);
            contorno.Dispose();

            // Alcance de visão e alcance dos tiros
            float v = t.Param.AlcanceVisaoPx, a = t.Param.AlcanceTiroPx;
            Pen visao = new Pen(Color.FromArgb(90, Color.White), 1);
            Pen tiro = new Pen(Color.FromArgb(120, Color.Orange), 1);
            g.DrawEllipse(visao, t.Pos.X - v, t.Pos.Y - v, v * 2, v * 2);
            g.DrawEllipse(tiro, t.Pos.X - a, t.Pos.Y - a, a * 2, a * 2);
            visao.Dispose();
            tiro.Dispose();

            // Ficha no canto superior direito
            string texto =
                "Tanque " + (t.Grupo == Equipa.Azul ? "Azul" : "Vermelho") + "\n" +
                "Massa: " + t.Massa.ToString("0") + " / " + t.MassaMax.ToString("0") +
                " (" + (100 * t.Massa / t.MassaMax).ToString("0") + "%)\n" +
                "Velocidade: " + t.Param.Velocidade + "   Poder: " + t.Param.Poder + "\n" +
                "Visão: " + t.Param.Visao + "   Alcance: " + t.Param.AlcanceTiro + "\n" +
                "Aceleração: " + t.Param.Aceleracao.ToString("0.00") +
                "   Resistência: " + t.Param.Resistencia.ToString("0.0") +
                (t.QuaseDestruido ? "\nA FUGIR (pouca massa)" : "");
            Font f = new Font("Arial", 10);
            SizeF tam = g.MeasureString(texto, f);
            float x = Area.Width - tam.Width - 18, y = 8;
            SolidBrush fundo = new SolidBrush(Color.FromArgb(170, Color.Black));
            g.FillRectangle(fundo, x - 6, y, tam.Width + 12, tam.Height + 8);
            g.DrawString(texto, f, Brushes.White, x, y + 4);
            fundo.Dispose();
            f.Dispose();
        }

        // Faixa com o vencedor
        private void desenhaFim(Graphics g)
        {
            string texto = (Vencedor == "Empate") ? "Empate!" : "Vitória do grupo " + Vencedor + "!";
            Font f = new Font("Arial", 28, FontStyle.Bold);
            SizeF tam = g.MeasureString(texto, f);
            SolidBrush fundo = new SolidBrush(Color.FromArgb(170, Color.Black));
            g.FillRectangle(fundo, 0, Area.Height / 2 - tam.Height, Area.Width, tam.Height * 2);
            Brush cor = (Vencedor == "Azul") ? Brushes.LightSkyBlue
                      : (Vencedor == "Vermelho") ? Brushes.Salmon : Brushes.White;
            g.DrawString(texto, f, cor, (Area.Width - tam.Width) / 2, Area.Height / 2 - tam.Height / 2);
            fundo.Dispose();
            f.Dispose();
        }
    }
}
