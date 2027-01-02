using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using System;
using System.Collections;
using System.Collections.Generic;

public class DialogManager : MonoBehaviour
{
	private static DialogManager _instance;
	private bool active = false;
	private bool typing = false;
	private int endFrame = -1;
	private int startFrame = -1;
	private int currentDialogueIndex = 0;
	private TMP_FontAsset defaultFont;

	[SerializeField] private Actor mainCharacter;
	private Dictionary<string, Actor> actorsByName = new Dictionary<string, Actor>();

	[Header("References")]
	public TMP_Text nameText;
    	public TMP_Text dialogueText;
    	public GameObject avatarSprite;
	public Canvas dialogueCanvas;

	[HideInInspector]
	public Dialogue dialogue;

	private void Awake() {

		_instance = this;
		defaultFont = dialogueText.font;
	}

	private void Update() {

		if (!active || Time.frameCount == startFrame) return;

		if (Keyboard.current.xKey.wasPressedThisFrame)
			NextLine();
	}

	public static DialogManager Instance {
		get{
			if (_instance is null)
				Debug.LogError("UI Manager is NULL");

			return _instance;
		}
	}

	private IEnumerator TypeLines(DialogueLine line)
    	{
		typing = true;

		dialogueText.text = line.text;
		dialogueText.maxVisibleCharacters = 0;
		dialogueText.ForceMeshUpdate();

		int total = dialogueText.textInfo.characterCount;

		for (int i = 1; i <= total; i++)
		{
			yield return new WaitForSeconds(line.writing_speed);
			dialogueText.maxVisibleCharacters = i;
		}

		typing = false;
    	}

	public bool IsRunning => active || Time.frameCount == endFrame;

	public void StartDialogue(TextAsset dialogueFile, Actor[] actors) {

		if (IsRunning) return;

		actorsByName.Clear();
		actorsByName[mainCharacter.name] = mainCharacter;

		foreach (Actor actor in actors)
			actorsByName[actor.name] = actor;

		dialogue = JsonUtility.FromJson<Dialogue>(dialogueFile.text);
		dialogueCanvas.gameObject.SetActive(true);
		startFrame = Time.frameCount;
		active = true;
		NextLine();

	}

	public void NextLine() {

		if (typing) {
			StopAllCoroutines();
			dialogueText.maxVisibleCharacters = int.MaxValue;
			typing = false;
			return;
		}

		if (currentDialogueIndex >= dialogue.lines.Length) {
			EndDialogue();
			return;
		}

		DialogueLine line = dialogue.lines[currentDialogueIndex];

		SetUI(line);
		StopAllCoroutines();
		StartCoroutine(TypeLines(line));
		currentDialogueIndex++;
	}

	public void SetUI(DialogueLine line) {
		
		if (!actorsByName.TryGetValue(line.name, out Actor actor)) 
		{
			Debug.LogError($"Actor not found: {line.name}");
			return;
		}

		TMP_FontAsset font = actor.font != null ? actor.font : defaultFont;

		nameText.text = actor.displayName;
		nameText.color = actor.fontColor;
		nameText.font = font;
		dialogueText.color = actor.fontColor;
		dialogueText.font = font;

		if (line.expression >= 0 && line.expression < actor.expressions.Length)
			avatarSprite.GetComponent<Image>().sprite = actor.expressions[line.expression];
	}

	public void EndDialogue() {

		active = false;
		typing = false;
		endFrame = Time.frameCount;
		currentDialogueIndex = 0;
		dialogueCanvas.gameObject.SetActive(false);
	}

}
