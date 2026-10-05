using TMPro;
using UnityEngine;
using YG;

public class AccountV : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;

    private void OnEnable()
    {
        YG2.onGetSDKData += OnGetSdk;
    }

    private void OnDisable()
    {
        YG2.onGetSDKData -= OnGetSdk;
    }

    private void OnGetSdk()
    {
        if (YG2.player == null)
        {
            return;
        }

        _text.text = YG2.player.name;
    }
}
