using System.Collections.Generic;

namespace Storage
{
    public class WriteTransaction
    {
        readonly Dictionary<string, object> _values;

        public WriteTransaction()
        {
            _values = new Dictionary<string, object>();
        }

        public void Write()
        {
            foreach ((string key, object value) in _values)
            {
                Driver.Write(key, value);
            }
        }

        internal void Add(string key, object value)
        {
            _values.Add(key, value);
        }
    }
}
