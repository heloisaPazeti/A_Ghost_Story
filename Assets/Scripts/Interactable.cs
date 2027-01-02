using UnityEngine;
using UnityEngine.InputSystem;

public abstract class Interactable : MonoBehaviour
{
	private bool _playerIsTouching = false;


	void Update() {

		if (_playerIsTouching && !DialogManager.Instance.IsRunning && Keyboard.current.xKey.wasPressedThisFrame) {
			React();
		}

	}

    void OnCollisionEnter2D(Collision2D col) {

        if (col.gameObject.CompareTag("Player")) {
		UIManager.Instance.InteractionTip(true);
		_playerIsTouching = true;
        }
    }

    void OnCollisionExit2D(Collision2D col) {

	    _playerIsTouching = false;
	UIManager.Instance.InteractionTip(false);
    }

    protected abstract void React();
}
