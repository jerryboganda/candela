using System;
using System.Windows.Forms;

namespace AxWMPLib
{
    // Minimal ActiveX shim for Windows Media Player, replacing the aximp-generated
    // AxWMPLib assembly. Hosts the real WMP ActiveX (CLSID 6BF52A52-...) and exposes
    // the members used by Candela's frmDuplicateDisplay via IDispatch (dynamic).
    [System.ComponentModel.DesignTimeVisible(false)]
    [AxHost.Clsid("{6bf52a52-394a-11d3-b153-00c04f79faa6}")]
    public class AxWindowsMediaPlayer : AxHost
    {
        public AxWindowsMediaPlayer()
            : base("{6bf52a52-394a-11d3-b153-00c04f79faa6}")
        {
        }

        private dynamic Ocx => GetOcx();

        public string URL
        {
            get => (string)(Ocx?.URL ?? "");
            set { dynamic o = Ocx; if (o != null) { o.URL = value; } }
        }

        public dynamic settings => Ocx?.settings;

        public string uiMode
        {
            get => (string)(Ocx?.uiMode ?? "");
            set { dynamic o = Ocx; if (o != null) { o.uiMode = value; } }
        }

        public bool stretchToFit
        {
            get => (bool)(Ocx?.stretchToFit ?? false);
            set { dynamic o = Ocx; if (o != null) { o.stretchToFit = value; } }
        }

        public bool windowlessVideo
        {
            get => (bool)(Ocx?.windowlessVideo ?? false);
            set { dynamic o = Ocx; if (o != null) { o.windowlessVideo = value; } }
        }

        public dynamic Ctlcontrols => Ocx?.Ctlcontrols;

        public void Play()
        {
            dynamic o = Ocx;
            if (o != null) { o.Ctlcontrols.play(); }
        }

        public void Stop()
        {
            dynamic o = Ocx;
            if (o != null) { o.Ctlcontrols.stop(); }
        }
    }
}
