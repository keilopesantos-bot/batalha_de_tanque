using System;
using System.Numerics;
using System.Threading;

namespace batalhaTanque
{
    enum Equipa { Azul, Vermelho }

    public interface IBoid
    {
        Vector2 getVelocidade(); // velocidade atual
        void setVelocidade(Vector2 v);
        float getVeloMaxima(); // velocidade máxima
        Vector2 getPosicao(); //posição atual
        void setPosicao(Vector2 p);
        float getMassa();
    }

    // O desenho está em TanqueDesenho.cs (mesma classe, graças ao "partial").
    partial class Tanque : IBoid
    {
        public Vector2 Pos, Velo;
        public float Massa, MassaMax, Angulo;
        public Equipa Grupo;
        public ParametrosGrupo Param;
        public bool Vivo = true;
        public float Raio = 16;
        public Tanque Inimigo;
        public SteerManager steering;


        public Tanque(Equipa e, ParametrosGrupo p, Vector2 pos)
        {
            Grupo = e;
            Param = p;
            Pos = pos;
            MassaMax = Massa = p.Massa;
            Velo = new Vector2(0);
            // Azul olha para a direita, Vermelho para a esquerda
            Angulo = (e == Equipa.Azul) ? 0 : (float)Math.PI;
            steering = new SteerManager(this);
        }

        // Aqui somamos as forças do comportamentos e aplicamo-as 
        public class SteerManager
        {
            public Vector2 steering; // Soma das forças 
            public IBoid host; // Quem é controlado

            const float MAX_FORCE = ParametrosGrupo.FORCA_MOTOR;
            private static Random rnd = new Random();
            private Vector2 destino; // Destino para onde os tanques vageiam 
            private bool temDestino = false;

            public SteerManager(IBoid h)
            {
                host = h;
                steering = new Vector2(0);
            }

            // Ir para um tanque
            public void seek(Vector2 alvo, float peso = 1)
            {
                steering += doSeek(alvo) * peso;
            }

            // Fugir de um tanque da equipa contrária que esteja por perto

            public void flee(Vector2 alvo, float distancia = float.MaxValue, float peso = 1)
            {
                if (Vector2.Distance(host.getPosicao(), alvo) < distancia)
                    steering += doFlee(alvo) * peso;
            }

            // Perseguir o alvo indo para onde ele vai estar
            public void pursuit(IBoid alvo)
            {
                seek(posicaoFutura(alvo));
            }

            //O tanque foge de onde o inimigo vai estar
            public void evade(IBoid alvo, float peso = 1)
            {
                flee(posicaoFutura(alvo), float.MaxValue, peso);
            }

            // Faz os tanques vagearem por pontos aleatórios no mapa
            public void wander()
            {
                // Verifica se o tanque já chegou ao seu novo destino ou se está num obstáculo
                if (!temDestino || Vector2.Distance(host.getPosicao(), destino) < 40 ||
                    Arena.Instancia.Obstaculos.Exists(
                        O => Vector2.Distance(destino, O.Pos) < O.Raio + 20))
                {
                    var area = Arena.Instancia.Area;
                    destino = new Vector2(rnd.Next(30, area.Width - 30),
                                            rnd.Next(30, area.Height - 30));

                    temDestino = true;
                }
                seek(destino);
            }

            // Faz o tanque abrandar
            public void travar()
            {
                steering -= host.getVelocidade() * 5;
            }

            // Desviar dos obstáculos e das paredes 
            public void evitar()
            {
                Vector2 pos = host.getPosicao();

                foreach (Obstaculo o in Arena.Instancia.Obstaculos)
                {
                    float d = Vector2.Distance(pos, o.Pos);
                    if (d > 0 && d < o.Raio + 46)
                    {
                        steering += (pos - o.Pos) / d * MAX_FORCE;
                    }

                }
                var area = Arena.Instancia.Area;
                if (pos.X < 30) steering.X += MAX_FORCE;
                if (pos.X > area.Width - 30) steering.X -= MAX_FORCE;
                if (pos.Y < 30) steering.Y += MAX_FORCE;
                if (pos.Y > area.Height - 30) steering.Y -= MAX_FORCE;

            }

            // Força para ir até o seu destino: velocidade desejada - velocidade atual
            private Vector2 doSeek(Vector2 alvo)
            {
                if (alvo == host.getPosicao()) return new Vector2(0);
                Vector2 desejada = Vector2.Normalize(alvo - host.getPosicao())
                    * host.getVeloMaxima();
                return desejada - host.getVelocidade();
            }

