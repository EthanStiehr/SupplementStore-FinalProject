using SupplementStore_FinalProject.Items;
using SupplementStore_FinalProject.Search;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SupplementStore_FinalProject
{
    /// <summary>
    /// Interaction logic for wndMain.xaml
    /// </summary>
    public partial class wndMain : Window
    {
        wndSearch? wndSearch;
        wndItems? wndItems;
        clsMainLogic mainLogic;

        private bool isNewInv = false;
        private string newInvoiceItems = "";
        public wndMain()
        {
            InitializeComponent();
            Application.Current.ShutdownMode = ShutdownMode.OnLastWindowClose;

            mainLogic = new clsMainLogic();

            PopulateItemsComboBox();
        }

        ////////////////////////////////////////////////////////////
        //////////////////////// NAVIGATION ////////////////////////
        ////////////////////////////////////////////////////////////
        /// <summary>
        /// Opens the search window and allows the user to select an invoice.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        public void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            // Open the search window
            wndSearch = new wndSearch();
            wndSearch.ShowDialog();

            if (wndSearch.SelectedInvoiceNum.HasValue)
            {
                isNewInv = false;
                PopulateInvoiceDetails();
                PopulateItemsComboBox();
            }
        }

        /// <summary>
        /// Opens the items window and allows the user to add, edit, or delete items.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        public void btnItems_Click(object sender, RoutedEventArgs e)
        {
            // Open the items window
            wndItems = new wndItems();
            wndItems.ShowDialog();

            // read public property from same closed Items Window instance
            // only refresh Main when inventory is changed
            if (wndItems.ItemsModified)
            {
                PopulateItemsComboBox();

                if (!isNewInv && int.TryParse(txtInvNumber.Text, out _))
                {
                    PopulateInvoiceItems();
                }
            }
        }
        ////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////

        ////////////////////////////////////////////////////////////
        ///////////////////// INVOICE SETTINGS /////////////////////
        ////////////////////////////////////////////////////////////
        /// <summary>
        /// Handles the click event for the new invoice button.
        /// Creates a new invoice and enables the input fields for editing.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        public void btnNewInv_Click(object sender, RoutedEventArgs e)
        {
            // Update the UI to reflect the new invoice
            newInvoiceItems = ""; // Discard items left from a previous unsaved invoice.
            dgInvoiceItems.Items.Clear();
            cmbItems.SelectedIndex = -1;
            txtItemCost.Clear();
            txtInvDate.SelectedDate = DateTime.Today;
            txtInvNumber.Text = "TBD";
            txtInvCost.Text = "0.00";
            grpMain.IsEnabled = true;
            isNewInv = true;
            btnSearch.IsEnabled = false;
            btnItems.IsEnabled = false;
        }

        /// <summary>
        /// Handles the click event for the edit invoice button.
        /// Allows edit to the invoice details by enabling the input fields.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        public void btnEditInv_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInvNumber.Text))
            {
                MessageBox.Show("Please select an invoice to edit.");
                return;
            }
            grpMain.IsEnabled = true;
            btnSearch.IsEnabled = false;
            btnItems.IsEnabled = false;
        }

        /// <summary>
        /// Saves the invoice details to the database when the save button is clicked.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        public void btnSaveInv_Click(object sender, RoutedEventArgs e)
        {
            if (!txtInvDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Please select an invoice date.");
                return;
            }

            string invoiceDate =
                $"#{txtInvDate.SelectedDate.Value:MM/dd/yyyy}#";

            try
            {
                if (isNewInv)
                {
                    mainLogic.CreateNewInvoice(
                        invoiceDate, txtInvCost.Text);

                    txtInvNumber.Text =
                        mainLogic.GetMaxInvoiceNum();

                    mainLogic.SaveNewInvoiceItems(
                        txtInvNumber.Text, newInvoiceItems);

                    newInvoiceItems = "";
                    isNewInv = false;
                }
                else
                {
                    mainLogic.UpdateInvoiceDetails(
                        txtInvNumber.Text,
                        invoiceDate,
                        txtInvCost.Text);
                }
                grpMain.IsEnabled = false;
                btnSearch.IsEnabled = true;
                btnItems.IsEnabled = true;

                PopulateInvoiceItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Save Invoice Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
        ////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////

        ////////////////////////////////////////////////////////////
        ////////////////////// ITEM SETTINGS ///////////////////////
        ////////////////////////////////////////////////////////////
        /// <summary>
        /// Updates the item cost textbox when a new item is selected from the combo box.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        public void cmbItemsChanged(
            object sender, SelectionChangedEventArgs e)
        {
            bool hasSelection = cmbItems.SelectedItem != null;
            btnAddItem.IsEnabled = hasSelection;

            // remove works from selected invoice DataGrid row
            btnRemoveItem.IsEnabled = true;

            // check selected item before accessing it
            if (cmbItems.SelectedItem is object selectedItem)
            {
                string itemDescription =
                    selectedItem.ToString() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(itemDescription))
                {
                    txtItemCost.Clear();
                    return;
                }

                string itemCode =
                    mainLogic.GetItemCode(itemDescription);

                string itemCost =
                    mainLogic.GetItemCost(itemCode);

                txtItemCost.Text = itemCost;
            }
            else
            {
                txtItemCost.Text = string.Empty;
            }
        }

        /// <summary>
        /// Adds the selected item to the invoice when the add item button is clicked.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        public void btnAddItem_Click(
            object sender, RoutedEventArgs e)
        {
            if (cmbItems.SelectedItem == null)
            {
                MessageBox.Show("Please select an item.");
                return;
            }

            // convert selected item to a valid description
            string itemDescription =
                cmbItems.SelectedItem?.ToString() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(itemDescription))
            {
                MessageBox.Show("Please select a valid item.");
                return;
            }

            string itemCode =
                mainLogic.GetItemCode(itemDescription);
            if (isNewInv)
            {
                newInvoiceItems += itemCode + "\n";
            }
            else
            {
                mainLogic.AddInvoiceItem(
                    txtInvNumber.Text,
                    itemCode,
                    txtItemCost.Text);
            }

            txtInvCost.Text = mainLogic.UpdateTotalCost(
                txtInvCost.Text,
                txtItemCost.Text,
                true);
            PopulateInvoiceItems();
        }

        /// <summary>
        /// Removes the selected item from the invoice when the remove item button is clicked.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        public void btnRemoveItem_Click(
            object sender, RoutedEventArgs e)
        {
            // remove highlighted invoice DataGrid row
            if (dgInvoiceItems.SelectedItem is not InvoiceItem selectedItem)
            {
                MessageBox.Show(
                    "Please select a row in Invoice Items to remove.");
                return;
            }

            try
            {
                if (isNewInv)
                {
                    // unsaved rows are stored in newline that matches DataGrid
                    int rowIndex = dgInvoiceItems.SelectedIndex;

                    List<string> codes = new List<string>(
                        newInvoiceItems.Split(
                            new[] { '\n' },
                            StringSplitOptions.RemoveEmptyEntries));

                    if (rowIndex < 0 || rowIndex >= codes.Count)
                    {
                        throw new Exception(
                            "The selected item could not be found.");
                    }

                    codes.RemoveAt(rowIndex);

                    newInvoiceItems = codes.Count == 0
                        ? ""
                        : string.Join("\n", codes) + "\n";
                }
                else
                {
                    if (!selectedItem.InvoiceItemID.HasValue)
                    {
                        throw new Exception(
                            "The selected invoice row has no ID.");
                    }
                    mainLogic.RemoveInvoiceItem(
                        selectedItem.InvoiceItemID.Value,
                        txtInvNumber.Text,
                        selectedItem.Cost);
                }
                txtInvCost.Text = mainLogic.UpdateTotalCost(
                    txtInvCost.Text,
                    selectedItem.Cost,
                    false);

                PopulateInvoiceItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Remove Item Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
        ////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////

        ////////////////////////////////////////////////////////////
        //////////////////// PRIVATE FUNCTIONS /////////////////////
        ////////////////////////////////////////////////////////////

        /// <summary>
        /// Populates the items combo box with all available items from the database.
        /// </summary>
        private void PopulateItemsComboBox()
        {
            cmbItems.Items.Clear();

            string items = mainLogic.GetAllItems();
            for (int i = 0; i < items.Split('\n').Length - 1; i++)
            {
                cmbItems.Items.Add(items.Split('\n')[i]);
            }

        }

        /// <summary>
        /// Retrieves the details of the selected invoice from the search window and populates the corresponding text boxes in the main window.
        /// </summary>
        public void PopulateInvoiceDetails()
        {
            // make sure that Search Window exists before accessing
            if (wndSearch == null)
            {
                MessageBox.Show("The Search Window has not been opened.");
                return;
            }

            int? invoiceNum = wndSearch.SelectedInvoiceNum;
            if (invoiceNum.HasValue)
            {
                string details =
                    mainLogic.GetInvoice(invoiceNum.Value.ToString());

                string[] detailLines = details.Split('\n');
                if (detailLines.Length >= 3)
                {
                    txtInvNumber.Text = detailLines[0];

                    if (DateTime.TryParse(
                        detailLines[1],
                        out DateTime invoiceDate))
                    {
                        txtInvDate.SelectedDate = invoiceDate;
                    }
                    txtInvCost.Text = detailLines[2];
                }
            }

            PopulateInvoiceItems();

        }

        /// <summary>
        /// Populates the invoice items data grid with the items associated with the selected invoice.
        /// </summary>
        private void PopulateInvoiceItems()
        {
            dgInvoiceItems.Items.Clear();
            if (isNewInv)
            {
                string[] newItems = newInvoiceItems.Split('\n');
                foreach (string itemCode in newItems)
                {
                    if (!string.IsNullOrWhiteSpace(itemCode))
                    {
                        string itemDescription =
                            mainLogic.GetItemDescription(itemCode);

                        string itemCost =
                            mainLogic.GetItemCost(itemCode);

                        InvoiceItem newItem = new InvoiceItem
                        {
                            ItemCode = itemCode,
                            Description = itemDescription,
                            Cost = itemCost
                        };
                        dgInvoiceItems.Items.Add(newItem);
                    }
                }
            }
            else if (int.TryParse(txtInvNumber.Text, out _))
            {
                List<InvoiceItem> items =
                    mainLogic.GetInvoiceItems(txtInvNumber.Text);

                foreach (InvoiceItem item in items)
                {
                    dgInvoiceItems.Items.Add(item);
                }
            }

        }

    }
}