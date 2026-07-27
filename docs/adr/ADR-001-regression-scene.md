# ADR-001 — Cena isolada de regressão

## Decisão

Usar uma cópia de `Weapons 1.unity` como cena exclusiva de regressão da FSM.

## Consequências

- Alterações de teste não afetam a cena de demonstração original.
- A cópia deve ser criada pelo Unity AssetDatabase para receber GUID próprio.
- A cena não entra no Build Settings nesta fase.
