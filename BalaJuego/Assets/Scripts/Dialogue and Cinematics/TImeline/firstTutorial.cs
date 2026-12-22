using UnityEngine;
using UnityEngine.SceneManagement;

namespace tutorial
{
    public class firstTutorial: Tutorial
    {
     [SerializeField]   interactableDetector failDetector;
        [SerializeField] string nextScene;
        protected override void Start()
        {
            machine = new StateMachine();
            startTutorialState start = new startTutorialState(this);
            pulsaETutorialState pressE = new pulsaETutorialState(this);
            clickBalaTutorialState clickBala = new clickBalaTutorialState(this);
            idleTutorialState idle = new idleTutorialState(this);
            DisparaATipoTutorialState dispararTipo = new DisparaATipoTutorialState(this);
            FinTutorial1State fin = new FinTutorial1State(this);
            PlayerInput input = FindAnyObjectByType<PlayerInput>();

            machine.AddTransition(start, pressE, new FuncPredicate(() => true));
            machine.AddTransition(pressE, idle, new FuncPredicate(() => input.StopTimeDown));
            machine.AddTransition(idle, clickBala, new FuncPredicate(() =>grabDetector.reachableObjects.Count > 0));
            machine.AddTransition(clickBala, dispararTipo, new FuncPredicate(() => grabDetector.reachableObjects.Count == 0));
            machine.AddTransition(dispararTipo, pressE, new FuncPredicate(() => failDetector.reachableObjects.Count > 0));

            machine.AddTransition(dispararTipo, fin, new FuncPredicate(() => enemy.GetComponent<TutorialLife>().dead == true));
            machine.AddTransition(fin, idle, new FuncPredicate(() => changeTutWait == true));



        }

        public override void endTutorial() {
            if (string.IsNullOrEmpty(nextScene)) {
                base.endTutorial(); return;
            }
            SceneManager.LoadScene(nextScene);
        }
    }
}
