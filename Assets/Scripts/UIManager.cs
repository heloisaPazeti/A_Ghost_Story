using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
	[Header("References")]
	public Canvas interactionTipCanva;

	private static UIManager _instance;	

	public static UIManager Instance{
		get{
			if (_instance is null)
				Debug.LogError("UI Manager is NULL");

			return _instance;
		}
	}

	private void Awake(){
		_instance = this;
	}

	public void InteractionTip(bool showTip) {

		interactionTipCanva.gameObject.SetActive(showTip);
	}

}
