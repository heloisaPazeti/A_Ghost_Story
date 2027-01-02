using UnityEngine;
using TMPro;

[CreateAssetMenu(fileName = "Actor", menuName = "Scriptable Objects/Actor")]
public class Actor : ScriptableObject
{
	public string displayName;
	public Color fontColor;
	public TMP_FontAsset font;
	public Sprite[] expressions;
    
}
