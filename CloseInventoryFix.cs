using Modding;
using UnityEngine;

namespace InventoryRecovery
{
    public sealed class CloseInventoryFix : Mod, ITogglableMod
    {
        private GameObject host;
        public override string GetVersion() { return "1.0.0"; }

        public override void Initialize()
        {
            host = new GameObject("Inventory close recovery");
            Object.DontDestroyOnLoad(host);
            host.AddComponent<CloseRecovery>();
        }

        public void Unload()
        {
            if (host) Object.Destroy(host);
        }
    }

    public sealed class CloseRecovery : MonoBehaviour
    {
        private float start = -1;
        private bool used;

        private void Update()
        {
            var gm = GameManager.instance;
            var pad = InControl.InputManager.ActiveDevice;
            bool held = Input.GetKey(KeyCode.F9) || (pad != null && pad.Action2.IsPressed);
            if (!held) used = false;
            if (!held || used || !Application.isFocused || !gm || !gm.inventoryFSM ||
                gm.IsInSceneTransition || gm.gameState != GlobalEnums.GameState.PLAYING ||
                gm.inventoryFSM.ActiveStateName != "Opened")
            {
                start = -1;
                return;
            }
            if (start < 0) start = Time.unscaledTime;
            if (Time.unscaledTime - start < 1.2f) return;
            used = true;
            var inv = gm.inventoryFSM;
            var gate = inv.FsmVariables.FindFsmBool("Do Not Close");
            Debug.Log("[CloseInventoryFix] long press, locked=" + (gate != null && gate.Value));
            if (gate != null) gate.Value = false;
            inv.SendEvent("CLOSE");
        }
    }
}
