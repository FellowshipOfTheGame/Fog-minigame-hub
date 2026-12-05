# Fog-minigame-hub
Hub de minigames do FoG!

Coleção de microgames no estilo WarioWare: cada membro do grupo faz o seu minigame
(poucos segundos, uma ordem curta tipo **"Desvie!"**) e o hub junta todos.

- **Maratona** (a gameplay normal): o jogador escolhe quantos minigames quer jogar.
  Eles são sorteados e **ficam mais difíceis com o tempo**: a cada 3 rodadas o nível
  sobe (1 → 5) e aparece "NÍVEL 2!". O jogador tem 4 vidas.
  **Um minigame só se repete depois de 3 outros** (quando houver pelo menos 4 minigames).
- **Escolher minigame**: joga um minigame específico, repetindo e ficando mais difícil
  até acabarem as vidas (o recorde fica salvo).

### Como a dificuldade sobe

| A cada nível... | Quem faz |
|---|---|
| O jogo fica mais rápido (`Time.timeScale` de 1x no nível 1 até 1.5x no nível 5) | o hub, sozinho |
| O jogador tem menos tempo (de **Duration** até **Duration At Max Level**, no `.asset` do minigame) | o hub, sozinho |
| Obstáculos mais rápidos, mais inimigos, alvos menores... | **cada minigame**, usando `Difficulty`, `ByDifficulty()` e `Level` |

As regras (vidas, nível máximo, rodadas por nível, velocidade máxima, intervalo
mínimo entre repetições) ficam em `Assets/MainCore/Resources/MinigameCatalog.asset`.

Unity **6000.6.12f1**, URP 2D, Input System (o `Input` antigo está desligado).

---

## Criando o seu minigame (passo a passo)

1. No Unity, menu **FoG > Criar novo minigame...**
2. Preencha nome, autor e instrução (ex.: `Pule!`) e clique em **Criar minigame**.
   Ele cria a pasta `Assets/Minigames/<SeuJogo>/` com:
   | Arquivo | O que é |
   |---|---|
   | `SeuJogo.unity` | sua cena (cópia do template, já com câmera, luz 2D e EventSystem) |
   | `SeuJogoMinigame.cs` | seu script, já colocado no objeto `Minigame` da cena |
   | `SeuJogo.asset` | a "ficha" do jogo: nome, instrução, duração, thumbnail... |
