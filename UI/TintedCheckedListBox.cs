using System;
using System.Drawing;
using System.Windows.Forms;

namespace SAD_Character_Creator
{
    internal class TintedCheckedListBox : CheckedListBox
    {
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Func<object, Color?>? ItemBackColorSelector { get; set; }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= Items.Count || ItemBackColorSelector?.Invoke(Items[e.Index]) is not Color backColor
                || (e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                base.OnDrawItem(e);
                return;
            }

            base.OnDrawItem(new DrawItemEventArgs(e.Graphics, e.Font, e.Bounds, e.Index, e.State, e.ForeColor, backColor));
        }
    }
}
