// UITypeEditors
// Copyright (C) 2026 Mike Conroy
//
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Forms;
using UITypeEditors.Core;

namespace UITypeEditors.Controls
{
    /// <summary>
    /// Design-time editor for a collection of Windows Forms controls.
    /// </summary>
    public sealed class ControlCollectionUITypeEditor : AbstractUITypeEditor
    {
        protected override Form CreateEditorForm(
            string propertyName,
            object currentValue)
        {
            return new ControlSelectionDialog
            {
                Text = "Edit Controls: " + propertyName
            };
        }

        protected override void LoadValues(
            Form editorForm,
            ITypeDescriptorContext context,
            object currentValue)
        {
            var dialog = (ControlSelectionDialog)editorForm;

            var availableControls = new List<Control>();

            if (context.Container != null)
            {
                foreach (IComponent component in context.Container.Components)
                {
                    if (component is Control control &&
                        !(control is Form))
                    {
                        availableControls.Add(control);
                    }
                }
            }

            var selectedControls =
                currentValue as IEnumerable<Control>
                ?? new Control[0];

            dialog.LoadControls(
                availableControls,
                selectedControls);
        }

        protected override object GetEditedValue(
            Form editorForm,
            object originalValue)
        {
            var dialog = (ControlSelectionDialog)editorForm;

            var collection = originalValue as Collection<Control>;

            if (collection == null)
            {
                return originalValue;
            }

            var selectedControls = dialog.GetSelectedControls();

            collection.Clear();

            foreach (Control control in selectedControls)
            {
                collection.Add(control);
            }

            return collection;
        }
    }
}