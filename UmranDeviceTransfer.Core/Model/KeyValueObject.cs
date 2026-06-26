namespace UmranDeviceTransfer.Core.Model
{
    public class KeyValueObject
    {
        public string Key { get; set; }
        public object Value { get; set; }

        public KeyValueObject(string key, object value)
        {
            Key = key;
            Value = value;
        }

        public static KeyValueObject Create(string key, object value)
        {
            return new KeyValueObject(key, value);
        }
    }
    public class KeyValueObject<T>
    {
        public string Key { get; set; }
        public T Value { get; set; }

        public KeyValueObject(string key, T value)
        {
            Key = key;
            Value = value;
        }

        public static KeyValueObject<T> Create(string key, T value)
        {
            return new KeyValueObject<T>(key, value);
        }
    }
}
