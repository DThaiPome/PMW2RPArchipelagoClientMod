namespace PMW2RPArchipelagoClientMod.services.util
{
    public interface IWatcher<T>
    {
        void Update();
        Action<T> OnValueChanged { get; set; }
    }
}
