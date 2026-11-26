using System;
using Microsoft.JSInterop;
using Microsoft.Xna.Framework;

namespace ShiftJam.Pages
{
    public partial class Index
    {
        Game _game;
        string _lastError;

        protected override void OnAfterRender(bool firstRender)
        {
            base.OnAfterRender(firstRender);

            if (firstRender)
            {
                JsRuntime.InvokeAsync<object>("initRenderJS", DotNetObjectReference.Create(this));
            }
        }

        [JSInvokable]
        public void TickDotNet()
        {
            // init game
            if (_game == null)
            {
                _game = new PlatformShiftJamGame();
                _game.Run();
            }

            // run gameloop; a throwing frame is logged (once per distinct message) and skipped, not fatal
            try { _game.Tick(); }
            catch (Exception e)
            {
                string msg = e.GetType().Name + ": " + e.Message;
                if (msg != _lastError) { _lastError = msg; Console.WriteLine($"[tick] frame failed: {e}"); }
            }
        }

    }
}
