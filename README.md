# UITypeEditors

**A C# Windows Forms design-time control collection editor for .NET Framework 4.8.1.**

UITypeEditors lets a component expose a collection of controls on its containing form, selected through a custom editor in Visual Studio's Properties window. The Windows Forms designer can serialise the selected control references so they are restored when the form is reopened.

- **Language:** C#
- **Target:** .NET Framework 4.8.1
- **UI:** Windows Forms, classic .NET Framework designer
- **Licence:** GNU GPL version 3 or later (see [LICENSE](LICENSE))

## The problem

At runtime, a form can readily inspect its controls. At design time, a non-visual component being edited through the Properties window does not necessarily have a direct reference to the form. A custom `UITypeEditor` needs a way to discover the controls available in the designer and let the developer choose a subset.

## The solution

The designer provides an `ITypeDescriptorContext`. Its component container gives the editor access to the components belonging to the design surface:

```csharp
var availableControls = new List<Control>();

if (context.Container != null)
{
    foreach (IComponent component in context.Container.Components)
    {
        if (component is Control control && !(control is Form))
        {
            availableControls.Add(control);
        }
    }
}
```

The editor displays those controls in a checked list, restores previous selections, and updates the collection when the user confirms. Cancel and Escape leave the original selection unchanged.

## Features

- Discover controls registered in the Windows Forms designer container.
- Select multiple controls in a modal checked-list dialog.
- Exclude the form itself from the choices.
- Restore existing selections when reopening the editor.
- Support OK, Cancel and Escape.
- Persist selected control references through designer-generated code.
- Reuse a small modal `UITypeEditor` base class.

## Screenshot

The UITypeEditors control-selection dialog running inside the Visual Studio Windows Forms designer.

![UITypeEditors control-selection dialog](docs/images/control-editor.png)

## Getting started

### Requirements

- Windows and Visual Studio with .NET desktop development / Windows Forms designer support.
- .NET Framework 4.8.1 targeting pack (or equivalent reference assemblies) and a compatible .NET SDK/MSBuild installation.

### Build

From the repository root:

```powershell
dotnet build UITypeEditors.slnx
```

### Use in your project

Reference **both** `UITypeEditors.Controls` and `UITypeEditors.Core` from your .NET Framework 4.8.1 Windows Forms project, or add the corresponding project references when working in the solution.

Add a non-visual component with a `Collection<Control>` property and attach the editor using an `Editor` attribute:

```csharp
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using UITypeEditors.Controls;

public class ControlSelectionComponent : Component
{
    private readonly Collection<Control> _targetControls =
        new Collection<Control>();

    [Category("Behaviour")]
    [Description("Controls selected using the custom property editor.")]
    [Editor(typeof(ControlCollectionUITypeEditor), typeof(UITypeEditor))]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public Collection<Control> TargetControls
    {
        get { return _targetControls; }
    }
}
```

In Visual Studio:

1. Build the solution and open a Windows Form in the designer.
2. Add some controls, such as buttons and text boxes.
3. Add `ControlSelectionComponent` to the form's component tray.
4. Select the component and open the **TargetControls** editor in the Properties window.
5. Tick the desired controls, choose **OK**, and save the form.
6. Reopen the editor to inspect the selection.

The included `UITypeEditors.Demo` project provides a working example.

## Designer serialisation

`DesignerSerializationVisibility.Content` tells the designer to serialise the **contents** of the collection rather than assign a replacement collection object. The component therefore exposes a stable, read-only collection instance; the editor updates its items in place.

The generated `Form1.Designer.cs` can contain statements such as:

```csharp
this.controlSelectionComponent1.TargetControls.Add(this.button1);
this.controlSelectionComponent1.TargetControls.Add(this.textBox1);
```

These statements restore the references when the designer reloads the form. In the included demo, selection retention, designer reopening and generated-code persistence have been manually verified.

## Repository structure

| Project | Purpose |
| --- | --- |
| `UITypeEditors.Core` | Shared modal property-editor infrastructure |
| `UITypeEditors.Controls` | Control discovery, selection editor and dialog |
| `UITypeEditors.Demo` | Windows Forms demonstration application |

The experimental event-collection editor from the earlier VB.NET solution is **not** included in this initial C# release.

## Compatibility and limitations

- Targets **.NET Framework 4.8.1** and the classic Windows Forms designer.
- Provides a **modal** editor, not a dropdown editor.
- The concrete editor is designed for properties of type `Collection<Control>`; it reads existing selections as `IEnumerable<Control>`.
- Discovery is limited to controls registered in `context.Container.Components`.
- Compatibility with the modern .NET Windows Forms designer has **not** been established.
- Build success and manual designer tests do not constitute automated regression coverage.

## Background and history

Mike Conroy originally developed the VB.NET version in 2012 and described the design-time discovery technique in the CodeProject article *Accessing the Controls on a Form at Design Time*.

The historical VB.NET implementation used a UITypeEditor helper attributed to Saeed Serpooshan (2007). The current C# editor infrastructure was written independently rather than porting that helper. The historical attribution is retained here to explain the project's origins; the original helper source is not included in this repository.

## Licence

Copyright © 2026 Mike Conroy.

This C# project is intended to be distributed under the **GNU General Public License, version 3 or later**. See [LICENSE](LICENSE) for the full terms. Ensure that the `LICENSE` file has been added before publishing the repository.
