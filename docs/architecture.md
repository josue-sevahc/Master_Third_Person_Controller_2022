# Arquitetura atual da FSM

## Visão

`PlayerStateMachine` é o contexto Unity da máquina. Ele herda
`StateMachineManager`, que executa um único `BaseState` por vez. Os estados
concretos representam locomoção, combate e deslocamento aéreo.

```text
InputReader -> PlayerStateMachine -> StateMachineManager -> BaseState atual
                                      |                    |
                                      |                    +-> Move/Run/Aim/Jump/Fall/Fly/...
                                      +-> Rigidbody, Animator, Collider, WeaponManager
```

## Fronteiras atuais

| Componente | Responsabilidade atual | Direção de evolução |
| --- | --- | --- |
| `StateMachineManager` | ciclo de vida e troca de estado | manter transição atômica e não reentrante |
| `PlayerStateMachine` | referências Unity, configuração e runtime | reduzir a orquestração e encapsular dados |
| `PlayerBaseState` | regras comuns de input, motor, solo e animação | extrair serviços em pequenas entregas |
| Estados concretos | condições e efeitos por modo | decidir intenção e transição, sem cálculos compartilhados complexos |
| `InputReader` | adaptação do Input System | registrar callbacks uma vez e expor estado coerente |

## Invariantes

1. Apenas uma transição é aceita por tick.
2. Após uma transição, o estado anterior não continua sua lógica.
3. Efeitos físicos usam o intervalo de física.
4. `Assets/Scenes/UpgradeSystem.unity` é o baseline manual de regressão; a
   cena original `Weapons 1` permanece intacta.
