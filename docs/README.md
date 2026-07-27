# Documentação do controlador

Esta pasta contém a documentação versionada do controlador de terceira pessoa.
Os documentos que descrevem decisões e correções ficam aqui para revisão no Git.

## Índice

- [Arquitetura da FSM](architecture.md)
- [Plano vivo](controller-evolution-plan.md)
- [Matriz de transições](transition-matrix.md)
- [Registro de correções](correction-log.md)
- [Checklist de regressão](regression-checklist.md)
- [ADRs](adr/)

## Cena de regressão

A referência manual deste ciclo, e a única cena autorizada para alterações e
testes desta iniciativa, é `Assets/Scenes/UpgradeSystem.unity`.

A decisão anterior sobre uma cópia de `Weapons 1` foi substituída pela
[ADR-002](adr/ADR-002-upgrade-system-regression-baseline.md). Não alterar
`Assets/Scenes/Weapons 1.unity` no escopo deste trabalho.
