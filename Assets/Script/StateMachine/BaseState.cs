using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MasterController
{
    public abstract class BaseState
    {
        // Garante os 3 métodos base para todos os States
        //---------------------------------------------------------------------------------------------------------------

        // Entrada do estado
        public abstract void EnterState();

        // E então nossa própria máquina de estado (Pode pegar Time.deltaTime Delta do Unity e passá-lo para esse método.)
        public abstract void UpdateLogic(float deltaTime);
        
        // E então nossa própria máquina de estado (Pode pegar Time.deltaTime Delta do Unity e passá-lo para esse método.)
        public abstract void UpdatePhysics(float deltaTime);

        // Saída do estado
        public abstract void ExitState();
    }
}
