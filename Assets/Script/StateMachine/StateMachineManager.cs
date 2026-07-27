using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MasterController
{
    public abstract class StateMachineManager : MonoBehaviour
    {
        // Primeiro Passo Aula -
        // 1- Definir escopo da Classe como abstract (Manter MonoBehaviour - Hibrido)
        // 2- Chamar UpdateState no met�do update para ser chamado Frame a Frame
        //---------------------------------------------------------------------------------------------------------------

        // variavel do tipo (State) currentState armazena Estado Atual
        protected BaseState currentState;
        private bool isTransitioning;

        public void SwitchState(BaseState newState)
        {
            // Segundo Passo Aula -
            // 1- Se StateAtual for valida Chama m�todo ExitState();
            // 2- Atribui Novo State a State Atual
            // 3- Se estado atual n�o for nulo Entra no novo estado.
            //---------------------------------------------------------------------------------------------------------------

            if (newState == null)
            {
                Debug.LogError("Cannot switch to a null state.", this);
                return;
            }

            if (isTransitioning)
            {
                Debug.LogWarning("Ignoring a re-entrant state transition.", this);
                return;
            }

            isTransitioning = true;
            try
            {
                currentState?.ExitState();
                currentState = newState;
                currentState.EnterState();
            }
            finally
            {
                isTransitioning = false;
            }
        }

        // Update is called once per frame
        void Update()
        {
            // Se estado atual n�o � nulo = M�todo UpdateState(passa valor de Time.deltaTime)
            // Para suavizar anima��es de todos os estados chamados que entrarem no M�todo UpdateState
            currentState?.UpdateLogic(Time.deltaTime);
        }

        private void FixedUpdate()
        {
            currentState?.UpdatePhysics(Time.fixedDeltaTime);
        }
    }
}
