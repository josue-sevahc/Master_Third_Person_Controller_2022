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

A referência manual deste ciclo é `Assets/Scenes/Tests/Weapons 1 - FSM Regression.unity`.
A cena original `Assets/Scenes/Weapons 1.unity` não deve ser modificada por esta iniciativa.
A cena padrão para as mudanças que se tornarem necessárias para essa iniciativa assim como seus testes é `Assets/Scenes/UpgradeSystem.unity`.
