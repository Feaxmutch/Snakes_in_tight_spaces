using UnityEngine;
using ViewModel;
using System.Collections.Generic;

public class MenuRoot : MonoBehaviour
{
    [SerializeField] private BaseWindowRoot[] _roots;

    private BaseWindowRoot[] _additionalWindows;

    public void Compose()
    {
        List<IWindowVM> windowsViewModels = new();

        foreach (var root in _roots)
        {
            root.Compose();
            windowsViewModels.Add(root.BaseViewModel);
        }

        if (_additionalWindows != null)
        {
            foreach (var root in _additionalWindows)
            {
                root.Compose();
                windowsViewModels.Add(root.BaseViewModel);
            }
        }
    }

    public void SetAdditionalWindows(BaseWindowRoot[] windows)
    {
        _additionalWindows = windows;
    }
}