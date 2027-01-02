using System;

[Serializable]
public class Dialogue {

	public DialogueLine[] lines;
}

[Serializable]
public class DialogueLine {

	public string name;
	public int expression;
	public float writing_speed;
	public string text;
}
