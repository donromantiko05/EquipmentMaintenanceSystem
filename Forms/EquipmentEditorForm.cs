using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Models.Enums;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>
    /// Adds an item, edits it, or only shows it (read-only for staff and borrowers).
    /// The status is only shown: it changes through actions such as Retire, never from a list.
    /// After an item is added, its quantity only changes through Stock Adjustment.
    /// </summary>
    public partial class EquipmentEditorForm : Form
    {
        private readonly EquipmentManager equipmentManager;

        /// <summary>The item being edited, or null when adding a new one.</summary>
        private readonly Equipment equipment;

        /// <summary>The picture the user just picked, or null when the photo did not change.</summary>
        private string pickedPhotoPath;

        /// <summary>Opens the form to add a new item.</summary>
        public EquipmentEditorForm(EquipmentManager equipmentManager)
            : this(equipmentManager, null, false)
        {
        }

        /// <summary>Opens the form to edit an existing item, or to view it when readOnly is true.</summary>
        public EquipmentEditorForm(EquipmentManager equipmentManager, Equipment equipment, bool readOnly)
        {
            InitializeComponent();
            Icon = UiTheme.AppIcon;
            this.equipmentManager = equipmentManager;
            this.equipment = equipment;

            Suggest(CategoryTextBox, equipmentManager.GetCategories(Session.CurrentUser));
            Suggest(StorageLocationTextBox, equipmentManager.GetLocations(Session.CurrentUser));

            if (equipment == null)
            {
                ShowNewItem();
            }
            else
            {
                ShowItem();
            }

            if (readOnly)
            {
                MakeReadOnly();
            }
        }

        /// <summary>Shows matching names while typing. A name that is not in the list can be typed too.</summary>
        private static void Suggest(TextBox textBox, IEnumerable<NamedItem> items)
        {
            foreach (NamedItem item in items)
            {
                textBox.AutoCompleteCustomSource.Add(item.Name);
            }
        }

        private void ShowNewItem()
        {
            AssetTagTextBox.Text = equipmentManager.GetNextAssetTag(Session.CurrentUser);
            ConditionComboBox.Text = EquipmentCondition.Good.ToString();
            StatusComboBox.Text = EnumText.ToDisplay(EquipmentStatus.Available);
            ReasonLabel.Text = "Acquired How";
            PurchaseDatePicker.Checked = false;
            WarrantyExpiryPicker.Checked = false;
        }

        private void ShowItem()
        {
            Text = "Edit Equipment";
            HeaderTitleLabel.Text = "Edit Equipment";
            HeaderSubtitleLabel.Text = "Changing the location or condition needs a reason. " +
                "To change the quantity, use Stock Adjustment.";
            SaveButton.Text = "Save Changes";

            QuantityNumericUpDown.Enabled = false;

            AssetTagTextBox.Text = equipment.AssetTag;
            NameTextBox.Text = equipment.Name;
            CategoryTextBox.Text = equipment.Category.Name;
            StorageLocationTextBox.Text = equipment.Location.Name;
            BrandTextBox.Text = equipment.Brand;
            ModelTextBox.Text = equipment.Model;
            SerialNumberTextBox.Text = equipment.SerialNumber;
            DescriptionTextBox.Text = equipment.Description;
            QuantityNumericUpDown.Maximum = Math.Max(QuantityNumericUpDown.Maximum, equipment.QuantityOnHand);
            QuantityNumericUpDown.Value = equipment.QuantityOnHand;
            CostNumericUpDown.Maximum = Math.Max(CostNumericUpDown.Maximum, equipment.Cost);
            CostNumericUpDown.Value = equipment.Cost;
            ConditionComboBox.Text = equipment.Condition.ToString();
            StatusComboBox.Text = EnumText.ToDisplay(equipment.Status);
            ShowDate(PurchaseDatePicker, equipment.PurchaseDate);
            ShowDate(WarrantyExpiryPicker, equipment.WarrantyExpiry);
            ShowPhoto(PhotoStore.Load(equipment.PhotoPath));
        }

        private void MakeReadOnly()
        {
            Text = "Equipment Details";
            HeaderTitleLabel.Text = "Equipment Details";
            HeaderSubtitleLabel.Text = "This item is shown for viewing only.";

            foreach (Control control in FieldsLayout.Controls)
            {
                TextBox textBox = control as TextBox;
                if (textBox != null)
                {
                    textBox.ReadOnly = true;
                }
                else if (!(control is Label))
                {
                    control.Enabled = false;
                }
            }

            ShowNotSetWhenEmpty(PurchaseDatePicker);
            ShowNotSetWhenEmpty(WarrantyExpiryPicker);

            // Prices are only for people who manage the equipment.
            bool canSeeCost = Session.CurrentUser.CanManageEquipment;
            CostLabel.Visible = canSeeCost;
            CostNumericUpDown.Visible = canSeeCost;

            ReasonLabel.Visible = false;
            ReasonTextBox.Visible = false;
            BrowsePhotoButton.Visible = false;
            PhotoHintLabel.Visible = false;
            SaveButton.Visible = false;
            CancelDialogButton.Text = "Close";
        }

        /// <summary>A disabled date picker would still show today's date, so show "Not set" instead.</summary>
        private static void ShowNotSetWhenEmpty(DateTimePicker picker)
        {
            if (!picker.Checked)
            {
                picker.Format = DateTimePickerFormat.Custom;
                picker.CustomFormat = "'Not set'";
            }
        }

        /// <summary>An unticked date picker means "no date".</summary>
        private static void ShowDate(DateTimePicker picker, DateTime? date)
        {
            picker.Value = date ?? AppClock.Today;
            picker.Checked = date.HasValue;
        }

        private static DateTime? ReadDate(DateTimePicker picker)
        {
            return picker.Checked ? picker.Value.Date : (DateTime?)null;
        }

        private void ShowPhoto(Image photo)
        {
            Image oldPhoto = PhotoPictureBox.Image;
            PhotoPictureBox.Image = photo;
            if (oldPhoto != null)
            {
                oldPhoto.Dispose();
            }
        }

        private void BrowsePhotoButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Choose a photo";
                dialog.Filter = "Pictures (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    ShowPhoto(PhotoStore.LoadPicked(dialog.FileName));
                    pickedPhotoPath = dialog.FileName;
                }
                catch (BusinessRuleException ex)
                {
                    MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            string newPhoto = null;
            bool saved = false;
            try
            {
                if (pickedPhotoPath != null)
                {
                    newPhoto = PhotoStore.Save(pickedPhotoPath);
                }

                Save(newPhoto);
                saved = true;
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (!saved && newPhoto != null)
                {
                    PhotoStore.Discard(newPhoto);
                }
            }

            if (saved)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void Save(string newPhoto)
        {
            EquipmentDetails details = new EquipmentDetails
            {
                Name = NameTextBox.Text,
                Description = DescriptionTextBox.Text,
                Brand = BrandTextBox.Text,
                Model = ModelTextBox.Text,
                SerialNumber = SerialNumberTextBox.Text,
                PurchaseDate = ReadDate(PurchaseDatePicker),
                Cost = CostNumericUpDown.Value,
                WarrantyExpiry = ReadDate(WarrantyExpiryPicker),
                PhotoPath = newPhoto ?? (equipment == null ? null : equipment.PhotoPath)
            };
            EquipmentCondition condition = EnumText.Parse<EquipmentCondition>(ConditionComboBox.Text);

            if (equipment == null)
            {
                string savedTag = equipmentManager.Add(Session.CurrentUser, details, CategoryTextBox.Text,
                    StorageLocationTextBox.Text, (int)QuantityNumericUpDown.Value, condition, ReasonTextBox.Text);
                if (savedTag != AssetTagTextBox.Text)
                {
                    MessageBox.Show(AssetTagTextBox.Text + " was used for another item in the meantime, so this " +
                        "item was saved as " + savedTag + ".", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                equipmentManager.Update(Session.CurrentUser, equipment.EquipmentId, details, CategoryTextBox.Text,
                    StorageLocationTextBox.Text, condition, ReasonTextBox.Text);
            }
        }

        private bool ValidateFields()
        {
            FormValidator validator = new FormValidator(EditorErrorProvider);
            validator.Require(NameTextBox, "Name");
            validator.Require(CategoryTextBox, "Category");
            validator.Require(StorageLocationTextBox, "Storage location");

            if (equipment == null)
            {
                validator.Require(ReasonTextBox, "How the item was acquired");
            }
            else if (!equipment.Location.HasName(StorageLocationTextBox.Text)
                || ConditionComboBox.Text != equipment.Condition.ToString())
            {
                validator.Require(ReasonTextBox, "A reason for the new location or condition");
            }

            return validator.ShowSummary(Text);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            ShowPhoto(null);
            base.OnFormClosed(e);
        }

        private void NameTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
