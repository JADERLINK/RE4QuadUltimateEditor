using System;
using System.Text;

namespace PropertyGrid.Drawers
{
    public readonly struct Utf8StringReadOnly
    {
        private readonly byte[] _buffer;

        public Utf8StringReadOnly(string value)
        {
            if (value == null) { _buffer = [0]; return; }

            int byteCount = Encoding.UTF8.GetByteCount(value);
            _buffer = new byte[byteCount + 1]; // +1 para o \0
            Encoding.UTF8.GetBytes(value, 0, value.Length, _buffer, 0);
            _buffer[byteCount] = 0; // Null terminator
        }

        // Construtor para literais u8 (ex: "Botão"u8)
        public Utf8StringReadOnly(ReadOnlySpan<byte> utf8Value)
        {
            _buffer = new byte[utf8Value.Length + 1];
            utf8Value.CopyTo(_buffer);
            _buffer[utf8Value.Length] = 0;
        }

        // --- OPERADORES IMPLÍCITOS ---

        // Permite fazer: Utf8StringReadOnly btn = "Clique aqui";
        public static implicit operator Utf8StringReadOnly(string s) => new Utf8StringReadOnly(s);

        // Permite fazer: Utf8StringReadOnly btn = "Clique aqui"u8;
        public static implicit operator Utf8StringReadOnly(ReadOnlySpan<byte> s) => new Utf8StringReadOnly(s);

        // --- ACESSO PARA IMGUI (UNSAFE) ---

        /// <summary>
        /// Retorna o ponteiro para o início da string. 
        /// Use dentro de um bloco 'fixed' ou apenas se tiver certeza que o objeto está vivo.
        /// </summary>
        public ReadOnlySpan<byte> AsSpan() => _buffer;
    }
}
