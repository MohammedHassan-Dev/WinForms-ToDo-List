using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace To_Do_List.HelperLibrary
{
    public sealed class clsTaskPanelLayoutHelper
    {
        private readonly Panel _container;
        private readonly int _padding;
        private readonly int _spacing;
        private readonly int _scrollbarReserve;
        private int _nextTop;

        public clsTaskPanelLayoutHelper(Panel container, int padding = 6, int spacing = 6, int scrollbarReserve = 16)
        {
            _container = container ?? throw new ArgumentNullException(nameof(container));
            _padding = padding;
            _spacing = spacing;
            _scrollbarReserve = scrollbarReserve;
            _nextTop = _padding;
        }

        public void Reset()
        {
            _nextTop = _padding;
            _container.Controls.Clear();
        }

        public void AddControl(Control control, bool scrollIntoView = false)
        {
            control.Width = Math.Max(100, _container.ClientSize.Width - _scrollbarReserve);
            control.Left = _padding;
            control.Top = _nextTop;

            _nextTop += control.Height + _spacing;
            _container.Controls.Add(control);

            if (scrollIntoView)
                _container.ScrollControlIntoView(control);
        }

        public void RemoveAndReflow(Control control)
        {
            _container.Controls.Remove(control);
            Reflow();
        }

        public void Reflow()
        {
            int currentTop = _padding;
            int width = Math.Max(100, _container.ClientSize.Width - _scrollbarReserve);

            foreach (Control ctrl in _container.Controls)
            {
                ctrl.Width = width;
                ctrl.Left = _padding;
                ctrl.Top = currentTop;
                currentTop += ctrl.Height + _spacing;
            }

            _nextTop = currentTop;
        }
    }
}
