using MasterController;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MasterController.Tests
{
    public class StateMachineManagerTests
    {
        private GameObject gameObject;
        private TestStateMachine machine;

        [SetUp]
        public void SetUp()
        {
            gameObject = new GameObject("StateMachineManagerTests");
            machine = gameObject.AddComponent<TestStateMachine>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(gameObject);
        }

        [Test]
        public void SwitchState_EntersTheRequestedState()
        {
            var next = new TrackingState();

            machine.SwitchState(next);

            Assert.That(machine.CurrentState, Is.SameAs(next));
            Assert.That(next.EnterCount, Is.EqualTo(1));
            Assert.That(next.ExitCount, Is.EqualTo(0));
        }

        [Test]
        public void SwitchState_IgnoresAReentrantTransitionFromExit()
        {
            var deferred = new TrackingState();
            var current = new TrackingState { OnExit = () => machine.SwitchState(deferred) };
            var requested = new TrackingState();
            machine.SwitchState(current);

            LogAssert.Expect(LogType.Warning, "Ignoring a re-entrant state transition.");
            machine.SwitchState(requested);

            Assert.That(current.ExitCount, Is.EqualTo(1));
            Assert.That(requested.EnterCount, Is.EqualTo(1));
            Assert.That(deferred.EnterCount, Is.EqualTo(0));
            Assert.That(machine.CurrentState, Is.SameAs(requested));
        }

        [Test]
        public void SwitchState_RejectsNullWithoutLeavingTheCurrentState()
        {
            var current = new TrackingState();
            machine.SwitchState(current);

            LogAssert.Expect(LogType.Error, "Cannot switch to a null state.");
            machine.SwitchState(null);

            Assert.That(current.ExitCount, Is.EqualTo(0));
            Assert.That(machine.CurrentState, Is.SameAs(current));
        }

        private sealed class TestStateMachine : StateMachineManager
        {
            public BaseState CurrentState => currentState;
        }

        private sealed class TrackingState : BaseState
        {
            public int EnterCount { get; private set; }
            public int ExitCount { get; private set; }
            public System.Action OnExit { get; set; }

            public override void EnterState() => EnterCount++;
            public override void UpdateLogic(float deltaTime) { }
            public override void UpdatePhysics(float deltaTime) { }

            public override void ExitState()
            {
                ExitCount++;
                OnExit?.Invoke();
            }
        }
    }
}
