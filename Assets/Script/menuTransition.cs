using System;
using System.Collections;
using UnityEngine;

public class menuTransition : MonoBehaviour
{
    private Animator transition;
    private static GameObject currentActiveMenu;
    
    private static readonly int INcode = Animator.StringToHash("in");

    private void Start()
    {
        currentActiveMenu = GameObject.Find("=====OVERVIEW====="); // Always active on boot
        transition = GameObject.Find("subTransition").GetComponent<Animator>();
    }

    public void CHANGE_MENU(GameObject MENU_CAPSULE)
    {
        StartCoroutine(enumerator());
        return;

        IEnumerator enumerator() {
            transition.SetTrigger(INcode);
            yield return new WaitForSeconds(0.2f);
            
            var _setter = currentActiveMenu.GetComponent<CanvasGroup>();
            _setter.alpha = 0; _setter.interactable = false; _setter.blocksRaycasts = false;
            
            currentActiveMenu = MENU_CAPSULE;
            _setter = currentActiveMenu.GetComponent<CanvasGroup>();
            _setter.alpha = 1; _setter.interactable = true; _setter.blocksRaycasts = true;

            foreach (var _x in MENU_CAPSULE.GetComponents<MonoBehaviour>()) {
                _x.enabled = false; _x.enabled = true; // rerun all attached OnEnable commands
            }
        }
    }
}
