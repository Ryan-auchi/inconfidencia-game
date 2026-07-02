# Inconfidência

Jogo de estratégia por turnos ambientado no Brasil Imperial, onde o jogador lidera a resistência da Inconfidência Mineira (1789) em missões de sabotagem e retomada contra a ocupação colonial portuguesa.

---

## Confira o GDD
[Game Design Document](Docs/GDD_JOGO_3D.pdf)

## Como Rodar o Projeto

### Requisitos

- **Unity 6000.4.10f1** (Unity 6) — versão exata recomendada para evitar incompatibilidades
- Download via [Unity Hub](https://unity.com/download)

### Passos

**1. Clonar o repositório**
```bash
git clone <url-do-repositorio>
```

**2. Abrir no Unity Hub**
- Abra o Unity Hub
- Clique em **Add → Add project from disk**
- Selecione a pasta clonada
- Certifique-se de abrir com a versão **6000.4.10f1**

**3. Abrir a cena inicial**
- Na aba **Project**, navegue até `Assets/Scenes`
- Dê duplo clique na cena `menu` para abrir

**4. Verificar o Build Settings**
- Vá em **File → Build Settings**
- Confirme que as cenas estão na lista na seguinte ordem:
  1. `menu`
  2. `SelecaoEquipe`
  3. `Missoes`
  4. `CombateTemplate`
  5. `Loja`
- Se alguma estiver faltando: abra a cena e clique **Add Open Scenes**

**5. Rodar**
- Pressione **Play** no Unity Editor para testar
- Ou clique em **File → Build and Run** para gerar o executável

### Observações

- O progresso do jogo é salvo via **PlayerPrefs** do sistema operacional. Para resetar, vá em **Edit → Clear All PlayerPrefs** no Unity Editor
- Os assets de personagem (`Guerreiro.asset`, `Batedor.asset`, etc.) ficam em `Assets/Scripts` — os valores de dano e habilidade podem ser ajustados pelo Inspector sem mexer em código

---

## Elementos do Jogo

| Gênero | Tema | Interação | Forma | Mecânica 1 | Mecânica 2 | Mecânica 3 |
|---|---|---|---|---|---|---|
| Turn Based Strategy | Colonize | Destroy | First Person | Selection | Heist | Instant Death |

---

## Como os Requisitos são Cumpridos

### Gênero: Turn Based Strategy

O combate funciona em rodadas alternadas entre a equipe do jogador e o inimigo.

- Equipe de 3 personagens ataca em sequência (ordem de índice: 0 → 1 → 2)
- Após todos os vivos atacarem, é o turno do inimigo
- Em cada turno o jogador escolhe: **Atacar**, **Especial** ou **Item**
- **Scripts:** `CombatManager.cs` — gerencia a lista `turnosDaRodada`, métodos `IniciarRodada()` e `ProximoTurno()`

---

### Tema: Colonize

A colonização é a força antagônica passiva que estrutura toda a narrativa.

- 5 missões representam regiões de Minas Gerais sob ocupação colonial portuguesa
- Tela de missões exibe mapa com 5 áreas: **vermelho** = ainda sob domínio colonial, **azul** = libertada
- Perder uma missão faz uma área já liberada voltar ao controle colonial (escolhida aleatoriamente)
- Recompensas representam impostos roubados e recursos confiscados da Coroa
- **Script:** `MissoesManager.cs` — controla desbloqueio em cadeia e perda aleatória via `PlayerPrefs`

---

### Interação: Destroy

Cada missão tem como objetivo destruir um símbolo da ocupação colonial.

| Missão | Roubar | Destruir |
|---|---|---|
| 1 — O Primeiro Golpe | Registros de dívidas | Acampamento dos fiscais |
| 2 — Ouro do Povo | Ouro confiscado | Registros de confisco |
| 3 — Silenciando o Ferro | Arsenal militar | Posto de Rio das Mortes |
| 4 — Queimando os Registros | Documentos de famílias expulsas | Cartório de Vila Rica |
| 5 — A Casa do Governador | Tesouro do povo | Palácio do Visconde de Barbacena |

A derrota do inimigo representa a destruição da presença colonial naquele território.

---

### Forma: First Person

Cada personagem tem sua própria câmera em primeira pessoa.

- Câmera muda automaticamente conforme o turno de cada personagem
- Durante o ataque do inimigo, a câmera corta para o POV do personagem alvo
- **Script:** `CameraManager.cs` — método `MostrarCamera(int indice)`

---

### Mecânica 1: Selection

Antes de cada missão, o jogador monta uma equipe de 3 personagens.

- 4 personagens disponíveis, cada um com dano e especial únicos (ver tabela de personagens)
- O **Batedor** fica bloqueado (cinza) até a conclusão da Missão 4
- Dados de cada personagem armazenados em **ScriptableObjects** (`PersonagemData.cs`)
- Seleção persiste entre cenas via classe estática `EquipeSelecionada.cs`
- **Scripts:** `TeamSelection.cs`, `BotaoPersonagem.cs`

---

### Mecânica 2: Heist

O objetivo central de cada fase é invadir, roubar e destruir — não aniquilar o exército.

- Sistema de recompensas: **+10 ouro** sempre ao vencer; **item único** apenas na primeira vitória
- Ouro pode ser gasto na **Loja** em poções de combate
- Missão 4 desbloqueia o personagem **Batedor** como recompensa especial
- **Scripts:** `LojaManager.cs`, `InventarioManager.cs` (acesso via `PlayerPrefs`)

---

### Mecânica 3: Instant Death

Qualquer falha no teste de reflexo resulta em **morte instantânea** do personagem.

- Teste de reflexo: barra móvel percorre 570 unidades; jogador pressiona **Espaço** para parar
- Zona de acerto: ±40 unidades do centro
- Falha → personagem marcado como inconsciente (`personagensVivos[i] = false`), removido da rotação
- Falha com barra saindo pelo final = timeout, também resulta em morte
- Poção de Proteção absorve um ataque (escudo ativo em `escudoAtivo[]`)
- Poção de Reviver ressuscita um aliado aleatório, respeitando a ordem de turno
- **Scripts:** `ReflexoManager.cs`, `CombatManager.ProcessarResultado()`

---

## Personagens

| Personagem | Dano Base | Especial | Efeito do Especial |
|---|---|---|---|
| Guerreiro | 20 | Nenhum | Ataque direto sem efeito adicional |
| Xamã | 12 | Quebra Armadura | Inimigo passa a receber 50% mais dano pelo resto do combate |
| Campeão | 30 | Dano Massivo | Hit único com 2.5× o dano base |
| Batedor | 15 | Veneno | Dano base reduzido + veneno por 3 turnos do inimigo |

> O especial de cada personagem pode ser usado **uma vez por combate**. Após o uso, o botão fica desabilitado para aquele personagem.

---

## Sistema de Progressão

- Missão 1 desbloqueada desde o início; as demais abrem quando todas as anteriores estão completas
- Vitória: **+10 ouro** (sempre) + item exclusivo (somente na primeira vitória de cada fase)
- Missão 4 completa: **Batedor desbloqueado** permanentemente
- Derrota: uma missão concluída aleatória volta para o estado "não completa" (área retomada pela Coroa)
- A missão que falhou permanece disponível para nova tentativa
- Progresso salvo com `PlayerPrefs` (persiste entre sessões)

---

## Itens

| Item | Custo | Efeito |
|---|---|---|
| Poção de Reviver | 10 ouro | Revive um aliado inconsciente aleatório; ele joga nesta rodada se o turno ainda não passou |
| Poção de Proteção | 10 ouro | Ativa escudo no personagem atual; se o inimigo atacá-lo, o escudo absorve e o personagem sobrevive |

> Usar **Reviver** consome o turno do personagem (não pode atacar). Usar **Proteção** não consome o turno.

---

## Inimigos por Missão

| Missão | Vida do Inimigo |
|---|---|
| 1 — O Primeiro Golpe | 100 |
| 2 — Ouro do Povo | 150 |
| 3 — Silenciando o Ferro | 200 |
| 4 — Queimando os Registros | 250 |
| 5 — A Casa do Governador | 300 |

> Vida calculada automaticamente pela fórmula `100 + (faseAtual - 1) * 50` em `EnemyHealth.cs`.

---

## Scripts Implementados

| Script | Responsabilidade |
|---|---|
| `CombatManager.cs` | Sistema de turnos, ações do jogador, uso de itens, vitória e derrota |
| `EnemyHealth.cs` | Barra de vida do inimigo, quebra de armadura, tick de veneno |
| `EnemyTurn.cs` | Execução do turno do inimigo |
| `ReflexoManager.cs` | Mini-game de reflexo (barra móvel + tecla Espaço) |
| `CameraManager.cs` | Troca de câmera em primeira pessoa por personagem |
| `NarracaoManager.cs` | Caixa de narração acumulativa com limite de 8 linhas |
| `PersonagemData.cs` | ScriptableObject com nome, dano, especial e flag de desbloqueio |
| `EquipeSelecionada.cs` | Classe estática que transporta equipe e fase entre cenas |
| `InventarioManager.cs` | Classe estática para ouro e poções via PlayerPrefs |
| `TeamSelection.cs` | Lógica da tela de seleção de equipe |
| `BotaoPersonagem.cs` | Botão de personagem com verificação de desbloqueio |
| `MissoesManager.cs` | Tela de missões: desbloqueio em cadeia, descrições, mapa de colonização |
| `LojaManager.cs` | Tela de loja para compra de poções |
| `SceneLoader.cs` | Navegação entre cenas |

---

## Contexto Educativo

O jogo utiliza a **Inconfidência Mineira (1789)** como base histórica. As missões introduzem o conceito da **derrama** — cobrança abusiva de impostos pela Coroa Portuguesa sobre a produção de ouro em Minas Gerais —, as **Leis de Terras** que legitimavam a expulsão de povos indígenas e mestiços de seus territórios, e a **diversidade étnica** dos combatentes da resistência, que incluía indígenas, negros libertos, mestiços e colonos insatisfeitos. Cada missão é ambientada em locais reais (Vila Rica, Rio das Mortes) e os objetivos refletem ações históricas de resistência e sabotagem contra a administração colonial, tornando o aprendizado de história parte da experiência de jogo.
