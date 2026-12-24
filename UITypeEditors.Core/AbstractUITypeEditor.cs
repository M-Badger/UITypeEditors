// UITypeEditors
// Copyright (C) 2026 Mike Conroy
//
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace UITypeEditors.Core
{
    /// <summary>
    /// Base class for modal Windows Forms property editors.
    /// </summary>
    public abstract class AbstractUITypeEditor : UITypeEditor
    {
        /// <summary>
        /// Creates the dialog used to edit the property.
        /// </summary>
        protected abstract Form CreateEditorForm(
            string propertyName,
            object currentValue);

        /// <summary>
        /// Initialises the dialog with the current property value
        /// and the design-time context.
        /// </summary>
        protected abstract void LoadValues(
            Form editorForm,
            ITypeDescriptorContext context,
            object currentValue);

        /// <summary>
        /// Extracts the edited property value from the dialog.
        /// </summary>
        protected abstract object GetEditedValue(
            Form editorForm,
            object originalValue);

        public override UITypeEditorEditStyle GetEditStyle(
            ITypeDescriptorContext context)
        {
            return UITypeEditorEditStyle.Modal;
        }

        public override object EditValue(
            ITypeDescriptorContext context,
            IServiceProvider provider,
            object value)
        {
            if (context == null ||
                context.PropertyDescriptor == null ||
                provider == null)
            {
                return value;
            }

            var editorService = provider.GetService(
                typeof(IWindowsFormsEditorService))
                as IWindowsFormsEditorService;

            if (editorService == null)
            {
                return value;
            }

            using (Form editorForm = CreateEditorForm(
                context.PropertyDescriptor.Name,
                value))
            {
                if (editorForm == null)
                {
                    return value;
                }

                LoadValues(editorForm, context, value);

                DialogResult result =
                    editorService.ShowDialog(editorForm);

                if (result != DialogResult.OK)
                {
                    return value;
                }

                return GetEditedValue(editorForm, value);
            }
        }
    }
}