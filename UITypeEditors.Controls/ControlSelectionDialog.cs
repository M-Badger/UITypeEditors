// UITypeEditors
// Copyright (C) 2026 Mike Conroy
//
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace UITypeEditors.Controls
{
    /// <summary>
    /// Dialog allowing the user to select multiple Windows Forms controls.
    /// </summary>
    public sealed class ControlSelectionDialog : Form
    {
        private readonly CheckedListBox _controlList;
        private readonly Button _okButton;
        private readonly Button _cancelButton;

        public ControlSelectionDialog()
        {
            Text = "Select Controls";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            MinimumSize = new Size(300, 350);
            Size = new Size(400, 500);

            _controlList = new CheckedListBox
            {
                Dock = DockStyle.Fill,
                CheckOnClick = true,
                DisplayMember = "Name"
            };

            _okButton = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Width = 80
            };

            _cancelButton = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Width = 80
            };

            AcceptButton = _okButton;
            CancelButton = _cancelButton;

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 45,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(5)
            };

            buttonPanel.Controls.Add(_cancelButton);
            buttonPanel.Controls.Add(_okButton);

            Controls.Add(_controlList);
            Controls.Add(buttonPanel);
        }

        /// <summary>
        /// Populates the dialog with available controls and
        /// marks previously selected controls as checked.
        /// </summary>
        public void LoadControls(
            IEnumerable<Control> availableControls,
            IEnumerable<Control> selectedControls)
        {
            var selected = new HashSet<Control>(selectedControls);

            _controlList.Items.Clear();

            foreach (Control control in availableControls)
            {
                int index = _controlList.Items.Add(control);

                if (selected.Contains(control))
                {
                    _controlList.SetItemChecked(index, true);
                }
            }
        }

        /// <summary>
        /// Returns the controls selected by the user.
        /// </summary>
        public List<Control> GetSelectedControls()
        {
            var result = new List<Control>();

            foreach (Control control in _controlList.CheckedItems)
            {
                result.Add(control);
            }

            return result;
        }
    }
}