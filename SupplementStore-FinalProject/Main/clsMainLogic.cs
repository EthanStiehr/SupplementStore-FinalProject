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
                    retString += "$" + ds.Tables[0].Rows[0]["TotalCharge"].ToString() + "\n";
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

        public void RemoveInvoiceItem(string invoiceNum, string itemCode)
        {
            try
            {
                db = new clsDataAccess();
                int iRetVal = 0;
                string sSql = sql.GetInvoiceItemCode(invoiceNum, itemCode);
                ds = db.ExecuteSQLStatement(sSql, ref iRetVal);
                sSql = sql.DeleteInvoiceItem(ds.Tables[0].Rows[0]["InvoiceItem"].ToString());
                db.ExecuteNonQuery(sSql);
            }
            catch (Exception)
            {
                throw;
            }
        }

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

        public string UpdateTotalCost(string currentTotal, string itemCost, bool isAdding)
        {
            try
            {
                decimal currentTotalDecimal;
                try { currentTotalDecimal = decimal.Parse(currentTotal); }
                catch(FormatException)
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


        public string GetInvoiceTotal(string invoiceNum)
        {
            try
            {
                db = new clsDataAccess();
                int iRetVal = 0;
                string sSql = sql.GetInvoiceTotal(invoiceNum);
                ds = db.ExecuteSQLStatement(sSql, ref iRetVal);
                if (iRetVal > 0)
                {
                    return ds.Tables[0].Rows[0]["TotalCharge"].ToString();
                }
                else
                {
                    throw new Exception("Invoice total not found for the given invoice number.");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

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

    }


    public class InvoiceItem
    {
        public string ItemCode { get; set; }
        public string Description { get; set; }
        public string Cost { get; set; }
    }
}