3. Programe o jogo no `SeuJogoMinigame.cs` e chame **`Win()`** ou **`Lose()`**.
4. **Faça o jogo ficar mais difícil** com `ByDifficulty(fácil, difícil)` e/ou `Level`
   (veja [Dificuldade](#dificuldade-obrigatório) abaixo).
5. Aperte **Play na sua cena** para testar: o jogo roda em *modo teste* e o nível sobe
   a cada rodada (1, 2, 3, 4, 5, 1...), mostrando no canto da tela o nível, a
   velocidade e o tempo. Não precisa passar pelo menu.
6. Pronto: ao dar Play no `MainMenu`, seu jogo já aparece na maratona e na seleção.

Veja `Assets/Minigames/ExemploBalao` (jogo de objetivo) e
`Assets/Minigames/ExemploDesvie` (jogo de sobrevivência) como referência.

### O script mínimo

```csharp
using FogHub;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FogHub.Minigames.PegueAMoeda
{
    public class PegueAMoedaMinigame : Minigame
    {
        [SerializeField] Transform moeda;

        [Header("Dificuldade: valor no nível 1 → valor no nível máximo")]
        [SerializeField] float velocidadeFacil = 2f;
        [SerializeField] float velocidadeDificil = 6f;

        float velocidade;

        protected override void OnMinigameStart()
        {
            // O jogo começou (a instrução acabou de sumir).
            velocidade = ByDifficulty(velocidadeFacil, velocidadeDificil);
            if (Level >= 3) moeda.localScale *= 0.6f; // a partir do nível 3, moeda menor
        }

        void Update()
        {
            if (!IsPlaying) return;

            moeda.position += Vector3.right * (velocidade * Time.deltaTime);
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
                Win();
        }

        protected override void OnMinigameEnd(bool won)
        {
            // Acabou. O jogo ainda roda ~1s: dá para mostrar uma animação.
        }
    }
}
```

### O que a classe `Minigame` oferece

| Membro | Para que serve |
|---|---|
| `Win()` / `Lose()` | Termina o jogo com vitória/derrota. Chamadas extras são ignoradas. Outros scripts da sua cena também podem chamar (são públicos). |
| `OnMinigameStart()` | Sobrescreva: chamado quando o jogo começa de verdade. |
| `OnMinigameEnd(bool won)` | Sobrescreva: chamado quando o jogo termina. |
| `IsPlaying` | `true` enquanto o jogo está valendo. Use no `Update`. |
| `Difficulty` | De `0` (nível 1, fácil) a `1` (nível máximo, difícil). |
| `ByDifficulty(fácil, difícil)` | Valor entre os dois conforme a dificuldade. Ex.: `ByDifficulty(3f, 8f)` → 3 no nível 1, 8 no nível máximo. |
| `Level` / `MaxLevel` | Nível atual (1 a 5). Bom para mudanças em degraus: `if (Level >= 3) ...` |
| `Speed` | Velocidade atual (o hub já aplica em `Time.timeScale`). |
| `TimeLeft` / `TimeLimit` | Tempo restante / total da rodada, em segundos reais. |

### Dificuldade (obrigatório)

Todo minigame precisa ficar mais difícil conforme o nível sobe. O hub já acelera o
jogo e diminui o tempo, mas o jogo em si também tem que mudar:

- **Valores contínuos** (velocidade, intervalo entre inimigos, tamanho do alvo):
  `velocidade = ByDifficulty(3f, 8f);`
- **Quantidades**: `int inimigos = Mathf.RoundToInt(ByDifficulty(1, 5));`
- **Mudanças em degraus** (mecânica nova): `if (Level >= 3) { /* o alvo começa a se mexer */ }`
- **Tempo**: ajuste **Duration** (nível 1) e **Duration At Max Level** no `.asset`.
  Em jogos de sobrevivência ("Desvie!") deixe os dois iguais, porque sobreviver por
  menos tempo deixaria o jogo *mais fácil*.

Leia esses valores no `OnMinigameStart()` ou no `Start()` (no `Awake()` o nível ainda
pode estar desatualizado). Os exemplos `ExemploBalao` e `ExemploDesvie` mostram os três jeitos.
Dica: deixe os valores "fácil/difícil" como `[SerializeField]` para ajustar no Inspector.

### E quando o tempo acaba?

Depende da opção **Win On Timeout** no seu `.asset`:
- **desmarcada** (padrão): tempo acabou = derrota. Jogos de objetivo: *"Acerte!"*, *"Pegue!"*.
- **marcada**: tempo acabou = vitória. Jogos de sobrevivência: *"Desvie!"*, *"Aguente!"*.

### Ciclo de um minigame

```
Transição (tela "3 / 10")  →  Cena carrega, jogo CONGELADO (Time.timeScale = 0) com a instrução na tela
  →  OnMinigameStart()  →  jogo valendo, barra de tempo correndo
  →  Win()/Lose()/tempo acaba  →  OnMinigameEnd(won)  →  "BOA!"/"ERROU!" por ~1s  →  próximo
```

Como a velocidade usa `Time.timeScale`, **use `Time.deltaTime`** nos movimentos e
timers para que o seu jogo acelere junto. A barra de tempo conta em segundos reais.
O `Awake`/`Start` dos seus scripts rodam normalmente quando a cena carrega (antes
do `OnMinigameStart`). As transições também ficam mais curtas nos níveis altos.

---

## Regras de convivência

1. **Tudo do seu jogo dentro da sua pasta** `Assets/Minigames/<SeuJogo>/`
   (scripts, sprites, sons, prefabs...). Pode criar subpastas à vontade.
2. **Use o namespace** `FogHub.Minigames.<SeuJogo>` (o script gerado já vem assim),
   assim duas pessoas podem ter uma classe `Player` sem conflito.
3. **Não mexa em `Assets/MainCore/`** sem combinar com o pessoal: é o hub de todo mundo.
4. **Não altere `Time.timeScale`, não carregue cenas e não use `DontDestroyOnLoad`**:
   o hub cuida disso.
5. **Input**: use o Input System (`Keyboard.current`, `Mouse.current`, `Gamepad.current`
   ou o `InputSystem_Actions`). `Input.GetKey` não funciona neste projeto.
6. **Tags, layers e configurações do projeto** são compartilhadas: evite criar novas;
   se precisar, avise o grupo.
7. Jogo ainda incompleto? Desmarque **Available In Hub** no `.asset`: ele sai da
   maratona e do menu, mas você continua testando dando Play na cena.
8. Mantenha curto: 3 a 8 segundos e uma instrução de 1 ou 2 palavras.

---

## Como o hub funciona (para quem mexe no MainCore)

```
Assets/
├── MainCore/
│   ├── Scenes/MainMenu.unity           menu: Maratona / Escolher minigame / Resultado
│   ├── Resources/
│   │   ├── MinigameCatalog.asset       lista de minigames + regras (vidas, velocidade, tempos)
│   │   └── MinigameRunner.prefab       controla a partida + HUD (transição, instrução, timer)
│   ├── Template/
│   │   ├── MinigameTemplate.unity      cena copiada para cada minigame novo
│   │   └── MinigameScript.cs.txt       script gerado para cada minigame novo
│   ├── Art/                            Circle.png e Square.png para protótipos
│   └── Scripts/
│       ├── Core/   Minigame, MinigameInfo, MinigameCatalog, MinigameRunner, MinigameHUD
│       ├── UI/     MainMenuUI, MinigameCard
│       └── Editor/ assistente de criação, sincronização do catálogo, campo de cena
└── Minigames/
    └── <SeuJogo>/                      um minigame por pasta
```

- **Catálogo automático**: ao apertar Play (e antes de cada build), o editor procura todos
  os `MinigameInfo` do projeto, preenche o `MinigameCatalog` e coloca as cenas no Build
  Profile, com o `MainMenu` em primeiro. Dá para forçar em **FoG > Atualizar catálogo de minigames**.
- **Conflito de merge** no `MinigameCatalog.asset` ou no `ProjectSettings/EditorBuildSettings.asset`?
  Aceite qualquer um dos lados e aperte Play: a lista é refeita do zero.
- **Regras do jogo** ficam no `MinigameCatalog.asset`: vidas, intervalo mínimo entre
  repetições (`Min Games Between Repeats`), nível máximo, rodadas por nível, velocidade
  máxima, tempo das transições e o nível do modo teste (`Test Level`: 0 = sobe a cada
  rodada; 1 a 5 = fixo, útil para ajustar um nível específico).
- **Sorteio da maratona**: entre os minigames que não apareceram nas últimas 3 rodadas,
  sorteia um dos menos jogados até ali. Com menos de 4 minigames disponíveis a regra
  não tem como ser cumprida: o intervalo vira o maior possível e aparece um aviso no Console.
- **Visual do HUD** (tela de transição, "BOA!", barra de tempo) está no prefab
  `MinigameRunner`; o do menu, na cena `MainMenu`. Pode mudar à vontade, só mantenha
  as referências dos componentes preenchidas.
- **Esc** durante uma partida volta para o menu.
