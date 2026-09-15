using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonV : MonoBehaviour
{
    [SerializeField] private ButtonActionV[] _buttonActions;

    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
    }

    private void OnEnable()
    {
         _button.onClick.AddListener(OnClick);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnClick);
    }

    public void SetInteractable(bool value)
    {
        _button.interactable = value;
    }

    private void OnClick()
    {
        if (CanPerform() == false)
        {
            return;
        }

        foreach (var action in _buttonActions)
        {
            action.Perform();
        }
    }

    private bool CanPerform()
    {
        bool isInteractble = true;

        foreach (var action in _buttonActions)
        {
            if (action.CanPerform() == false)
            {
                isInteractble = false;
            }
        }

        _button.interactable = isInteractble;
        return isInteractble;
    }
}