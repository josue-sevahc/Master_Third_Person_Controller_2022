# Matriz de transições

| Origem | Destino | Gatilho | Prioridade |
| --- | --- | --- | --- |
| Move | Aim | mira/disparo com arma equipada | 1 |
| Move | Run | movimento com corrida/ação 1 | 2 |
| Move | Fall | sem solo | 3 |
| Run | Aim | mira/disparo | 1 |
| Run | Move | corrida solta ou movimento interrompido | 2 |
| Run | Fall | sem solo | 3 |
| Run | Escape | mira + salto no solo | 4 |
| Run | Jump | salto no solo | 5 |
| Aim | Move | sem mira e sem disparo | 1 |
| Aim | Fall | sem solo | 2 |
| Aim | Jump/Escape | salto no solo | 3 |
| Jump | Fall | tempo de salto esgotado ou queda após soltar salto | 1 |
| Jump | Move | salto encerrado no solo | 2 |
| Escape | Fall | tempo de escape esgotado | 1 |
| Escape | Move | botão secundário solto ou escape encerrado no solo | 2 |
| Fall | Jump | coyote time ativo + salto | 1 |
| Fall | Fly | salto + mira secundária | 2 |
| Fall | Aim | mira ativa ao tocar o solo | 3 |
| Fall | Move | pouso sem mira ou queda concluída | 4 |

## Regra de execução

Uma condição vencedora chama `SwitchState` e retorna imediatamente. Métodos
compartilhados de solo/inclinação não podem disparar transições; eles apenas
atualizam dados físicos que o estado atual avalia.

`SwitchState` também rejeita destino nulo e ignora chamadas feitas durante
`ExitState`/`EnterState`; a troca em curso é a única válida naquele instante.

O cálculo de força de `Jump` e `Escape` não pode chamar `SwitchState`. Ele
informa o destino ao `UpdatePhysics`, que executa a transição vencedora e
retorna antes de aplicar qualquer nova força.
