using UnityEngine;

public class DialogTrigger : Interactable
{
	[SerializeField] TextAsset dialogueFile;	
	[SerializeField] private Actor[] actors;

    protected override void React() {
        
	    DialogManager.Instance.StartDialogue(dialogueFile, actors);

    }
}
