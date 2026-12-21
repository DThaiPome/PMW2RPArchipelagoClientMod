namespace PMW2RPArchipelagoClientMod.services.util
{
    public class Watcher<T> : IWatcher<T>
    {
        private Func<T> _getter;
        private T _lastValue;

        public Watcher(Func<T> getter)
        {
            _getter = getter;
            _lastValue = getter();
        }

        public Action<T> OnValueChanged { get; set; }

        public void Update()
        {
            var t = _getter();
            if (!_lastValue.Equals(t))
            {
                OnValueChanged?.Invoke(t);
            }
            _lastValue = t;
        }
    }
}
