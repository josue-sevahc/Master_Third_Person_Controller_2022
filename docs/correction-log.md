# Registro de correções

| Data | Área | Correção | Impacto | Validação |
| --- | --- | --- | --- | --- |
| 2026-07-27 | FSM | Removida duplicação de `PlayerMove` em Move/Run | movimento aplicado uma vez por tick | inspeção de código |
| 2026-07-27 | FSM | `SwitchState` passou a rejeitar nulo e reentrada | troca de estado atômica | inspeção de código |
| 2026-07-27 | Física | `FixedUpdate` usa `Time.fixedDeltaTime` | passo físico coerente | inspeção de código |
| 2026-07-27 | Ciclo 1 | Corrigidos input, inclinação e transições prioritárias | em execução | EditMode estático; PlayMode pendente |
| 2026-07-27 | Input | callbacks centralizados em `SetCallbacks` e ciclo de vida simétrico | elimina inscrições duplicadas/lambdas por scroll | testes PlayMode pendentes |
| 2026-07-27 | Movimento | `GetMoveInput` usa `MoveInput`; sonda de inclinação calcula a normal atual | direção e inclinação coerentes | inspeção + PlayMode pendente |
| 2026-07-27 | Arquitetura | extraído `PlayerGroundProbe` | primeira redução de responsabilidade em `PlayerBaseState` | compilação pendente |
| 2026-07-27 | Testes | adicionados testes EditMode para estado nulo e reentrada em `SwitchState` | contrato de transição passa a ser verificável automaticamente | execução no Unity pendente |
| 2026-07-27 | Queda | priorizadas transições de coyote jump, voo, mira e pouso; cada uma encerra o tick | elimina avaliação do estado anterior após a troca | inspeção estática; PlayMode pendente |
| 2026-07-27 | Regressão | `UpgradeSystem.unity` definido como baseline único de alteração e teste; ADR-001 substituída por ADR-002 | evita cópias de cena e restringe o escopo de mudanças | arquivo e `.meta` confirmados; abertura no Unity validada |
| 2026-07-27 | Validação | EditMode e PlayMode iniciais em `UpgradeSystem.unity` confirmados pelo responsável do projeto | baseline disponível para o próximo recorte | confirmação manual |
| 2026-07-27 | Salto/Escape | cálculo de impulso não chama mais `SwitchState`; `UpdatePhysics` aplica `Fall`/`Move` e retorna | impede força e lógica remanescentes do estado anterior no mesmo tick | inspeção estática; regressão dirigida pendente |
| 2026-07-27 | Física | interpolações ativas de rotação, animação e força em `PlayerBaseState` passaram a usar `fixedDeltaTime` | movimento físico deixa de depender do frame de renderização | inspeção estática; regressão dirigida pendente |
| 2026-07-27 | Diagnóstico de mira | `UpgradeSystem` não contém `WeaponManager`; `_isEquipped` e seleção de arma iniciam falsos, bloqueando `SetAimState` antes de `AimState`/`PlayerFiring` | mira e disparo indisponíveis por configuração, não por binding de mouse | inspeção de cena, input e fluxo de combate |
