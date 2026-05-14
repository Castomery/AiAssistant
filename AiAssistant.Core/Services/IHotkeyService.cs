using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiAssistant.Core.Services
{
    public interface IHotkeyService : IDisposable
    {
        void Initialize(IntPtr windowHandle);
        void Register(int id, uint modifiers, uint key, Action onPressed);
        void Unregister(int id);

        IntPtr PreviousWindow { get; }
    }
}
