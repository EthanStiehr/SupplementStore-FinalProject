using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Text;

namespace SupplementStore_FinalProject
{
    /// <summary>
    /// Holds business logic for "Main Window"
    /// </summary>
    public class clsMainLogic
    {
        clsDataAccess db;
        DataSet ds;
        private readonly clsMainSQL sql = new clsMainSQL();


        ////////////////////////////////////////////////////////////
        ///////////////////// INVOICE COMMANDS /////////////////////
        ////////////////////////////////////////////////////////////
        
        /// <summary>
        /// Gets the details of an invoice by invoice number
        /// </summary>
        /// <param name="invoiceNum">The invoice number</param>
        /// <returns>The invoice details</returns>
        public string GetInvoice(string invoiceNum)
        {
            try
            {
                db = new clsDataAccess();
                ds = new DataSet();
                int iRetVal = 0;
                string retString = "";
                string sSql = sql.SelectInvoice(invoiceNum);
                ds = db.ExecuteSQLStatement(sSql, ref iRetVal);
                if (iRetVal > 0)
                {
                    retString += ds.Tables[0].Rows[0]["InvoiceNum"].ToString() + "\n";
                    retString += ds.Tables[0].Rows[0]["InvoiceDate"].ToString() + "\n";
                    retString += ds.Tables[0].Rows[0]["TotalCharge"].ToString() + "\n";
                }
                else
                {
                    throw new Exception("Invoice not found.");
                }
                return retString;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Creates a new invoice with the given date and total charge
        /// </summary>
        /// <param name="invoiceDate">The invoice date</param>
        /// <param name="totalCharge">The total charge</param>
        public void CreateNewInvoice(string invoiceDate, string totalCharge)
        {
            try
            {
                decimal totalChargeDecimal;
                try { totalChargeDecimal = decimal.Parse(totalCharge); }
                catch (FormatException)
                {
                    totalChargeDecimal = decimal.Parse(totalCharge.Substring(1));
                }
                db = new clsDataAccess();
                string sSql = sql.InsertInvoice(invoiceDate, totalCharge);
                db.ExecuteNonQuery(sSql);

            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Updates the details of an existing invoice
        /// </summary>
        /// <param name="invoiceNum">The invoice number</param>
        /// <param name="invoiceDate">The invoice date</param>
        /// <param name="totalCharge">The total charge</param>
        public void UpdateInvoiceDetails(string invoiceNum, string invoiceDate, string totalCharge)
        {
            try
            {
                decimal totalChargeDecimal;
                try { totalChargeDecimal = decimal.Parse(totalCharge); }
                catch (FormatException)
                {
                    totalChargeDecimal = decimal.Parse(totalCharge.Substring(1));
                }
                db = new clsDataAccess();
                string sSql = sql.UpdateInvoice(invoiceNum, invoiceDate, totalChargeDecimal.ToString());
                db.ExecuteNonQuery(sSql);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Retrieves the maximum invoice number from the database
        /// </summary>
        /// <returns>The maximum invoice number</returns>
        public string GetMaxInvoiceNum()
        {
            try
            {
                db = new clsDataAccess();
                ds = new DataSet();
                int iRetVal = 0;
                string sSql = sql.GetMaxInvoiceNum();
                ds = db.ExecuteSQLStatement(sSql, ref iRetVal);
                return ds.Tables[0].Rows[0]["Expr1000"].ToString();
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Saves invoice items after creating a new invoice
        /// </summary>
        /// <param name="invoiceNum">The invoice number</param>
        /// <param name="newInvoiceItems">The new invoice items</param>
        public void SaveNewInvoiceItems(string invoiceNum, string newInvoiceItems)
        {
            try
            {
                db = new clsDataAccess();
                string[] itemCodes = newInvoiceItems.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string itemCode in itemCodes)
                {
                    string itemCost = GetItemCost(itemCode);
                    string sSql = sql.InsertInvoiceItem(invoiceNum, itemCode, itemCost);
                    db.ExecuteNonQuery(sSql);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        ////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////

        ////////////////////////////////////////////////////////////
        ////////////////////// ITEM COMMANDS ///////////////////////
        ////////////////////////////////////////////////////////////
        
        /// <summary>
        /// Gets a list of all items
        /// </summary>
        /// <returns>A string containing all item descriptions</returns>
        public string GetAllItems()
        {
            try
            {
                db = new clsDataAccess();
                ds = new DataSet();
                int iRetVal = 0;
                string retString = "";
                string sSql = sql.SelectAllItems();
                ds = db.ExecuteSQLStatement(sSql, ref iRetVal);
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    retString += row["ItemDescription"].ToString() + "\n";
                }
                return retString;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Adds an item to an invoice
        /// </summary>
        /// <param name="invoiceNum">The invoice number</param>
        /// <param name="itemCode">The item code</param>
        /// <param name="itemCost">The item cost</param>
        public void AddInvoiceItem(string invoiceNum, string itemCode, string itemCost)
        {
            try
            {
                db = new clsDataAccess();
                string sSql = sql.InsertInvoiceItem(invoiceNum, itemCode, itemCost);
                db.ExecuteNonQuery(sSql);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Removes an item from an invoice
        /// </summary>
        /// <param name="invoiceNum">The invoice number</param>
        /// <param name="itemCode">The item code</param>
        public void RemoveInvoiceItem(string invoiceNum, string itemCode)
        {
            try
            {
                db = new clsDataAccess();
                int iRetVal = 0;
                string sSql = sql.GetInvoiceItemCode(invoiceNum, itemCode);
                ds = db.ExecuteSQLStatement(sSql, ref iRetVal);
                sSql = sql.DeleteInvoiceItem(ds.Tables[0].Rows[0]["InvoiceItemID"].ToString());
                db.ExecuteNonQuery(sSql);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Updates the total cost of an invoice after adding or removing an item
        /// </summary>
        /// <param name="currentTotal">The current total cost</param>
        /// <param name="itemCost">The cost of the item being added or removed</param>
        /// <param name="isAdding">Indicates whether an item is being added (true) or removed (false)</param>
        /// <returns>The updated total cost</returns>
        public string UpdateTotalCost(string currentTotal, string itemCost, bool isAdding)
        {
            try
            {
                decimal currentTotalDecimal;
                try { currentTotalDecimal = decimal.Parse(currentTotal); }
                catch (FormatException)
                {
                    currentTotalDecimal = decimal.Parse(currentTotal.Substring(1));
                }
                decimal itemCostDecimal = decimal.Parse(itemCost);
                if (isAdding)
                {
                    currentTotalDecimal += itemCostDecimal;
                }
                else
                {
                    currentTotalDecimal -= itemCostDecimal;
                }
                return currentTotalDecimal.ToString("F2");
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Retrieves the list of items associated with a specific invoice number
        /// </summary>
        /// <param name="invoiceNum">The invoice number</param>
        /// <returns>A list of invoice items</returns>
        public List<InvoiceItem> GetInvoiceItems(string invoiceNum)
        {
            try
            {
                db = new clsDataAccess();
                int iRetVal = 0;
                string sSql = sql.GetInvoiceItems(invoiceNum);
                ds = db.ExecuteSQLStatement(sSql, ref iRetVal);
                List<InvoiceItem> invoiceItems = new List<InvoiceItem>();
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    invoiceItems.Add(new InvoiceItem
                    {
                        ItemCode = row["ItemCode"].ToString(),
                        Description = row["ItemDescription"].ToString(),
                        Cost = row["ItemCost"].ToString()
                    });
                }
                return invoiceItems;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Retrieves the item code for a given item description
        /// </summary>
        /// <param name="itemDescription">The item description</param>
        /// <returns>The item code</returns>
        public string GetItemCode(string itemDescription)
        {
            try
            {
                db = new clsDataAccess();
                int iRetVal = 0;
                string sSql = sql.GetItemCode(itemDescription);
                ds = db.ExecuteSQLStatement(sSql, ref iRetVal);
                if (iRetVal > 0)
                {
                    return ds.Tables[0].Rows[0]["ItemCode"].ToString();
                }
                else
                {
                    throw new Exception("Item code not found for the given item description.");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Retrieves the item description for a given item code
        /// </summary>
        /// <param name="itemCode">The item code</param>
        /// <returns>The item description</returns>
        public string GetItemDescription(string itemCode)
        {
            try
            {
                db = new clsDataAccess();
                ds = new DataSet();
                int iRetVal = 0;
                string retString = "";
                string sSql = sql.GetItemDescription(itemCode);
                ds = db.ExecuteSQLStatement(sSql, ref iRetVal);
                if (iRetVal > 0)
                {
                    retString += ds.Tables[0].Rows[0]["ItemDescription"].ToString() + "\n";
                }
                else
                {
                    throw new Exception("Item description not found for the given item code.");
                }
                return retString;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Retrieves the cost of an item for a given item code
        /// </summary>
        /// <param name="itemCode">The item code</param>
        /// <returns>The item cost</returns>
        public string GetItemCost(string itemCode)
        {
            try
            {
                db = new clsDataAccess();
                int iRetVal = 0;
                string sSql = sql.GetItemCost(itemCode);
                ds = db.ExecuteSQLStatement(sSql, ref iRetVal);
                if (iRetVal > 0)
                {
                    return ds.Tables[0].Rows[0]["ItemCost"].ToString();
                }
                else
                {
                    throw new Exception("Item cost not found for the given item code.");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        ////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////

    }

    /// <summary>
    /// Represents an item in the invoice
    /// </summary>
    public class InvoiceItem
    {
        public string ItemCode { get; set; }
        public string Description { get; set; }
        public string Cost { get; set; }
    }
}