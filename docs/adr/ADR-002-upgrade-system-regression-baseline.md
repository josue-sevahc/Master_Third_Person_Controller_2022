# ADR-002 — UpgradeSystem como baseline de regressão

**Status:** Aceita em 2026-07-27  
**Substitui:** ADR-001

## Decisão

`Assets/Scenes/UpgradeSystem.unity` é a cena padrão para alterações e testes
manuais desta iniciativa de estabilização da FSM.

## Contexto

A estratégia anterior previa criar, pelo Unity Editor, uma cópia de
`Weapons 1.unity`. A definição posterior do projeto estabeleceu
`UpgradeSystem.unity` como a referência adequada e ela já existe com um
arquivo `.meta` próprio.

## Consequências

- Nenhuma cena é duplicada por scripts ou pelo sistema de arquivos nesta etapa.
- `Weapons 1.unity` continua fora do escopo de alteração.
- O checklist PlayMode deve ser executado em `UpgradeSystem.unity`.
- A cena não será incluída no Build Settings apenas por esta decisão.
