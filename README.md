# Hunger Snakes — protótipo Unity 2D mobile

Infinite runner top-down em C# para Unity. A cobra corre por uma estrada com **3 faixas**, persegue ratos e desvia de carros parados e latas de lixo derrubadas. O projeto funciona em retrato no celular, com toque, swipe, HUD responsivo e área segura.

## Como abrir

Use exatamente **Unity 2023.2.19f1**, abra esta pasta como projeto, abra `Assets/Scenes/Main.unity` e pressione **Play**. Os assets básicos e os efeitos sonoros são gerados em runtime, sem dependências externas.

O projeto inclui `Packages/manifest.json` com o pacote oficial **UGUI 1.0.0**, necessário para `UnityEngine.UI`, `Text`, `Button`, `Canvas` e `CanvasScaler`. Se a Unity mostrar erros de `UnityEngine.UI`, feche o projeto, confirme que a pasta `Packages` foi extraída junto com o restante do projeto e abra novamente para o Package Manager resolver as dependências.

## Controles

| Plataforma | Ação | Controle |
| --- | --- | --- |
| Celular | Trocar de faixa | Swipe para esquerda/direita ou toque na metade esquerda/direita |
| Celular | Menu e reinício | Botões da tela ou toque após o fim de jogo |
| Teclado | Trocar de faixa | `A` / `D` ou `←` / `→` |
| Teclado | Iniciar | `Enter` |
| Teclado | Reiniciar | `R` |

## Upgrades implementados

O projeto agora possui menu inicial com botão de jogar, ranking local persistente com os três melhores resultados e tela de game over com novo recorde. Há três variantes de rato: comum, rápido e dourado; o dourado vale três ratos e o rápido vale dois.

O jogo agora possui fome que diminui com o tempo e é recuperada ao comer ratos; ficar sem fome encerra a partida. A pontuação usa os ratos e a distância (`pontos dos ratos + distância x ratos x 100`). Para dificultar a progressão, somente 5% da pontuação é convertido em moedas persistentes para comprar skins verdes, azuis e laranjas. Há quatro power-ups: escudo, ímã, bônus e velocidade. Os ratos são cinza com nariz rosa, têm movimento autônomo simples, escolhem lanes e evitam obstáculos próximos. A estrada recicla segmentos continuamente e mantém uma reserva à frente da câmera, funcionando como infinite runner até o game over. O cenário inclui casas, prédios distantes e grelhas de esgoto nas laterais. A cobra tem animação de ingestão, tontura na colisão, abalo e retorno da câmera, poeira, escamas, barriga, bochechas, olhos, língua bifurcada e escudo visual. Cada rato coletado adiciona uma parte à cauda visual; esses segmentos não têm `Collider` nem participam da hitbox. Os carros, latas, ratos e power-ups receberam camadas extras de detalhes procedurais em estilo pixel art, usando sprites 16x16 com filtro Point, sombras, bordas e cantos recortados em degraus de pixels. O título visível do jogo é `HUNGER SNAKES`, conforme o documento de design. Os sons de coleta, power-up, impacto, menu e recorde são gerados em runtime.

## Compatibilidade mobile

O jogo força orientação **retrato**, roda a 60 FPS, mantém a tela acesa e ajusta a câmera ortográfica para sempre exibir as três faixas em diferentes proporções de tela. O HUD usa `SafeAreaFitter` para evitar notch, câmera frontal e barras de navegação. O `CanvasScaler` usa resolução de referência 1080x1920.

O arquivo `Assets/Editor/MobileBuildSetup.cs` oferece `Hunger Snakes > Configurar Build Mobile` e `Hunger Snakes > Gerar APK Android`. Para Android, instale o módulo **Android Build Support** no Unity Hub. Para iOS, selecione iOS em Build Settings, gere o projeto Xcode e faça a assinatura no Xcode. O bundle ID padrão é `com.manus.snakeratrun`.

O projeto usa a API clássica de `Input` do Unity. Em **Project Settings > Player > Active Input Handling**, mantenha **Input Manager (Old)** ou **Both**.

## Estrutura principal

| Arquivo | Responsabilidade |
| --- | --- |
| `Assets/Scripts/GameBootstrap.cs` | Cria e conecta todos os sistemas |
| `Assets/Scripts/GameManager.cs` | Menu, partida, pontuação, power-ups e ranking |
| `Assets/Scripts/RoadSpawner.cs` | Estrada infinita, variantes de ratos, props e power-ups |
| `Assets/Scripts/SnakeController.cs` | Movimento e controle da cobra |
| `Assets/Scripts/SnakeAnimator.cs` | Animação, poeira e escudo visual |
| `Assets/Scripts/AudioManager.cs` | Efeitos sonoros procedurais |
| `Assets/Scripts/RankingLocal.cs` | Ranking persistente via PlayerPrefs |
| `Assets/Scripts/PowerUp.cs` | Coleta e comportamento dos power-ups |
| `Assets/Scripts/VarianteRato.cs` | Dados das variantes de rato |
| `Assets/Scripts/ArteProcedural.cs` | Detalhes adicionais de carros e latas |

Os nomes próprios de variáveis, campos e métodos estão em português sempre que isso não conflita com nomes obrigatórios da API da Unity, como `Awake`, `Update`, `Transform.position`, `Screen.safeArea` e `BuildPlayerOptions.options`.

## Assets já montados na Main.unity

Ao abrir `Assets/Scenes/Main.unity` na Unity, o componente `CenaAssetPreview` mostra somente o chão inicial com estrada, calçadas e faixas. Ao pressionar **JOGAR**, esse chão é ocultado, o menu desaparece e `RoadSpawner.IniciarCicloInfinito()` cria a estrada contínua, obstáculos, ratos e power-ups do ciclo infinito. As duas linhas amarelas são desenhadas como faixas contínuas independentes dos segmentos, evitando buracos. A distância e a pontuação ficam no canto superior esquerdo. Assets antigos do preview são desativados automaticamente.
