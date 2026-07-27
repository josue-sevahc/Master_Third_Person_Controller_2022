# Checklist de regressão — FSM

Cena: `Assets/Scenes/UpgradeSystem.unity`

- [x] Abrir a cena sem erros de referência no Console.
- [x] Mover e parar sem aceleração duplicada.
- [x] Correr, soltar corrida e parar.
- [ ] Mirar e disparar (Não está funcionando - identificar motivo); retornar à locomoção.
- [ ] Pular parado (funcionando muito bem) e em movimento (Gera um impulso estranhoe muito forte para o sentido do movimento); cair e pousar (Funcionando).
- [ ] Executar escape com a combinação configurada. (Não consegui aplicar - avaliar combinação e especificar aqui para teste)
- [ ] Em salto, manter e soltar o comando nos limites do temporizador; ao
  mudar para Fall ou Move, confirmar que não há impulso adicional no tick.
- [ ] Em escape, soltar o botão secundário e deixar o temporizador expirar;
  confirmar que ocorre uma única transição para Move ou Fall, respectivamente.
- [x] Iniciar voo, impulsionar e pousar (Funcionando). (Corrigir tranisções ao parar movimento - permanecem as mesmas)
- [x] Percorrer inclinações suave, média e íngreme sem transições duplicadas. (Ao parar em inclinações mais ingimes, escorrega para baixo)
- [ ] Desabilitar/habilitar o objeto do player e confirmar que o input continua ativo uma única vez.
- [ ] Durante uma transição (por exemplo, sair de Move ao pular), confirmar no
  Console que não há segunda transição no mesmo tick.
- [ ] Cair com coyote time ativo: testar, separadamente, salto, voo e mira;
  confirmar que somente a transição de maior prioridade ocorre.
- [ ] Ao pular subindo ladeira animação fica travada em multiplus kicks e desliza até sair da inclinação.
- [ ] Botão de mira "botão direito do mouse" se pressionado antes e durante pulo trava animação de pulo (Personagem entra em flutuação deslizando com animação de pulo travada).
- [ ] Animaçao de caminhada está lenta e gera movimento quase em camera lenta (Ajustar velocidade e movimento para manter sincronia atual)
- [ ] Repetir locomoção, mira e salto com diferentes taxas de renderização; a
  rotação, suavização e deslocamento físico devem manter a mesma resposta.
