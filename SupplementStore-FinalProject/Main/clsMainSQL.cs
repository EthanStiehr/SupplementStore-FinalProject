namespace SupplementStore_FinalProject
{
    /// <summary>
    /// Holds SQL statements for "Main Window"
    /// </summary>
    public class clsMainSQL
    {
        ////////////////////////////////////////////////////////////
        //////////////////// INVOICE STATEMENTS ////////////////////
        ////////////////////////////////////////////////////////////

        /// <summary>
        /// Inserts new invoice
        /// </summary>
        public string InsertInvoice(string invoiceDate, string totalCharge)
        {
            return "INSERT INTO Invoices " +
                   "(InvoiceDate, TotalCharge) " +
                   "VALUES (" + invoiceDate + ", " + totalCharge + ")";
        }

        /// <summary>
        /// Selects invoice by invoice number
        /// </summary>
        public string SelectInvoice(string invoiceNum)
        {
            return "SELECT InvoiceNum, InvoiceDate, TotalCharge " +
                   "FROM Invoices WHERE InvoiceNum = " + invoiceNum;
        }

        /// <summary>
        /// Updates invoice by invoice number
        /// </summary>
        public string UpdateInvoice(string invoiceNum, string invoiceDate, string totalCharge)
        {
            return "UPDATE Invoices SET InvoiceDate =" + invoiceDate + ", " +
                   "TotalCharge = " + totalCharge + " WHERE InvoiceNum = " + invoiceNum;
        }

        /// <summary>
        /// Gets the maximum invoice number from the Invoices table
        /// </summary>
        public string GetMaxInvoiceNum()
        {
            return "SELECT MAX(InvoiceNum) FROM Invoices";
        }

        ////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////

        ////////////////////////////////////////////////////////////
        ///////////////////// ITEM STATEMENTS //////////////////////
        ////////////////////////////////////////////////////////////

        /// <summary>
        /// Selects all items ordered by item code
        /// </summary>
        public string SelectAllItems()
        {
            return "SELECT ItemCode, ItemDescription, ItemCost " +
                   "FROM Items ORDER BY ItemCode";
        }

        /// <summary>
        /// Inserts new invoice item
        /// </summary>
        public string InsertInvoiceItem(string invoiceNum, string itemCode, string itemCost)
        {
            return "INSERT INTO InvoiceItems " +
                   "(InvoiceNum, ItemCode, ItemCost) " +
                   "VALUES (" + invoiceNum + ", '" + itemCode + "', " + itemCost + ")";
        }

        /// <summary>
        /// Deletes invoice item
        /// </summary>
        public string DeleteInvoiceItem(string invoiceItem)
        {
            return "DELETE FROM InvoiceItems WHERE InvoiceItemID = " + invoiceItem;
        }

        /// <summary>
        /// updates existing invoice's stored total after a line is added or removed
        /// </summary>
        public string AdjustInvoiceTotal(string invoiceNum, string amount, bool isAdding)
        {
            string operation = isAdding ? "+" : "-";

            return "UPDATE Invoices SET TotalCharge = TotalCharge " +
                   operation + " " + amount + " WHERE InvoiceNum = " + invoiceNum;
        }

        /// <summary>
        /// Gets the cost of an item for a given item code
        /// </summary>
        public string GetItemCost(string itemCode)
        {
            return "SELECT ItemCost FROM Items WHERE ItemCode = '" + itemCode + "'";
        }

        /// <summary>
        /// Gets the items for a given invoice number
        /// </summary>
        public string GetInvoiceItems(string invoiceNum)
        {
            return "SELECT i.InvoiceItemID, i.ItemCode, it.ItemDescription, i.ItemCost " +
                   "FROM InvoiceItems i " +
                   "INNER JOIN Items it ON i.ItemCode = it.ItemCode " +
                   "WHERE i.InvoiceNum = " + invoiceNum;
        }

        /// <summary>
        /// Gets the item code for a given item description
        /// </summary>
        public string GetItemCode(string itemDescription)
        {
            return "SELECT ItemCode FROM Items WHERE ItemDescription = '" + itemDescription + "'";
        }

        /// <summary>
        /// Gets the item description for a given item code
        /// </summary>
        public string GetItemDescription(string itemCode)
        {
            return "SELECT ItemDescription FROM Items WHERE ItemCode = '" + itemCode + "'";
        }

        /// <summary>
        /// Gets the invoice item code for a given invoice number and item code
        /// </summary>
        public string GetInvoiceItemCode(string invoiceNum, string itemCode)
        {
            return "SELECT TOP 1 InvoiceItemID FROM InvoiceItems WHERE InvoiceNum = " +
                   invoiceNum + " AND ItemCode = '" + itemCode + "'";
        }

        ////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////
        
    }
}