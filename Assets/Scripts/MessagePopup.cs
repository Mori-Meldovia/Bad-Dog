using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

// Shows a funny pop-up message
public class MessagePopup : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;
    [SerializeField] private string labelName = "message-label";
    [SerializeField] private float showTime = 2.0f;
    [SerializeField] private float fadeTime = 0.5f;

    private Label _label;
    private Coroutine _routine;
    
    public void show(string message)
    {
        // A new message replaces the old one instead of stacking
        if (_routine != null)
        {
            StopCoroutine(_routine);
        }
        _routine = StartCoroutine(ShowRoutine(message));
    }

    IEnumerator ShowRoutine(string message)
    {
        Label label = GetLabel();
        if (label == null)
        {
            Debug.LogWarning("MessagePopup: no UIDocument root found. Is the UIDocument assigned and enabled?");
            _routine = null;
            yield break;
        }

        label.text = message;
        label.style.opacity = 1f;
        yield return new WaitForSeconds(showTime);

        float elapsed = 0f;
        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            label.style.opacity = 1f - (elapsed / fadeTime);
            yield return null;
        }
        label.style.opacity = 0f;
        _routine = null;
    }
    
    // Finds the label each time it is needed, because the UIDocument can rebuild its elements
    private Label GetLabel()
    {
        VisualElement root = uiDocument != null ? uiDocument.rootVisualElement : null;
        if (root == null)
        {
            return null;
        }

        if (_label == null || _label.panel == null)
        {
            _label = root.Q<Label>(labelName);
            if (_label == null)
            {
                _label = new Label();
                _label.name = labelName;
                _label.pickingMode = PickingMode.Ignore;
                _label.style.position = Position.Absolute;
                _label.style.left = 0;
                _label.style.right = 0;
                _label.style.top = new Length(15, LengthUnit.Percent);
                _label.style.unityTextAlign = TextAnchor.MiddleCenter;
                _label.style.fontSize = 32;
                _label.style.color = Color.white;
                _label.style.opacity = 0f;
                root.Add(_label);
            }
        }
        return _label;
    }
}
