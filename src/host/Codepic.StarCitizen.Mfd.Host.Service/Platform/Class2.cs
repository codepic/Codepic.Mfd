using AutoHotkey.Interop;

namespace Codepic.StarCitizen.Mfd.Host.Services.Platform
{
    internal class Class2
    {
        private AutoHotkeyEngine _ahk;

        public Class2()
        {
            //grab a copy of the AutoHotkey singleton instance
            _ahk = AutoHotkeyEngine.Instance;

            //Load a library or exec scripts in a file
              _ahk.LoadFile("labels.ahk");
        }
        internal async Task ExecuteLabel(string label)
        {
            await Task.Factory.StartNew(() =>
            {
                 _ahk.ExecLabel(label);
            });
        }
    }
}
