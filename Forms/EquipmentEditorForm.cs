using System;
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
            this.equipmentManager = equipmentManager;
            this.equipment = equipment;

            NamedItemComboBox.Fill(CategoryComboBox, null, equipmentManager.GetCategories(Session.CurrentUser),
                equipment == null ? (int?)null : equipment.Category.Id);
            NamedItemComboBox.Fill(StorageLocationComboBox, null, equipmentManager.GetLocations(Session.CurrentUser),
                equipment == null ? (int?)null : equipment.Location.Id);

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

        private void ShowNewItem()
        {
            AssetTagTextBox.Text = equipmentManager.SuggestAssetTag(Session.CurrentUser);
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

            AssetTagTextBox.ReadOnly = true;
            QuantityNumericUpDown.Enabled = false;

            AssetTagTextBox.Text = equipment.AssetTag;
            NameTextBox.Text = equipment.Name;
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
            picker.Value = date ?? DateTime.Today;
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
                Category = (EquipmentCategory)CategoryComboBox.SelectedItem,
                Brand = BrandTextBox.Text,
                Model = ModelTextBox.Text,
                SerialNumber = SerialNumberTextBox.Text,
                PurchaseDate = ReadDate(PurchaseDatePicker),
                Cost = CostNumericUpDown.Value,
                WarrantyExpiry = ReadDate(WarrantyExpiryPicker),
                PhotoPath = newPhoto ?? (equipment == null ? null : equipment.PhotoPath)
            };
            Location location = (Location)StorageLocationComboBox.SelectedItem;
            EquipmentCondition condition = EnumText.Parse<EquipmentCondition>(ConditionComboBox.Text);

            if (equipment == null)
            {
                equipmentManager.Add(Session.CurrentUser, AssetTagTextBox.Text, details, location,
                    (int)QuantityNumericUpDown.Value, condition, ReasonTextBox.Text);
            }
            else
            {
                equipmentManager.Update(Session.CurrentUser, equipment.EquipmentId, details, location,
                    condition, ReasonTextBox.Text);
            }
        }

        private bool ValidateFields()
        {
            FormValidator validator = new FormValidator(EditorErrorProvider);
            validator.Require(AssetTagTextBox, "Asset tag");
            validator.Require(NameTextBox, "Name");

            if (CategoryComboBox.SelectedItem == null)
            {
                validator.AddError(CategoryComboBox, "Category is required.");
            }

            if (StorageLocationComboBox.SelectedItem == null)
            {
                validator.AddError(StorageLocationComboBox, "Storage location is required.");
            }

            if (equipment == null)
            {
                validator.Require(ReasonTextBox, "How the item was acquired");
            }
            else if (NamedItemComboBox.GetSelectedId(StorageLocationComboBox) != equipment.Location.Id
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
    }
}
