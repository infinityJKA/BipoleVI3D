using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerController))]
public class DungeonInputCheck : MonoBehaviour
{

    private PlayerController controller;
    private DungeonManager dm;


    // public KeyCode forward = KeyCode.W,
    // backward = KeyCode.S,
    // strafeLeft = KeyCode.Q,
    // strafeRight = KeyCode.E,
    // turnLeft = KeyCode.A,
    // turnRight = KeyCode.D,
    // interact = KeyCode.Space,
    // retract = KeyCode.LeftShift;


    private void Start()
    {
        controller = GetComponent<PlayerController>();
        dm = controller.dm;
    }

    private void Update()
    {
        if (dm.sceneMode == SceneMode.Dungeon)
        {

            if (controller.inputState == DungeonInputControlState.FreeMove)
            {
                if (InputManager.instance.moveForward) controller.Walk(0, 1);
                else if (InputManager.instance.moveBackward) controller.Walk(0, -1);
                else if (InputManager.instance.strafeRight) controller.Walk(1, 0);
                else if (InputManager.instance.strafeLeft) controller.Walk(-1, 0);
                else if (InputManager.instance.turnRight) controller.RotateRight();
                else if (InputManager.instance.turnLeft) controller.RotateLeft();
                else if (InputManager.instance.interact) controller.Interact();
                else if (InputManager.instance.options) controller.OpenOptions();
                else if (InputManager.instance.menu) controller.OpenMenu();

                else if (InputManager.instance.debug1) GameManager.gm.Save(1);
                else if (InputManager.instance.debug2) GameManager.gm.Load(1);
            }

            else if (controller.inputState == DungeonInputControlState.Dialogue)
            {
                if (InputManager.instance.interact) controller.ProgressDialogue();
            }

            else if (controller.inputState == DungeonInputControlState.Menu)
            {
                if (InputManager.instance.decline) { controller.DeclineInMenu(); GameManager.gm.audioManager.PlaySfx("beep", 0.5f); }
                if (InputManager.instance.interact) GameManager.gm.audioManager.PlaySfx("beep", 1.3f);
            }

            else if (controller.inputState == DungeonInputControlState.Combat)
            {
                if (InputManager.instance.decline) { controller.DeclineInCombat(); GameManager.gm.audioManager.PlaySfx("beep", 0.5f); }
                if (InputManager.instance.interact) GameManager.gm.audioManager.PlaySfx("beep", 1.3f);
            }

            else if (controller.inputState == DungeonInputControlState.DialogueButtonSelect)
            {
                if (InputManager.instance.decline) { controller.DeclineInCombat(); GameManager.gm.audioManager.PlaySfx("beep", 0.5f); }
                if (InputManager.instance.interact) GameManager.gm.audioManager.PlaySfx("beep", 1.3f);
            }
        }
        else if (dm.sceneMode == SceneMode.Town)
        {
            if (controller.inputState == DungeonInputControlState.FreeMove)
            {
                controller.OverWorldRotate(InputManager.instance.overworldRotation);
                if (InputManager.instance.interact) controller.Interact();
                else if (InputManager.instance.options) controller.OpenOptions();
                else if (InputManager.instance.menu) controller.OpenMenu();
            }
            else if (controller.inputState == DungeonInputControlState.Dialogue)
            {
                if (InputManager.instance.interact) controller.ProgressDialogue();
            }
            else if (controller.inputState == DungeonInputControlState.Menu)
            {
                if (InputManager.instance.decline) { controller.DeclineInMenu(); GameManager.gm.audioManager.PlaySfx("beep", 0.5f); }
                if (InputManager.instance.interact) GameManager.gm.audioManager.PlaySfx("beep", 1.3f);
            }
        }
    }

    void FixedUpdate()
    {
        if (dm.sceneMode == SceneMode.Town)
        {
            if (controller.inputState == DungeonInputControlState.FreeMove)
            {
                controller.OverWorldMove(InputManager.instance.overworldMove);
            }
        }

    }


}



public enum DungeonInputControlState
{
    None,FreeMove,Dialogue,Combat,Menu,DialogueButtonSelect
}