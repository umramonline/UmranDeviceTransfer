namespace UmranDeviceTransfer.Core.Model
{
    public class ListeView<T>
    {
        protected ListeView()
        {
        }

        protected ListeView(string text, T value = default(T))
        {
            Text = text;
            Value = value;
        }

        public T Value { get; set; }
        public string Text { get; set; }

        public static ListeView<T> Create(string text, T id = default(T))
        {
            return new ListeView<T>(text, id);
        }
    }

    public class ListeView : ListeView<object>
    {
        public ListeView()
        {
        }
        public ListeView(string text, object value = null)
            : base(text, value)
        {
        }
    }
    public class SayiListeView : ListeView<int>
    {
        public SayiListeView()
        {
        }
        public SayiListeView(string text, int value)
            : base(text, value)
        {
        }
    }
    public class YaziListeView : ListeView<int>
    {
        public YaziListeView()
        {
        }
        public YaziListeView(string text, int value)
            : base(text, value)
        {
        }
    }

    public class EnumListeView : ListeView<string>
    {
        public EnumListeView()
        {
        }

        public EnumListeView(string text, object value)
            : this(text, value.ToString())
        {
        }

        public EnumListeView(string text, string value)
            : base(text, value)
        {
        }
    }
    public class WinsoftListItem
    {
        public WinsoftListItem(object value, string title)
        {
            Value = value;
            Title = title;
        }

        public WinsoftListItem()
        {

        }

        public string Title { get; set; }
        public object Value { get; set; }
    }
    public class TanimListeView : ListeView<int?>
    {
        public TanimListeView()
        {
        }
        public TanimListeView(string text, int? value = null)
            : base(text, value)
        {
        }
    }
    public class TanimListeStringView : ListeView<string>
    {
        public TanimListeStringView()
        {
        }
        public TanimListeStringView(string text, string value)
            : base(text, value)
        {
        }
    }
}
