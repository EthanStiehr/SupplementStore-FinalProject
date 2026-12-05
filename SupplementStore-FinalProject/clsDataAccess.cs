using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Reflection;
using System.Runtime.Versioning;

/// <summary>
/// Class used to access the database.
/// </summary>
[SupportedOSPlatform("windows")]
public class clsDataAccess
{
    /// <summary>
    /// Connection string to the database.
    /// </summary>
    private readonly string sConnectionString;

    /// <summary>
    /// Constructor that sets the connection string to the database
    /// </summary>
    public clsDataAccess()
    {
        sConnectionString =
            "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "SupplementStore.accdb") + ";";
    }

    /// <summary>
        /// This method takes an SQL statment that is passed in and executes it.  The resulting values
        /// are returned in a DataSet.  The number of rows returned from the query will be put into
        /// the reference parameter iRetVal.
    /// </summary>
    /// <param name="sSQL">The SQL statement to be executed.</param>
    /// <param name="iRetVal">Reference parameter that returns the number of selected rows.</param>
    /// <returns>Returns a DataSet that contains the data from the SQL statement.</returns>
    public DataSet ExecuteSQLStatement(string sSQL, ref int iRetVal)
    {
        try
        {
            //Create a new DataSet
            DataSet ds = new DataSet();

            using (OleDbConnection conn =
                new OleDbConnection(sConnectionString))
            {
                using (OleDbDataAdapter adapter =
                    new OleDbDataAdapter())
                {

                    //Open the connection to the database
                    conn.Open();

                    //Add the information for the SelectCommand using the SQL statement and the connection object
                    using (OleDbCommand command =
                        new OleDbCommand(sSQL, conn))
                    {
                        command.CommandTimeout = 0;
                        adapter.SelectCommand = command;

                        //Fill up the DataSet with data
                        adapter.Fill(ds);
                    }
                }

                //Set the number of values returned
                iRetVal = ds.Tables.Count > 0
                    ? ds.Tables[0].Rows.Count
                    : 0;

                //return the DataSet
                return ds;
            }
        }
        catch (Exception ex)
        {
            throw new Exception(
                "clsDataAccess.ExecuteSQLStatement -> " +
                ex.Message, ex);
        }
    }

    /// <summary>
        /// This method takes an SQL statment that is passed in and executes it.  The resulting single 
        /// value is returned.
    /// </summary>
    /// <param name="sSQL">The SQL statement to be executed.</param>
    /// <returns>Returns a string from the scalar SQL statement.</returns>
    public string ExecuteScalarSQL(string sSQL)
    {
        try
        {
            //Holds the return value
            object? obj;

            using (OleDbConnection conn =
                new OleDbConnection(sConnectionString))
            {
                using (OleDbCommand command =
                    new OleDbCommand(sSQL, conn))
                {

                    //Open the connection to the database
                    conn.Open();

                    //Add the information for the SelectCommand using the SQL statement and the connection object
                    command.CommandTimeout = 0;

                    //Execute the scalar SQL statement
                    obj = command.ExecuteScalar();
                }
            }

            //See if the object is null
            if (obj == null || obj == DBNull.Value)
            {
                //Return a blank
                return "";
            }
            else
            {
                //Return the value
                return obj.ToString() ?? "";
            }
        }
        catch (Exception ex)
        {
            throw new Exception(
                "clsDataAccess.ExecuteScalarSQL -> " +
                ex.Message, ex);
        }
    }

    /// <summary>
    /// executes line item change and its matching total updates
    /// both statements must change one row or is not committed
    /// </summary>
    /// <param name="firstSql">insert or delete an invoice line</param>
    /// <param name="secondSql">matching total update on parent invoice</param>
    public void ExecuteInvoiceChange(
        string firstSql,
        string secondSql)
    {
        try
        {
            using (OleDbConnection conn =
                new OleDbConnection(sConnectionString))
            {
                conn.Open();

                using (OleDbTransaction transaction =
                    conn.BeginTransaction())
                {
                    try
                    {
                        using (OleDbCommand first =
                            new OleDbCommand(firstSql, conn, transaction))
                        using (OleDbCommand second =
                            new OleDbCommand(secondSql, conn, transaction))
                        {
                            if (first.ExecuteNonQuery() != 1 ||
                                second.ExecuteNonQuery() != 1)
                            {
                                throw new Exception(
                                    "The invoice item or invoice was not found.");
                            }
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception(
                "clsDataAccess.ExecuteInvoiceChange -> " +
                ex.Message, ex);
        }
    }

    /// <summary>
    /// This method takes an SQL statment that is a non query and executes it.
    /// </summary>
    /// <param name="sSQL">The SQL statement to be executed.</param>
    /// <returns>Returns the number of rows affected by the SQL statement.</returns>
    public int ExecuteNonQuery(string sSQL)
    {
        try
        {
            //Number of rows affected
            int iNumRows;

            using (OleDbConnection conn =
                new OleDbConnection(sConnectionString))
            {
                //Open the connection to the database
                conn.Open();

                //Add the information for the SelectCommand using the SQL statement and the connection object
                using (OleDbCommand cmd =
                    new OleDbCommand(sSQL, conn))
                {
                    cmd.CommandTimeout = 0;

                    //Execute the non query SQL statement
                    iNumRows = cmd.ExecuteNonQuery();
                }
            }

            //return the number of rows affected
            return iNumRows;
        }
        catch (Exception ex)
        {
            throw new Exception(
                "clsDataAccess.ExecuteNonQuery -> " +
                ex.Message, ex);
        }
    }
}