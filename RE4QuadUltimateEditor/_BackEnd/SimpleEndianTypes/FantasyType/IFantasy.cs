namespace SimpleEndianTypes.FantasyType
{
    public interface IFantasy<T>
    {
        T GetValue();
        void SetValue(T value);
    }
}
