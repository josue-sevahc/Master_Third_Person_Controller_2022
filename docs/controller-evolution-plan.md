# Plano vivo — Controlador de terceira pessoa

## Estado

| Ciclo | Situação | Resultado esperado |
| --- | --- | --- |
| Base documental | Parcial — aguarda Unity | documentação pronta; cena de regressão deve ser criada pelo Editor |
| 1. Estabilização | Pronto para validação Unity | contrato de transição endurecido, input estável e testes EditMode criados |
| 2. Descentralização | Primeiro recorte concluído | consultas de solo/inclinação extraídas para serviço sem estado |
| 3. Consolidação | Pendente | input, armas, vida e duplicações revisados |

## Ordem de execução

1. Isolar a cena de regressão e registrar as regras atuais.
2. Corrigir o pipeline de transição, input, inclinação e tempo de física.
3. Cobrir o núcleo por testes EditMode e checklist PlayMode.
4. Extrair, uma por vez, entrada, solo/inclinação, motor, salto/voo e animação.
5. Migrar `PlayerStateMachine` para contexto encapsulado após os serviços estarem estáveis.

## Entrega fechada — 2026-07-27

- `SwitchState` rejeita estado nulo e transição reentrante; os fluxos já
  ajustados encerram o processamento do tick após a troca.
- `InputReader` usa exclusivamente os callbacks gerados e libera o asset de
  input ao desabilitar o componente.
- A consulta de solo/inclinação saiu de `PlayerBaseState` para
  `PlayerGroundProbe`, sem alterar campos serializados de cenas ou prefabs.
- Foram criados testes EditMode para o contrato de `SwitchState`.

Validação ainda pendente: abrir no Unity 2022.3.62f3, executar os testes
EditMode e o checklist PlayMode na cena de regressão após ela ser duplicada
pelo `AssetDatabase`.

Cada correção deve atualizar `correction-log.md` e, quando mudar uma regra,
`transition-matrix.md` e `regression-checklist.md`.