            // Força para fugir, tem o sentido contrário
            private Vector2 doFlee(Vector2 alvo)
            {
                if (alvo == host.getPosicao()) return new Vector2(0);
                Vector2 desejada = Vector2.Normalize(host.getPosicao() - alvo)
                    * host.getVeloMaxima();
                return desejada - host.getVelocidade();
            }

            // Prevê onde o tanque inimigo vai estar em alguns segundos 
            private Vector2 posicaoFutura(IBoid alvo)
            {
                float t = Vector2.Distance(host.getPosicao(), alvo.getPosicao())
                    / host.getVeloMaxima();
                return alvo.getPosicao() + alvo.getVelocidade() * Math.Min(t, 30);
            }

            // Limitaa o tamanho de um vetor
            private Vector2 truncate(Vector2 v, float max)
            {
                if (v.Length() > max) return Vector2.Normalize(v) * max;
                return v;
            }

            // Forças de Navegação sendo aplicadas
            public void update()
            {
                steering = truncate(steering, MAX_FORCE); // limita a força
                steering = steering / host.getMassa(); // Fórmula de aceleração de Newton (aceleração = força / massa)
                Vector2 velo = truncate(host.getVelocidade() + steering, host.getVeloMaxima());
                host.setVelocidade(velo);
                host.setPosicao(host.getPosicao() + velo);
                reset();

            }

            private void reset()
            {
                steering = new Vector2(0);
            }
        }


        // Apartir daqui temos os Métodos do IBoid, através deles que o SteerManager consegue ler e alterar os tanques
        public Vector2 getVelocidade()
        {
            return Velo;                //  velocidade atual
        }

        public void setVelocidade(Vector2 v)
        {
            Velo = v;                  // nova velocidade
        }

        public float getVeloMaxima()
        {
            return Param.VelocidadeMax;  // limites da velocidade de cada grupo
        }

        public Vector2 getPosicao()
        {
            return Pos;           // posição onde se encontram
        }

        public void setPosicao(Vector2 p)
        {
            Pos = p;            // nova posição
        }

        public float getMassa()
        {
            return MassaMax;  // ou seja, quanto maior for a massa
        }

        // Comportamentos autónomos dos tanques que ocorrem a cada batida do Timer

        public void move()
        {
            Inimigo = null;
            Tanque lider = null; // tanque que vê o tanque inimigo
            Vector2 soma = new Vector2(0); // soma das posições dos seus colegas
            int n = 0; // número de colegas por perto
            float min = Param.AlcanceVisaoPx;  // mas só consegue ver os que estão no seu campo de visão



            // Aqui o nosso tanque líder faz a distinção entre os tanques para ver se realmente deve atacar.
            //Avalia se é um tanque da sua equipa, se está destruído ou não e a sua localização

            foreach (Tanque o in Arena.Instancia.Tanques)
            {
                if (o == this || !o.Vivo) continue;
                float d = Vector2.Distance(Pos, o.Pos);

                if (o.Grupo != Grupo)
                {
                    if (d < min) { min = d; Inimigo = o; }
                }
                else
                {
                    steering.flee(o.Pos, 45, 2);
                    if (d < Param.AlcanceVisaoPx) { soma += o.Pos; n++; }
                    if (o.Inimigo != null) lider = o;
                }
            }

            // Aqui o tanque toma as decisões cabiveis na sua situação, ou seja fugir se tiver pouca vida,
            // atacar, perseguir, abradar, seguir o seu colega e vagear pelo mapa. 
            if (Inimigo != null && QuaseDestruido)
                steering.evade(Inimigo, Param.FatorFuga);
            else if (Inimigo != null)
            {
                if (min > Param.AlcanceTiroPx * 0.7f)
                    steering.pursuit(Inimigo);
                else
                    steering.travar();
            }
            else if (lider != null && !QuaseDestruido && Param.FatorPerseguicao > 0)
                steering.seek(lider.Pos, Param.FatorPerseguicao);
            else
                steering.wander();


            // somar a força de grupo
            if (n > 0 && Vector2.Distance(soma / n, Pos) > 60)
                steering.seek(soma / n, Param.FatorAgrupamento * 0.5f);

            // somar o desvio
            steering.evitar();
            steering.update();

            // Evita que os tanques passem em cima dos obstáculos 
            foreach (Obstaculo obs in Arena.Instancia.Obstaculos)
            {
                float limite = obs.Raio * 1.2f + Raio;

                if (Vector2.Distance(Pos, obs.Pos) < limite && Pos != obs.Pos)
                {
                    Vector2 fora = Vector2.Normalize(Pos - obs.Pos);
                    Pos = obs.Pos + fora * limite;      // volta para a borda
                }
            }

            if (Velo.Length() > 0.01f)
                Angulo = (float)Math.Atan2(Velo.Y, Velo.X);

        }

    }
}