using System;

namespace OscGeneratorProject.ViewModel
{
    //обертка для безопасного взаимодействия с COM-портами
    internal class VisaResourceManagerWrapper : IDisposable
    {
        private Ivi.Visa.Interop.ResourceManager _rm;

        public VisaResourceManagerWrapper()
        {
            _rm = new Ivi.Visa.Interop.ResourceManager();
        }

        public string[] FindRsrc(string pattern)
        {
            return _rm.FindRsrc(pattern);
        }

        public void Dispose()
        {
            if (_rm != null)
            {
                try
                {
                    //освобождение соединения и системных ресурсов
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(_rm);
                    _rm = null;
                }
                catch { }
            }
        }
    }
}