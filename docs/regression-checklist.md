# Checklist de regressão — FSM

Cena: `Assets/Scenes/Tests/Weapons 1 - FSM Regression.unity`

- [ ] Abrir a cena sem erros de referência no Console.
- [ ] Mover e parar sem aceleração duplicada.
- [ ] Correr, soltar corrida e parar.
- [ ] Mirar e disparar; retornar à locomoção.
- [ ] Pular parado e em movimento; cair e pousar.
- [ ] Executar escape com a combinação configurada.
- [ ] Iniciar voo, impulsionar e pousar.
- [ ] Percorrer inclinações suave, média e íngreme sem transições duplicadas.
- [ ] Desabilitar/habilitar o objeto do player e confirmar que o input continua ativo uma única vez.
- [ ] Durante uma transição (por exemplo, sair de Move ao pular), confirmar no
  Console que não há segunda transição no mesmo tick.
- [ ] Cair com coyote time ativo: testar, separadamente, salto, voo e mira;
  confirmar que somente a transição de maior prioridade ocorre.
