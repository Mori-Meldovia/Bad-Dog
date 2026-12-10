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

    [SerializeField] private Font font;
    
    private Label _label;
    private Coroutine _routine;
    
    public void show(string message, bool golden = false)
    {
        // A new message replaces the old one instead of stacking
        if (_routine != null)
        {
            StopCoroutine(_routine);
        }
        _routine = StartCoroutine(ShowRoutine(message, golden));
    }

    IEnumerator ShowRoutine(string message, bool golden)
    {
        Label label = GetLabel();
        if (label == null)
        {
            Debug.LogWarning("MessagePopup: no UIDocument root found. Is the UIDocument assigned and enabled?");
            _routine = null;
            yield break;
        }

        label.style.backgroundColor = golden
            ? new Color(1f, 0.82f, 0.2f, 0.95f)
            : new Color(1f, 1f, 1f, 0.75f);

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
                // Full-width row used only to center the label, so the label fits its text
                VisualElement holder = new VisualElement();
                holder.pickingMode = PickingMode.Ignore;
                holder.style.position = Position.Absolute;
                holder.style.left = 0;
                holder.style.right = 0;
                holder.style.bottom = new Length(8, LengthUnit.Percent);
                holder.style.flexDirection = FlexDirection.Row;
                holder.style.justifyContent = Justify.Center;
                root.Add(holder);

                _label = new Label();
                _label.name = labelName;
                _label.pickingMode = PickingMode.Ignore;
                _label.style.unityTextAlign = TextAnchor.MiddleCenter;
                _label.style.fontSize = 32;
                if (font != null)
                {
                    _label.style.unityFontDefinition = FontDefinition.FromFont(font);
                }
                _label.style.color = Color.black;
                _label.style.backgroundColor = new Color(1f, 1f, 1f, 0.75f);
                _label.style.paddingTop = 6;
                _label.style.paddingBottom = 6;
                _label.style.paddingLeft = 16;
                _label.style.paddingRight = 16;
                _label.style.borderTopLeftRadius = 12;
                _label.style.borderTopRightRadius = 12;
                _label.style.borderBottomLeftRadius = 12;
                _label.style.borderBottomRightRadius = 12;
                _label.style.maxWidth = new Length(80, LengthUnit.Percent);
                _label.style.opacity = 0f;
                holder.Add(_label);
            }
        }
        return _label;
    }
}
