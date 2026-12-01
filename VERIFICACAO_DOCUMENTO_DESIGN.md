# Verificação do documento de design — Hunger Snakes

Documento analisado: `Documentodedesign.pdf`  
Projeto analisado: `Hunger Snakes`, Unity `2023.2.19f1`

## Resumo

O projeto implementa o núcleo do documento: jogo mobile para um jogador, infinite runner 2D top-down, cobra controlada lateralmente, três lanes, coleta de ratos, obstáculos, dificuldade crescente, pontuação local, controles por swipe e fluxo de partida.

Também foram implementados os itens que estavam ausentes ou parciais: fome/tempo de vida, pontuação por distância e ratos, power-up de velocidade, IA simples dos ratos, cenário suburbano com casas/prédios/esgotos, skins compráveis com moedas persistentes, animação de engolir, crescimento visual da cobra e efeitos de tontura/impacto.

## Matriz de conformidade

| Requisito do documento | Status | Evidência |
|---|---|---|
| Nome `Hunger Snakes` | Conforme | Título da UI, `PlayerSettings.productName`, documentação e ferramentas do editor usam Hunger Snakes. |
| Plataforma celular | Conforme | `MobileBuildSetup.cs` configura orientação retrato, Android/iOS, resolução mobile e APK Hunger Snakes. |
| Um jogador | Conforme | Não há multiplayer nem sistema de rede. |
| Gênero Infinite Run | Conforme | `RoadSpawner` recicla segmentos e garante estrada à frente da câmera. |
| Cobra controlada para esquerda/direita | Conforme | `SnakeController` usa três lanes, teclado e `MobileInput`. |
| Comer ratos e desviar de obstáculos | Conforme | `RatPickup`, `Obstacle` e `GameManager` implementam o fluxo. |
| Fome/tempo de vida | Conforme | A fome começa em 100, diminui com o tempo, é recuperada ao comer ratos e causa game over em zero. |
| Dificuldade aumenta com o tempo | Conforme | A velocidade da estrada cresce conforme a distância; o power-up Velocidade acelera a rolagem. |
| Persistência geral | Conforme | Ranking e moedas/skins usam `PlayerPrefs`; o ranking antigo é migrado para a chave Hunger Snakes. |
| Cenário suburbano e esgotos | Conforme | `RoadSpawner` cria casas, prédios distantes, grelhas de esgoto e calçadas laterais. |
| Cobra com escamas | Conforme | A cobra possui escamas, barriga, bochechas, sombra e língua bifurcada em runtime. |
| Padrão/skin modificável | Conforme | `SkinManager` oferece skins verde, azul e laranja, com custos e seleção persistente. |
| Ratos cinza com nariz rosa | Conforme | A variante comum usa cinza e focinho rosa; variantes rápida e dourada também existem. |
| Casas e prédios ao redor | Conforme | Criados proceduralmente nos lados da estrada. |
| Lixeiros e carros como obstáculos | Conforme | Carros parados e latas derrubadas são criados em lanes diferentes dos ratos. |
| Power-up de velocidade | Conforme | `TipoPowerUp.Velocidade` usa multiplicador 1.65 na rolagem e na distância. |
| Rato engolido | Conforme | `RatPickup.Engolir()` move o rato até a cobra, reduz sua escala e chama a animação de ingestão. |
| Cobra cresce ao comer | Conforme | Cada coleta adiciona parte visual à cauda; a cauda não possui hitbox. |
| Colisão com obstáculo encerra o jogo | Conforme | `Obstacle` chama `GameManager.AtingirObstaculo()`; o escudo absorve uma colisão. |
| Cobra tonta e câmera retorna | Conforme | `SnakeAnimator.AnimarTontura()` e `MobileSupport.AnimarImpacto()` executam os efeitos. |
| IA dos ratos | Conforme | Os ratos alternam lanes e bloqueiam alvos que cruzam o corredor vertical de obstáculos. |
| Pontuação por ratos e distância | Conforme | A pontuação total considera pontos dos ratos, multiplicador de bônus e distância física percorrida. |
| Compra de skins com moedas | Conforme | Moedas são persistentes e podem ser usadas no painel de skins. |
| Controle por arrastar | Conforme | `MobileInput` aceita swipe esquerda/direita e toque nas metades da tela. |

## Validação final

- Compatibilidade declarada: Unity `2023.2.19f1`.
- Arquivos C# revisados e chaves balanceadas.
- Referências entre enums, métodos e componentes verificadas.
- ZIP final testado com `unzip -t` sem erros de integridade.
- A validação foi estática; não foi possível executar Play Mode neste ambiente sem o Unity Editor instalado.
