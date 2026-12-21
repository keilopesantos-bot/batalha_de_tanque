# Batalha de Tanques

Simulação de uma batalha entre dois grupos de tanques autónomos — **Azul** e **Vermelho** — desenvolvida em **Visual C# (Windows Forms + GDI+)** para a unidade curricular de **Programação de Interfaces Gráficas** (Engenharia da Computação Gráfica e Multimédia, IPVC — 2026/2027).

Todos os tanques são controlados por Inteligência Artificial: vagueiam pela arena, mantêm-se em grupo, evitam obstáculos, perseguem e disparam contra os inimigos e fogem quando estão quase destruídos. O utilizador define as capacidades de cada grupo e assiste à batalha.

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
4. Acompanhar o confronto: a **barra por cima de cada tanque** mostra a massa que lhe resta (verde = intacto, vermelho = quase destruído).
5. A simulação termina quando **todos os tanques de um grupo forem destruídos**.

### Menus

| Menu | Opção | O que faz |
|---|---|---|
| **Simulação** | Nova Simulação | Cria uma nova arena (obstáculos e tanques em posições aleatórias) e inicia a animação |
| | Pausa | Pára / retoma a animação |
| | Sair | Fecha a aplicação |
| **Opções** | Parâmetros dos Grupos... | Abre o diálogo de configuração dos dois grupos |
| **Ajuda** | Como Funciona | Resumo das regras |
| | Sobre | Informação sobre o trabalho e as autoras |

### Controlos de rato e teclado

| Ação | Efeito |
|---|---|
| Clique na arena | *(teste temporário)* todos os tanques disparam na direção do ponto clicado |
| Redimensionar a janela | A arena acompanha o tamanho da janela |

> Os controlos finais (selecionar um tanque para ver os seus dados, colocar/retirar obstáculos, tecla de pausa) estão planeados — ver [Estado do desenvolvimento](#estado-do-desenvolvimento).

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

- A arena tem **pelo menos 5 obstáculos** circulares em posições aleatórias. Os projéteis param ao atingir um obstáculo.
- Os tanques **vagueiam** em direção a pontos aleatórios, **mantêm-se juntos** e **evitam os obstáculos**.
- Quando um tanque **deteta um inimigo** (dentro do alcance de visão), persegue-o e **dispara** quando este fica dentro do alcance dos tiros. Os restantes tanques do grupo tendem a segui-lo.
- Cada tanque só volta a disparar após **0,8 s de recarga**.
- **Dano:** cada projétil retira ao inimigo uma percentagem da sua massa máxima:
  `dano (%) = poder × 10 / (10 + resistência do alvo)`
- Quando a massa desce abaixo de **25 %**, o tanque **tenta fugir**.
- Com o tempo, a massa vai sendo **recuperada** (cerca de 1 % por segundo quando não está a ser atingido).
- Um tanque sem massa é **destruído** e retirado da arena.
- **Vence** o grupo que tiver tanques quando o outro ficar sem nenhum.

## Estrutura do projeto

| Ficheiro | Descrição |
|---|---|
| `FormMain.cs` | Janela principal: menu, `Timer` da animação, double buffer, eventos de rato e redimensionamento |
| `FormParametros.cs` | Diálogo de parâmetros dos dois grupos, com validação do orçamento de pontos |
| `Arena.cs` | Ambiente da simulação (*singleton*): contém obstáculos, tanques e projéteis; métodos `move()`, `draw()` e `Dispara()` |
| `ParametrosGrupo.cs` | Parâmetros de um grupo e valores derivados (velocidade máx., aceleração, resistência, alcances em píxeis) |
| `Tanque.cs` | Estado comum do tanque (posição, velocidade, massa, equipa) e movimento |
| `TanqueDesenho.cs` | Desenho do tanque rodado na direção do movimento e da barra de massa (`partial class Tanque`) |
| `TanqueCombate.cs` | Controlo do disparo: tempo de recarga (`partial class Tanque`) |
| `Projetil.cs` | Projétil: movimento, alcance, saída da arena e desenho |
| `Obstaculo.cs` | Obstáculo circular |

### Ciclo da animação

```
Timer.Tick (a cada 20 ms)
 ├─ calculaMover()   → Arena.move()  → move tanques e projéteis, trata colisões
 └─ redesenhaArena() → double buffer → Arena.draw() → obstáculos, tanques, projéteis
```

## Matéria aplicada

O projeto usa exclusivamente a matéria dos diapositivos da unidade curricular:

| Tema | Diapositivos | Onde é usado |
|---|---|---|
| Desenho com GDI+ (Pen, Brush, formas, texto) | CS02 | Tanques, obstáculos, projéteis, barras de massa |
| Transformadas e animação (Timer, Double Buffer) | CS03 | Rotação dos tanques, ciclo da animação |
| Vetores e movimento, fronteiras, interação | CS04 | `Vector2`, movimento dos projéteis, remoção ao sair da arena, rato |
| Forças e massa (a = F / m) | CS05 | Aceleração e resistência dependentes da massa |
| Ângulos e coordenadas polares (`Atan2`) | CS06 | Orientação do tanque na direção do movimento |
| Sistemas de partículas | CS07 | Explosões e fumo *(planeado)* |
| Comportamentos (busca, fuga, vaguear, desvio de obstáculos) | CS08 | IA dos tanques *(em desenvolvimento)* |
| Comportamentos de grupo (coesão, separação, alinhamento) | CS09 | Manter os tanques juntos *(em desenvolvimento)* |
| Gestor de movimento (`IBoid`, `SteerManager`, singleton) | CS10 | Arena singleton; IA dos tanques *(em desenvolvimento)* |

## Estado do desenvolvimento

- [x] Janela redimensionável, menu, `Timer` e double buffer
- [x] Arena com obstáculos aleatórios e dois grupos de tanques
- [x] Desenho dos tanques rodados e barra de massa
- [x] Diálogo de parâmetros com orçamento de pontos
- [x] Projéteis, recarga e `Arena.Dispara()`
- [ ] Movimento autónomo: vaguear, desvio de obstáculos, força das laterais *(Dayse)*
- [ ] Comportamento de grupo *(Dayse)*
- [ ] Deteção de inimigos, perseguição e decisão de disparo *(Dayse)*
- [ ] Danos, recuperação de massa e destruição *(Keila)*
- [ ] Fuga com pouca massa *(Dayse)*
- [ ] Explosões e fumo com partículas *(Keila)*
- [ ] Fim de jogo, seleção de tanques com o rato, obstáculos colocados pelo utilizador *(Keila)*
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
| Keila | Interface, desenho e combate: `FormMain`, `FormParametros`, `TanqueDesenho`, `TanqueCombate`, `Projetil`, partículas |
| Dayse | Inteligência artificial e movimento: `Tanque.cs`, `IBoid`, `SteerManager` |

## Autoras

- **Keila Santos**
- **Dayse**

Programação de Interfaces Gráficas — Engenharia da Computação Gráfica e Multimédia, Instituto Politécnico de Viana do Castelo, 2026/2027.
