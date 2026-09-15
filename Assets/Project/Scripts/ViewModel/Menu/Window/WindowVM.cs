using System;
using Other;

namespace ViewModel
{
    public abstract class WindowVM : IWindowVM
    {
        private ReactiveValue<bool> _isActive = new();

        public IReactiveValue <bool> IsActive => _isActive;

        public WindowVM() { }

        public event Action Showed;
        public event Action Hided;

        public void Init(bool isVisibleOnStart)
        {
            _isActive.Value = isVisibleOnStart;
        }

        public void Subscribe(IGlobalEvent[] showEvents, IGlobalEvent[] hideEvents)
        {
            foreach (var showEvent in showEvents)
            {
                showEvent.Invoked += Show;
            }

            foreach (var hideEvent in hideEvents)
            {
                hideEvent.Invoked += Hide;
            }
        }

        public void Show()
        {
            _isActive.Value = true;
            Showed?.Invoke();
        }

        public void Hide()
        {
            _isActive.Value = false;
            Hided?.Invoke();
        }
    }
}