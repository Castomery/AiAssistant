using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiAssistant.Core.Services
{
    public interface IClipboardService
    {
        Task<string?> GetSelectedTextAsync(IntPtr sourceWindow);
    }
}
