namespace Notestation.Models
{
    public class ValorObservado<T>
    {
        public ValorObservado() { }
        public ValorObservado(T value)
        {
            Valor = value;
        }

        private T _valor = default!;

        public event Action<T>? Changed;

        public T Valor
        {
            get => _valor;
            set
            {
                if (EqualityComparer<T>.Default.Equals(_valor, value))
                    return;

                _valor = value;
                Changed?.Invoke(value);
            }
        }
    }
}
