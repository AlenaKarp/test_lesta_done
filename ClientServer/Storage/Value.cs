namespace Storage
{
    public class Value<T> : IValueForCleaner
    {
        string IValueForCleaner.key => _flatKey;

        readonly string _flatKey;

        public Value(string domain, string key)
        {
            _flatKey = $"{domain}_{key}";
        }

        public void Write(T value)
        {
            Driver.Write(_flatKey, value);
        }

        public void Write(T value, WriteTransaction transaction)
        {
            transaction.Add(_flatKey, value);
        }

        public T Read()
        {
            return Driver.Read<T>(_flatKey);
        }

        public void Remove()
        {
            Driver.Remove(_flatKey);
        }
    }
}
