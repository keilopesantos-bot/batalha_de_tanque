# Batalha de Tanques

Simulação de uma batalha entre dois grupos de tanques autónomos — **Azul** e **Vermelho** — desenvolvida em **Visual C# (Windows Forms + GDI+)** para a unidade curricular de **Programação de Interfaces Gráficas** (Engenharia da Computação Gráfica e Multimédia, IPVC — 2026/2027).

Todos os tanques são controlados por Inteligência Artificial: vagueiam pela arena, mantêm-se em grupo, evitam obstáculos, perseguem e disparam contra os inimigos e fogem quando estão quase destruídos. O utilizador define as capacidades de cada grupo e assiste à batalha.

**Modo de jogo:** simulação estratégica para **1 ou 2 jogadores no mesmo computador**. Cada jogador configura um exército (Azul ou Vermelho) dentro de um orçamento de pontos e assiste ao confronto entre os dois grupos autónomos. Ninguém controla os tanques durante a batalha.

---

## Índice

1. [Requisitos](#requisitos)
2. [Como abrir e executar](#como-abrir-e-executar)
3. [Como jogar](#como-jogar)
4. [Parâmetros dos grupos](#parâmetros-dos-grupos)
5. [Regras da batalha](#regras-da-batalha)
6. [Estrutura do projeto](#estrutura-do-projeto)
7. [Matéria aplicada](#matéria-aplicada)
8. [Estado do desenvolvimento](#estado-do-desenvolvimento)
9. [Como colaborar](#como-colaborar)
10. [Autoras](#autoras)

---

## Requisitos

- Windows 10 ou 11
- **Visual Studio Community** 2022 ou posterior, com o workload **".NET desktop development"**
- **.NET Framework 4.7.2** (ou superior)
- Referência ao assembly **System.Numerics** (já incluída no projeto) — usada para os vetores `Vector2`

## Como abrir e executar

1. Clonar o repositório:
   ```powershell
   git clone https://github.com/keilopesantos-bot/batalha_de_tanque.git
   ```
2. Abrir o ficheiro **`batalhaTanque.slnx`** no Visual Studio Community.
3. Carregar em **▶ Iniciar** (ou **F5**).

## Como jogar

A batalha é automática: o papel do utilizador é **configurar os grupos** e **acompanhar o confronto**.

1. Abrir **Opções → Parâmetros dos Grupos...** e distribuir os pontos de cada grupo (ver [Parâmetros](#parâmetros-dos-grupos)).
2. Carregar em **OK** — a arena é gerada com os novos valores.
3. Escolher **Simulação → Nova Simulação** para começar a batalha.
4. Acompanhar o confronto:
   - o **placar** no canto superior esquerdo mostra quantos tanques restam a cada grupo;
   - a **barra por cima de cada tanque** mostra a massa que lhe resta (verde = intacto, vermelho = quase destruído);
   - clicar num tanque mostra os seus dados e alcances.
5. A simulação termina quando **todos os tanques de um grupo forem destruídos**: aparece a faixa *"Vitória do grupo …!"* e, passado 1,5 s, a pergunta *"Começar uma nova simulação?"*.

### Menus

| Menu | Opção | O que faz |
|---|---|---|
| **Simulação** | Nova Simulação | Cria uma nova arena (obstáculos e tanques em posições aleatórias) e inicia a animação |
| | Pausa / Continuar | Pára / retoma a animação (também com a tecla **Espaço**) |
| | Sair | Fecha a aplicação |
| **Opções** | Parâmetros dos Grupos... | Abre o diálogo de configuração dos dois grupos |
| **Ajuda** | Como Funciona | Resumo das regras |
| | Sobre | Informação sobre o trabalho e as autoras |

### Controlos de rato e teclado

O utilizador não controla os tanques, mas pode observar e alterar o cenário:

| Ação | Efeito |
|---|---|
| **Botão esquerdo** num tanque | Seleciona-o: contorno tracejado, círculo do **alcance de visão** (branco), círculo do **alcance dos tiros** (laranja) e ficha com massa, parâmetros e estado ("A FUGIR") |
| **Botão esquerdo** fora dos tanques | Retira a seleção |
| **Botão direito** num obstáculo | Retira o obstáculo |
| **Botão direito** num espaço livre | Coloca um obstáculo novo |
| **Espaço** | Pausa / continua (aparece "PAUSA" no ecrã) |
| **Esc** | Esconde a seleção |
| Redimensionar a janela | A arena acompanha o tamanho da janela |

**Controlos de teste (temporários).** Servem apenas para testar o combate enquanto a IA não está concluída. Estão no `FormMain.cs` entre `===== TESTES =====` e `===== fim dos testes =====` e serão retirados na versão final, porque os tanques têm de ser autónomos.

| Ação | Efeito |
|---|---|
| Shift + botão esquerdo | Os tanques **azuis** viram-se e disparam para o ponto clicado |
| Shift + botão direito | Os tanques **vermelhos** viram-se e disparam para o ponto clicado |
| Ctrl + clique num tanque | Simula um tiro recebido (para testar danos, fumo e explosão) |

## Parâmetros dos grupos

Cada grupo é configurado no diálogo **Parâmetros dos Grupos**:

| Parâmetro | Intervalo | Efeito |
|---|---|---|
| Velocidade | 1–10 pontos | Velocidade máxima do tanque |
| Poder de destruição | 1–10 pontos | Dano causado por cada projétil |
| Alcance de visão | 1–10 pontos | Distância a que deteta inimigos |
| Alcance dos tiros | 1–10 pontos | Distância máxima que os projéteis percorrem |
| Massa | 30–150 | "Vida" do tanque; determina resistência e aceleração |
| Fator de agrupamento | 0–2 | Tendência para se manter junto do grupo |
| Fator de perseguição | 0–2 | Intensidade com que persegue um inimigo detetado |
| Fator de fuga | 0–2 | Intensidade com que foge quando está quase destruído |
| N.º de tanques | 1–15 | Dimensão do grupo |

### Equilíbrio entre grupos

Para que nenhum grupo seja superior em tudo, existem dois constrangimentos:

- **Orçamento de pontos:** cada grupo tem **30 pontos** para distribuir por Velocidade, Poder, Visão e Alcance dos tiros. O botão **OK** fica desativado enquanto um grupo exceder o orçamento.
- **Física (2.ª lei de Newton, a = F / m):**
  - `aceleração = força do motor / massa` — mais massa, arranque mais lento;
  - `resistência = massa / 10` — mais massa, mais resistente aos tiros.

Os três fatores (agrupamento, perseguição e fuga) não gastam pontos: não tornam o tanque mais forte, apenas mudam o seu comportamento.

## Regras da batalha

- A arena tem **pelo menos 5 obstáculos** circulares em posições aleatórias. Os projéteis param ao atingir um obstáculo ou ao sair da arena.
- Os tanques **vagueiam** em direção a pontos aleatórios, **mantêm-se juntos** e **evitam os obstáculos**.
- Quando um tanque **deteta um inimigo** (dentro do alcance de visão), persegue-o e **dispara** quando este fica dentro do alcance dos tiros. Os restantes tanques do grupo tendem a segui-lo.
- Cada tanque só volta a disparar após **0,8 s de recarga**.
- Os projéteis só atingem **tanques inimigos** (não há fogo amigo). A colisão é detetada entre círculos: distância entre centros menor que a soma dos raios.
- **Dano:** cada projétil retira ao inimigo uma percentagem da sua massa máxima:
  `dano (%) = poder × 10 / (10 + resistência do alvo)`
  Por exemplo, um tiro de poder 8 num tanque de massa 80 (resistência 8) retira 4,4 % da massa; são precisos cerca de 24 tiros para o destruir.
- Quando a massa desce abaixo de **50 %**, o tanque começa a **deitar fumo**.
- Quando a massa desce abaixo de **25 %**, o tanque **tenta fugir** (`QuaseDestruido`).
- **Recuperação:** depois de **2 s sem ser atingido**, a massa recupera **1 % por segundo**, até ao máximo.
- Um tanque sem massa é **destruído**: explode e é retirado da arena.

### Visualização da massa e dos danos

- **Barra por cima de cada tanque:** o comprimento é proporcional à massa e a cor passa de verde (intacto) a amarelo e vermelho (quase destruído).
- **Fumo** a sair dos tanques com menos de metade da massa.
- **Faíscas** no ponto onde um projétil acerta.
- **Explosão** quando um tanque é destruído: faíscas, destroços da cor da equipa a rodar e uma nuvem de fumo.
- **Vence** o grupo que tiver tanques quando o outro ficar sem nenhum. Se os últimos tanques dos dois grupos forem destruídos ao mesmo tempo, é **empate**.

## Estrutura do projeto

| Ficheiro | Descrição |
|---|---|
| `FormMain.cs` | Janela principal: menu, `Timer` da animação, double buffer, rato, teclado (pausa), redimensionamento e fim de jogo |
| `FormParametros.cs` | Diálogo de parâmetros dos dois grupos, com validação do orçamento de pontos |
| `Arena.cs` | Ambiente da simulação (*singleton*): obstáculos, tanques, projéteis e partículas; `move()`, `draw()`, disparos, colisões, fim de jogo (`Terminou`, `Vencedor`), seleção e obstáculos com o rato, placar |
| `ParametrosGrupo.cs` | Parâmetros de um grupo e valores derivados (velocidade máx., aceleração, resistência, alcances em píxeis) |
| `Tanque.cs` | Estado comum do tanque (posição, velocidade, massa, equipa) e movimento |
| `TanqueDesenho.cs` | Desenho do tanque rodado na direção do movimento e da barra de massa (`partial class Tanque`) |
| `TanqueCombate.cs` | Combate do tanque (`partial class Tanque`): recarga, `recebeDano()`, `recupera()` e `QuaseDestruido` |
| `Projetil.cs` | Projétil: movimento, alcance e desenho |
| `Particula.cs` | Partícula base (`lifeSpan`, `isDead()`) e subclasses `Faisca`, `Fumo` e `Destroco` |
| `SistemaParticulas.cs` | Conjunto de partículas: `explosao()`, `impacto()`, `fumo()`, remoção das partículas mortas |
| `Obstaculo.cs` | Obstáculo circular |

### Ciclo da animação

```
Timer.Tick (a cada 20 ms)
 ├─ calculaMover()   → Arena.move()
 │                      ├─ tanques: recarga, recuperação de massa, movimento, fumo
 │                      ├─ projéteis: movimento, colisão com inimigos/obstáculos, dano
 │                      ├─ remove tanques destruídos (e cria a explosão)
 │                      └─ partículas: movimento e remoção das mortas
 ├─ redesenhaArena() → double buffer → Arena.draw()
 │                      → obstáculos, tanques, projéteis, partículas,
 │                        seleção, placar, faixa de vitória (e "PAUSA")
 └─ verificaFim()    → se um grupo ficou sem tanques: espera 1,5 s,
                        pára o Timer e pergunta se quer nova simulação
```

## Matéria aplicada

O projeto usa exclusivamente a matéria dos diapositivos da unidade curricular:

| Tema | Diapositivos | Onde é usado |
|---|---|---|
| Desenho com GDI+ (Pen, Brush, formas, texto, tracejado, transparência) | CS02 | Tanques, obstáculos, projéteis, barras de massa, placar, ficha do tanque, faixa de vitória |
| Transformadas e animação (Timer, Double Buffer) | CS03 | Rotação dos tanques, ciclo da animação |
| Vetores e movimento, atrito, fronteiras, interação | CS04 | `Vector2`, movimento dos projéteis, remoção ao sair da arena, atrito das faíscas, rato |
| Forças e massa (a = F / m) | CS05 | Aceleração e resistência dependentes da massa; fumo que sobe (força oposta à gravidade) |
| Ângulos e coordenadas polares (`Atan2`, `Cos`, `Sin`) | CS06 | Orientação do tanque, direção do disparo, direção aleatória das partículas |
| Sistemas de partículas, herança e polimorfismo | CS07 | `Particula` e subclasses `Faisca`, `Fumo`, `Destroco` (com rotação, como a `PartiPoli`); explosões, impactos e fumo |
| Comportamentos (busca, fuga, vaguear, desvio de obstáculos) | CS08 | IA dos tanques *(em desenvolvimento)* |
| Comportamentos de grupo (coesão, separação, alinhamento) | CS09 | Manter os tanques juntos *(em desenvolvimento)* |
| Gestor de movimento (`IBoid`, `SteerManager`, singleton) | CS10 | Arena singleton; IA dos tanques *(em desenvolvimento)* |

## Estado do desenvolvimento

- [x] Janela redimensionável, menu, `Timer` e double buffer
- [x] Arena com obstáculos aleatórios e dois grupos de tanques
- [x] Desenho dos tanques rodados e barra de massa
- [x] Diálogo de parâmetros com orçamento de pontos
- [x] Projéteis, recarga e `Arena.Dispara()`
- [ ] Movimento autónomo: vaguear, desvio de obstáculos, força das laterais *(Daisy)*
- [ ] Comportamento de grupo *(Daisy)*
- [ ] Deteção de inimigos, perseguição e decisão de disparo *(Daisy)*
- [x] Danos, recuperação de massa e destruição *(Keila)*
- [x] Explosões, impactos e fumo com partículas *(Keila)*
- [ ] Fuga com pouca massa *(Daisy)*
- [x] Fim de jogo, placar, seleção de tanques com o rato, obstáculos colocados pelo utilizador, pausa com Espaço *(Keila)*
- [ ] Retirar os controlos de teste quando a IA estiver pronta
- [ ] Relatório

## Como colaborar

Cada autora trabalha em ficheiros diferentes para evitar conflitos.

```powershell
git pull                          # antes de começar
# ... trabalhar e testar ...
git add -A
git commit -m "descrição do que foi feito"
git push                          # depois de cada passo que funcione
```

| Autora | Responsável por |
|---|---|
| Keila | Interface, desenho e combate: `FormMain`, `FormParametros`, `TanqueDesenho`, `TanqueCombate`, `Projetil`, `Particula`, `SistemaParticulas` |
| Daisy | Inteligência artificial e movimento: `Tanque.cs`, `IBoid`, `SteerManager` |

### Ligação entre a IA e o combate

O que a IA (`Tanque.cs`) pode usar da parte do combate:

| Membro | Para quê |
|---|---|
| `Arena.Instancia` | Aceder à arena (tanques, obstáculos) a partir de qualquer classe |
| `Arena.Instancia.DisparaPara(this, inimigo.Pos)` | Virar o tanque para o inimigo e disparar (respeita a recarga). **Não verifica o alcance:** confirmar antes que a distância é menor que `Param.AlcanceTiroPx` |
| `PodeDisparar` | `true` se o tanque já recarregou |
| `QuaseDestruido` | `true` abaixo de 25 % da massa — altura de fugir |
| `Param.AlcanceVisaoPx`, `Param.VelocidadeMax`, `Param.Aceleracao`, fatores | Parâmetros do grupo para os comportamentos |
| `Arena.Instancia.Restantes(equipa)` | Quantos tanques restam de uma equipa |

## Autoras

- **Keila Santos**
- **Daisy Varela**

Programação de Interfaces Gráficas — Engenharia da Computação Gráfica e Multimédia, Instituto Politécnico de Viana do Castelo, 2026/2027.
