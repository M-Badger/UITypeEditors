using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using UITypeEditors.Controls;

namespace UITypeEditors.Demo
{
    /// <summary>
    /// Demonstrates selecting controls from a form at design time.
    /// </summary>
    public class ControlSelectionComponent : Component
    {
        private readonly Collection<Control> _targetControls =
            new Collection<Control>();

        [Category("Behaviour")]
        [Description("Controls selected using the custom property editor.")]
        [Editor(
            typeof(ControlCollectionUITypeEditor),
            typeof(UITypeEditor))]
        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Content)]
        public Collection<Control> TargetControls
        {
            get { return _targetControls; }
        }
    }
}