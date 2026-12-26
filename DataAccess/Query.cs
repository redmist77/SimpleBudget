using System.Data.SqlClient;
using System.IO;
using System.Linq;
using DataAccess.Properties;

namespace DataAccess
{
    using System;
    using System.Globalization;

    public static class Query
    {
        public static void RecalculateBalances()
        {
            using (DataClassesDataContext db = new DataClassesDataContext())
            {
                db.Connection.Open();
                const string SqlCommand = "UPDATE t set CalcBalance = (select sum(Credit) - sum(Debit) from Transactions where DateOfTrans < t.DateOfTrans or (DateOfTrans = t.DateOfTrans and TransID <= t.TransID)) from Transactions t";
                db.ExecuteCommand(SqlCommand);
            }
        }

        public static bool RecurringTransactionExists(string description)
        {
            using (DataClassesDataContext db = new DataClassesDataContext())
            {
                return
                    db.Transactions.Where(f => f.IsActual == false).Count(f => f.Description == description) > 1;
            }
        }

        public static void InsertRecurringTransaction(IRecurringTransaction recurringTransaction)
        {
            string startDate = recurringTransaction.StartDateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string sqlCmd;
            switch (recurringTransaction.IntervalType)
            {
                case IntervalType.Weekly:
                    sqlCmd = string.Format("INSERT INTO Transactions SELECT ActualDate,{0},{1},0,'{2}',0 FROM DayList WHERE [DayOfWeek] = DATENAME(dw,'{3}') AND ActualDate >= '{3}'", recurringTransaction.Credit, recurringTransaction.Debit, recurringTransaction.Description, startDate);
                    break;
                case IntervalType.Fortnightly:
                    sqlCmd = string.Format("DECLARE @interval as int = {0};DECLARE @std as int = (select CAST(CAST('{1}' as datetime) as int) % @interval);INSERT INTO Transactions SELECT ActualDate,{2},{3},0,'{4}',0 FROM DayList WHERE CAST(ActualDate as int) % @interval - @std = 0 AND ActualDate >= '{1}'",14, startDate, recurringTransaction.Credit, recurringTransaction.Debit,recurringTransaction.Description);
                    break;
                case IntervalType.Monthly:
                    sqlCmd = string.Format("INSERT INTO Transactions SELECT ActualDate,{0},{1},0,'{2}',0 FROM DayList WHERE [DayOfMonth] = DAY('{3}') AND ActualDate >= '{3}'", recurringTransaction.Credit, recurringTransaction.Debit, recurringTransaction.Description, startDate);
                    break;
                case IntervalType.Quarterly:
                    sqlCmd = string.Format("INSERT INTO Transactions SELECT ActualDate,{0},{1},0,'{2}',0 FROM DayList WHERE [DayOfMonth] = DAY('{3}') AND (Month(ActualDate) - MONTH('{3}')) % 3 = 0 AND ActualDate >= '{3}'", recurringTransaction.Credit, recurringTransaction.Debit, recurringTransaction.Description, startDate);
                    break;
                case IntervalType.Biannual:
                    sqlCmd = string.Format("INSERT INTO Transactions SELECT ActualDate,{0},{1},0,'{2}',0 FROM DayList WHERE [DayOfMonth] = DAY('{3}') AND (Month(ActualDate) - MONTH('{3}')) % 6 = 0 AND ActualDate >= '{3}'", recurringTransaction.Credit, recurringTransaction.Debit, recurringTransaction.Description, startDate);
                    break;
                case IntervalType.Yearly:
                    sqlCmd = string.Format("INSERT INTO Transactions SELECT ActualDate,{0},{1},0,'{2}',0 FROM DayList WHERE [DayOfMonth] = DAY('{3}') AND MonthName = DATENAME(m,'{3}') AND ActualDate >= '{3}'", recurringTransaction.Credit, recurringTransaction.Debit, recurringTransaction.Description, startDate);
                    break;
                case IntervalType.DayInterval:
                    sqlCmd = string.Format("DECLARE @interval as int = {0};DECLARE @std as int = (select CAST(CAST('{1}' as datetime) as int) % @interval);INSERT INTO Transactions SELECT ActualDate,{2},{3},0,'{4}',0 FROM DayList WHERE CAST(ActualDate as int) % @interval - @std = 0 AND ActualDate >= '{1}'",recurringTransaction.IntervalDays, startDate, recurringTransaction.Credit, recurringTransaction.Debit,recurringTransaction.Description);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            using (DataClassesDataContext db = new DataClassesDataContext())
            {
                db.Connection.Open();
                db.ExecuteCommand(sqlCmd);
            }
        }

        public static bool IsRecurringTransaction(int selectedID)
        {
            using (DataClassesDataContext db = new DataClassesDataContext())
            {
                Transaction firstOrDefault = db.Transactions.FirstOrDefault(f => f.TransID == selectedID);
                return firstOrDefault != null && firstOrDefault.IsActual == false;
            }
        }

        public static void DeleteByDescription(string description)
        {
            using (DataClassesDataContext db = new DataClassesDataContext())
            {
                db.Connection.Open();
                db.ExecuteCommand("DELETE FROM Transactions WHERE IsActual = 0 AND [Description] = '" + description + "'");
            }
        }

        public static void DeleteByID(int transID)
        {
            using (DataClassesDataContext db = new DataClassesDataContext())
            {
                Transaction firstOrDefault = db.Transactions.FirstOrDefault(f => f.TransID == transID);
                if (firstOrDefault == null) return;
                db.Transactions.DeleteOnSubmit(firstOrDefault);
                db.SubmitChanges();
            }
        }
    
        /// <summary>
        /// Detach a database from LocalDB. This MUST be done prior to deleting it. It must also be done after a inadvertent (or ill advised) manual delete.
        /// </summary>
        /// <param name="dbName">The NAME of the database, not its filename.</param>
        /// <remarks></remarks>
        public static void DetachDatabase(string dbName)
        {
            try
            {
                // Close the connection to the database.
                // myViewModel.CloseDatabase()

                // Connect to the MASTER database in order to excute the detach command on it.
                string connectionString = Settings.Default.FinConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand cmd = connection.CreateCommand();
                    // --Before the database file can be detached from code the workaround below has to be applied.
                    // http://gunnalag.wordpress.com/2012/02/27/fix-cannot-detach-the-database-dbname-because-it-is-currently-in-use-microsoft-sql-server-error-3703/
                    cmd.CommandText = string.Format("ALTER DATABASE [{0}] SET OFFLINE WITH ROLLBACK IMMEDIATE", dbName);
                    cmd.ExecuteNonQuery();
                    // --
                    // --Now detach
                    cmd.CommandText = string.Format("exec sp_detach_db '{0}'", dbName);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.Write(ex.ToString());    
            }
        }
    }
}
