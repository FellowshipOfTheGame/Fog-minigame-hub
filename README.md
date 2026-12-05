# Fog-minigame-hub
Hub de minigames do FoG!

Coleção de microgames no estilo WarioWare: cada membro do grupo faz o seu minigame
(poucos segundos, uma ordem curta tipo **"Desvie!"**) e o hub junta todos.

- **Maratona**: o jogador escolhe quantos minigames quer jogar. Eles são sorteados,
  ficam mais rápidos a cada 3 rodadas e o jogador tem 4 vidas.
- **Escolher minigame**: joga um minigame específico, repetindo e acelerando até
  acabarem as vidas (o recorde fica salvo).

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
4. Aperte **Play na sua cena** para testar: o jogo roda em *modo teste*, repetindo
   e acelerando sozinho. Não precisa passar pelo menu.
5. Pronto: ao dar Play no `MainMenu`, seu jogo já aparece na maratona e na seleção.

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
        protected override void OnMinigameStart()
        {
            // O jogo começou (a instrução acabou de sumir).
            // Use Level (1, 2, 3...) para deixar mais difícil.
        }

        void Update()
        {
            if (!IsPlaying) return;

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
| `Level` | 1, 2, 3... Sobe durante a partida. Use para aumentar a dificuldade. |
| `Speed` | Velocidade atual (o hub já aplica em `Time.timeScale`). |
| `TimeLeft` / `TimeLimit` | Tempo restante / total, em segundos. |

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
timers que o seu jogo acelera junto. O `Awake`/`Start` dos seus scripts rodam
normalmente quando a cena carrega (antes do `OnMinigameStart`).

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
- **Regras do jogo** (vidas, quantas rodadas até acelerar, velocidade máxima, tempo das
  transições, nível inicial do modo teste) ficam no `MinigameCatalog.asset`.
- **Visual do HUD** (tela de transição, "BOA!", barra de tempo) está no prefab
  `MinigameRunner`; o do menu, na cena `MainMenu`. Pode mudar à vontade, só mantenha
  as referências dos componentes preenchidas.
- **Esc** durante uma partida volta para o menu.
