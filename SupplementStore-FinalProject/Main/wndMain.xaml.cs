using SupplementStore_FinalProject.Items;
using SupplementStore_FinalProject.Search;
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
        wndSearch wndSearch;
        wndItems wndItems;
        clsMainLogic mainLogic;

        private bool isNewInv = false;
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

            PopulateInvoiceDetails();
            PopulateItemsComboBox();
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

            PopulateItemsComboBox();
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
            txtInvNumber.Text = "TBD";
            txtInvCost.Text = "$0.00";
            grpMain.IsEnabled = true;
            isNewInv = true;
        }

        /// <summary>
        /// Handles the click event for the edit invoice button.
        /// Allows edit to the invoice details by enabling the input fields.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        public void btnEditInv_Click(object sender, RoutedEventArgs e)
        {
            grpMain.IsEnabled = true;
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

            string invoiceDate = $"#{txtInvDate.SelectedDate.Value:MM/dd/yyyy}#";

            if(isNewInv)
            {
                mainLogic.CreateNewInvoice(invoiceDate, txtInvCost.Text);
                isNewInv = false;
            }
            else
            {
                mainLogic.UpdateInvoiceDetails(txtInvNumber.Text, invoiceDate, txtInvCost.Text);
            }
            grpMain.IsEnabled = false;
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
        public void cmbItemsChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelection = cmbItems.SelectedItem != null;
            btnAddItem.IsEnabled = hasSelection;
            btnRemoveItem.IsEnabled = hasSelection;

            if (hasSelection)
            {
                string itemDescription = cmbItems.SelectedItem.ToString();
                string itemCode = mainLogic.GetItemCode(itemDescription);
                string itemCost = mainLogic.GetItemCost(itemCode);
                txtItemCost.Text = itemCost;
            }
            else
            {
                txtItemCost.Text = string.Empty;
            }
        }

        public void btnAddItem_Click(object sender, RoutedEventArgs e)
        {
            // If adding items to a NEW invoice, it craches because the invoce number in "TBD"

            if (cmbItems.SelectedItem == null)
            {
                MessageBox.Show("Please select an item.");
                return;
            }

            string itemCode = mainLogic.GetItemCode(cmbItems.SelectedItem.ToString());
            mainLogic.AddInvoiceItem(txtInvNumber.Text, itemCode, txtItemCost.Text);
            txtInvCost.Text = mainLogic.UpdateTotalCost(txtInvCost.Text, txtItemCost.Text, true);
            PopulateInvoiceItems();
        }

        public void btnRemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (cmbItems.SelectedItem == null)
            {
                MessageBox.Show("Please select an item.");
                return;
            }

            string itemCode = mainLogic.GetItemCode(cmbItems.SelectedItem.ToString());
            mainLogic.RemoveInvoiceItem(txtInvNumber.Text, itemCode);
            txtInvCost.Text = mainLogic.UpdateTotalCost(txtInvCost.Text, txtItemCost.Text, false);
            PopulateInvoiceItems();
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
            int? invoiceNum = wndSearch.SelectedInvoiceNum;
            if(invoiceNum.HasValue)
            {
                string details = mainLogic.GetInvoice(invoiceNum.Value.ToString());
                string[] detailLines = details.Split('\n');
                if (detailLines.Length >= 3)
                {
                    txtInvNumber.Text = detailLines[0];
                    if (DateTime.TryParse(detailLines[1], out DateTime invoiceDate))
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
            int? invoiceNum = wndSearch.SelectedInvoiceNum;
            if (invoiceNum.HasValue)
            {
                List<InvoiceItem> items = mainLogic.GetInvoiceItems(invoiceNum.Value.ToString());
                dgInvoiceItems.Items.Clear();
                foreach (InvoiceItem item in items)
                {
                    dgInvoiceItems.Items.Add(item);
                }
            }
        }

        // should allow the user to create new invoices.

        // If a new invoice is created.
        // An invoice date will be assigned by the user. Items
        // may be deleted from the list. A running total of the cost
        // of all items should be displayed as items are entered or
        // deleted.

        // Once all the items are entered the user can save the
        // invoice.Once the Invoice is saved, query the max invoice
        // number from the database, to display for the invoice number
        // (for our project, this will work, since the last inserted
        // invoice, will be the max).  This will lock the data in the
        // invoice for viewing only.From here the user may choose to
        // Edit the Invoice.

        /*

        - When I create a new invoice, the total charge updates in the search screen 
        becasue it is being saved to the db.

        - Main window does not has business logic behind the UI.

        - When creating an invoice, the Invoice number should be given

        */

    }
}