namespace SupplementStore_FinalProject.Items
{
    /// <summary>
    /// holds SQL statements for "Items Window"
    /// business logic and database execution are handled in clsItemsLogic
    /// </summary>
    public class clsItemsSQL
    {
        /// <summary>
        /// selects supplements ordered by item code
        /// </summary>
        /// <returns>SQL statement = retrieve all items</returns>
        public string SelectAllItems()
        {
            return "SELECT ItemCode, ItemDescription, ItemCost " +
                   "FROM Items ORDER BY ItemCode";
        }

        /// <summary>
        /// inserts new supplement
        /// </summary>
        /// <returns>SQL INSERT statement</returns>
        public string InsertItem()
        {
            return "INSERT INTO Items " +
                   "(ItemCode, ItemDescription, ItemCost) " +
                   "VALUES (?, ?, ?)";
        }

        /// <summary>
        /// updates supplement's desc and cost
        /// PK cannot be changed
        /// </summary>
        /// <returns>SQL UPDATE statement</returns>
        public string UpdateItem()
        {
            return "UPDATE Items " +
                   "SET ItemDescription = ?, ItemCost = ? " +
                   "WHERE ItemCode = ?";
        }

        /// <summary>
        /// delete supplement by item code
        /// </summary>
        /// <returns>SQL DELETE statement</returns>
        public string DeleteItem()
        {
            return "DELETE FROM Items WHERE ItemCode = ?";
        }

        /// <summary>
        /// selects invoices containing a supplement
        /// </summary>
        /// <returns>SQL statement for invoices using an item</returns>
        public string SelectItemInvoices()
        {
            return "SELECT DISTINCT InvoiceNum " +
                   "FROM InvoiceItems " +
                   "WHERE ItemCode = ? " +
                   "ORDER BY InvoiceNum";
        }

        /// <summary>
        /// checks if an item code is a dupe using item code
        /// </summary>
        /// <returns>SQL statement counts matching items</returns>
        public string ItemExists()
        {
            return "SELECT COUNT(*) " +
                   "FROM Items WHERE ItemCode = ?";
        }
    }
}