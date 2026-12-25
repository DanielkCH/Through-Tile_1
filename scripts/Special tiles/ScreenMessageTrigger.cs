using UnityEngine.UI;
using UnityEngine;

public class ScreenMessageTrigger : SpecialTileBehavior
{
    public ScreenMessageDatabase _messagesObject;
    public Text MessageObjetToInstantiate { get { return _messagesObject.MessageObject.GetComponent<Text>(); } }

    private static Transform Canvas { get { return FindAnyObjectByType<Canvas>().transform; } }

    [SerializeField] private int Number;
    public override void ApplyEffect(GameObject player)
    {
        GameObject MessageObject = Instantiate(MessageObjetToInstantiate.gameObject, Canvas.position, Quaternion.identity, Canvas);
        Text myLocalText = MessageObject.GetComponent<Text>();
        myLocalText.text = _messagesObject.Messages[Number];
    }
}
