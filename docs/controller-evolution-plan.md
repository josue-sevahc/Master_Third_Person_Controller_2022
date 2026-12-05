# Plano vivo — Controlador de terceira pessoa

## Estado

| Ciclo | Situação | Resultado esperado |
| --- | --- | --- |
| Base documental | Concluído | documentação e baseline manual em `UpgradeSystem.unity` definidos |
| 1. Estabilização | Em execução | validação manual inicial confirmada; contratos de salto e escape endurecidos |
| 2. Descentralização | Primeiro recorte concluído | consultas de solo/inclinação extraídas para serviço sem estado |
| 3. Consolidação | Pendente | input, armas, vida e duplicações revisados |

## Ordem de execução

1. Usar `UpgradeSystem.unity` como baseline de regressão e registrar as regras atuais.
2. Corrigir o pipeline de transição, input, inclinação e tempo de física.
3. Cobrir o núcleo por testes EditMode e checklist PlayMode.
4. Extrair, uma por vez, entrada, solo/inclinação, motor, salto/voo e animação.
5. Migrar `PlayerStateMachine` para contexto encapsulado após os serviços estarem estáveis.

## Entregas fechadas — 2026-07-27

- `SwitchState` rejeita estado nulo e transição reentrante; os fluxos já
  ajustados encerram o processamento do tick após a troca.
- `InputReader` usa exclusivamente os callbacks gerados e libera o asset de
  input ao desabilitar o componente.
- A consulta de solo/inclinação saiu de `PlayerBaseState` para
  `PlayerGroundProbe`, sem alterar campos serializados de cenas ou prefabs.
- Foram criados testes EditMode para o contrato de `SwitchState`.
- `JumpState` e `EscapeState` separam cálculo de impulso da decisão de troca;
  toda transição efetivada em `UpdatePhysics` retorna no mesmo tick.
- As rotinas físicas ativas de rotação, suavização e mira em
  `PlayerBaseState` usam `Time.fixedDeltaTime`; o contador experimental sem
  chamadas permanece fora deste recorte.

## Diagnóstico pendente de correção — mira/disparo

Em `UpgradeSystem.unity`, o jogador não possui `WeaponManager`, enquanto o
fluxo de combate exige esse componente, um `weaponHolder` e uma arma marcada
como selecionável. Como `_isEquipped` inicia falso, `SetAimState` bloqueia
entrada em `AimState`. Os bindings e callbacks de `Mouse1`/`Mouse2` existem;
o defeito é de configuração e ciclo de equipamento, não de leitura do input.

Próxima correção possível (requer aprovação): restaurar de forma explícita a
configuração mínima de armas no baseline e sincronizar o estado de
equipamento sem depender de um valor serializado duplicado.

Validação manual inicial de EditMode e PlayMode em `UpgradeSystem.unity` foi
confirmada. O checklist deve ser repetido para as regras de salto, escape e
consistência de movimento desta entrega antes de avançar o ciclo.

Cada correção deve atualizar `correction-log.md` e, quando mudar uma regra,
`transition-matrix.md` e `regression-checklist.md`.
