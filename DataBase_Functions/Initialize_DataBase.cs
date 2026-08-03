using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Billing.DataBase_Functions
{
	internal class Initialize_DataBase
	{
		//functions
		public static bool CheckDatabaseExists(SqlConnection tmpConn, string databaseName)
		{
			string sqlCreateDBQuery;
			bool result = false;

			try
			{
				tmpConn = new SqlConnection("server=(local)\\SQLEXPRESS;Trusted_Connection=yes");

				sqlCreateDBQuery = string.Format("SELECT database_id FROM sys.databases WHERE Name = '{0}'", databaseName);


				using (tmpConn)
				{
					using (SqlCommand sqlCmd = new SqlCommand(sqlCreateDBQuery, tmpConn))
					{
						tmpConn.Open();

						object resultObj = sqlCmd.ExecuteScalar();

						int databaseID = 0;

						if (resultObj != null)
						{
							int.TryParse(resultObj.ToString(), out databaseID);
						}

						tmpConn.Close();

						result = (databaseID > 0);
					}
				}
			}
			catch (Exception)
			{
				result = false;
			}

			return result;
		}
		//ends

		//database creation starts
		public static void Initialize()
		{
			SqlConnection con1 = new SqlConnection("Data Source=.\\sqlexpress;Integrated Security=True");

			if (!CheckDatabaseExists(con1, "BillingData"))
			{
				String str;
				SqlConnection myConn = new SqlConnection("Server=.\\sqlexpress;Integrated security=SSPI;database=master");
				str = "CREATE DATABASE BillingData ON PRIMARY " +
				 "(NAME = BillingData_Data, " +
				 "FILENAME = 'D:\\BillingDataData.mdf', " +
				 "SIZE = 50MB, MAXSIZE = 100MB, FILEGROWTH = 10%)" +
				 "LOG ON (NAME = BillingData_Log, " +
				 "FILENAME = 'D:\\BillingDataLog.ldf', " +
				 "SIZE = 100MB, " +
				 "MAXSIZE = 500MB, " +
				 "FILEGROWTH = 10%)";

				SqlCommand myCommand = new SqlCommand(str, myConn);
				try
				{
					myConn.Open();
					myCommand.ExecuteNonQuery();
					Console.WriteLine("DataBase is Created Successfully", "MyProgram");
				}
				catch (System.Exception ex)
				{
					Console.WriteLine(ex.ToString(), "MyProgram");
				}
				finally
				{
					if (myConn.State == ConnectionState.Open)
					{
						myConn.Close();
					}
				}
			}
			//database creation ends

			//after creating
			//1
			SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

			connection.Open();
			using (SqlCommand cmd = new SqlCommand("IF object_id('Cus_mas') is null CREATE TABLE Cus_mas(CustomerNo nvarchar(20), name nvarchar(100), address nvarchar(100), city nvarchar(50), GSTIN nvarchar(50), Date nvarchar(10), CustomerState nvarchar(40), StateCode nvarchar(5))", connection))
			{
				cmd.ExecuteNonQuery();
			}

			//2
			using (SqlCommand cmd = new SqlCommand("IF object_id('Item_mas') is null CREATE TABLE Item_mas(itemcode nvarchar(20), name nvarchar(50), subname nvarchar(50), rate1 nvarchar(50), weight1 nvarchar(50), listno nvarchar(10))", connection))
			{
				cmd.ExecuteNonQuery();
			}

			//3
			using (SqlCommand cmd = new SqlCommand("IF object_id('listnumber') is null CREATE TABLE listnumber(listno nvarchar(10))", connection))
			{
				cmd.ExecuteNonQuery();
			}

			//4
			using (SqlCommand cmd = new SqlCommand(@"IF object_id('Retail') is null CREATE TABLE Retail(billno nvarchar(10), billdate date, customerno varchar(50), customername nvarchar(100), customeraddress nvarchar(100), customercity nvarchar(100), customergstin nvarchar(50), customerdate nvarchar(20), customerstate nvarchar(50), customerstatecode nvarchar(50), listno nvarchar(20), transportname nvarchar(100), destination nvarchar(100), freight nvarchar(50), l_r_no nvarchar(50), transportdate nvarchar(20), p_mark nvarchar(50), hsn_code nvarchar(50), total_weight nvarchar(50), e_r_n_no nvarchar(50), total_qty nvarchar(50), page_total nvarchar(50), total_of_pages nvarchar(100), discount nvarchar(50), discount_amount nvarchar(50), cgst nvarchar(50), cgst_amount nvarchar(50), sgst nvarchar(50), sgst_amount nvarchar(50), igst nvarchar(50), igst_amount nvarchar(50), total nvarchar(50), round_off nvarchar(50), gross_bill_amount nvarchar(50), 
													qty1 decimal(20,3), itemname1 nvarchar(50), itemsubname1 nvarchar(50), weight1 decimal(20,3), rate1 decimal(20,2), measurement1 nvarchar(50), amount1 decimal(23,2),
													qty2 decimal(20,3), itemname2 nvarchar(50), itemsubname2 nvarchar(50), weight2 decimal(20,3), rate2 decimal(20,2), measurement2 nvarchar(50), amount2 decimal(23,2),
													qty3 decimal(20,3), itemname3 nvarchar(50), itemsubname3 nvarchar(50), weight3 decimal(20,3), rate3 decimal(20,2), measurement3 nvarchar(50), amount3 decimal(23,2),
													qty4 decimal(20,3), itemname4 nvarchar(50), itemsubname4 nvarchar(50), weight4 decimal(20,3), rate4 decimal(20,2), measurement4 nvarchar(50), amount4 decimal(23,2),
													qty5 decimal(20,3), itemname5 nvarchar(50), itemsubname5 nvarchar(50), weight5 decimal(20,3), rate5 decimal(20,2), measurement5 nvarchar(50), amount5 decimal(23,2),
													qty6 decimal(20,3), itemname6 nvarchar(50), itemsubname6 nvarchar(50), weight6 decimal(20,3), rate6 decimal(20,2), measurement6 nvarchar(50), amount6 decimal(23,2),
													qty7 decimal(20,3), itemname7 nvarchar(50), itemsubname7 nvarchar(50), weight7 decimal(20,3), rate7 decimal(20,2), measurement7 nvarchar(50), amount7 decimal(23,2),
													qty8 decimal(20,3), itemname8 nvarchar(50), itemsubname8 nvarchar(50), weight8 decimal(20,3), rate8 decimal(20,2), measurement8 nvarchar(50), amount8 decimal(23,2),
													qty9 decimal(20,3), itemname9 nvarchar(50), itemsubname9 nvarchar(50), weight9 decimal(20,3), rate9 decimal(20,2), measurement9 nvarchar(50), amount9 decimal(23,2),
													qty10 decimal(20,3), itemname10 nvarchar(50), itemsubname10 nvarchar(50), weight10 decimal(20,3), rate10 decimal(20,2), measurement10 nvarchar(50), amount10 decimal(23,2),
													qty11 decimal(20,3), itemname11 nvarchar(50), itemsubname11 nvarchar(50), weight11 decimal(20,3), rate11 decimal(20,2), measurement11 nvarchar(50), amount11 decimal(23,2),
													qty12 decimal(20,3), itemname12 nvarchar(50), itemsubname12 nvarchar(50), weight12 decimal(20,3), rate12 decimal(20,2), measurement12 nvarchar(50), amount12 decimal(23,2),
													qty13 decimal(20,3), itemname13 nvarchar(50), itemsubname13 nvarchar(50), weight13 decimal(20,3), rate13 decimal(20,2), measurement13 nvarchar(50), amount13 decimal(23,2),
													qty14 decimal(20,3), itemname14 nvarchar(50), itemsubname14 nvarchar(50), weight14 decimal(20,3), rate14 decimal(20,2), measurement14 nvarchar(50), amount14 decimal(23,2),
													qty15 decimal(20,3), itemname15 nvarchar(50), itemsubname15 nvarchar(50), weight15 decimal(20,3), rate15 decimal(20,2), measurement15 nvarchar(50), amount15 decimal(23,2),
													qty16 decimal(20,3), itemname16 nvarchar(50), itemsubname16 nvarchar(50), weight16 decimal(20,3), rate16 decimal(20,2), measurement16 nvarchar(50), amount16 decimal(23,2),
													qty17 decimal(20,3), itemname17 nvarchar(50), itemsubname17 nvarchar(50), weight17 decimal(20,3), rate17 decimal(20,2), measurement17 nvarchar(50), amount17 decimal(23,2),
													qty18 decimal(20,3), itemname18 nvarchar(50), itemsubname18 nvarchar(50), weight18 decimal(20,3), rate18 decimal(20,2), measurement18 nvarchar(50), amount18 decimal(23,2),
													qty19 decimal(20,3), itemname19 nvarchar(50), itemsubname19 nvarchar(50), weight19 decimal(20,3), rate19 decimal(20,2), measurement19 nvarchar(50), amount19 decimal(23,2),
													qty20 decimal(20,3), itemname20 nvarchar(50), itemsubname20 nvarchar(50), weight20 decimal(20,3), rate20 decimal(20,2), measurement20 nvarchar(50), amount20 decimal(23,2),
													qty21 decimal(20,3), itemname21 nvarchar(50), itemsubname21 nvarchar(50), weight21 decimal(20,3), rate21 decimal(20,2), measurement21 nvarchar(50), amount21 decimal(23,2),
													qty22 decimal(20,3), itemname22 nvarchar(50), itemsubname22 nvarchar(50), weight22 decimal(20,3), rate22 decimal(20,2), measurement22 nvarchar(50), amount22 decimal(23,2),
													qty23 decimal(20,3), itemname23 nvarchar(50), itemsubname23 nvarchar(50), weight23 decimal(20,3), rate23 decimal(20,2), measurement23 nvarchar(50), amount23 decimal(23,2),
													qty24 decimal(20,3), itemname24 nvarchar(50), itemsubname24 nvarchar(50), weight24 decimal(20,3), rate24 decimal(20,2), measurement24 nvarchar(50), amount24 decimal(23,2),
													qty25 decimal(20,3), itemname25 nvarchar(50), itemsubname25 nvarchar(50), weight25 decimal(20,3), rate25 decimal(20,2), measurement25 nvarchar(50), amount25 decimal(23,2),
													qty26 decimal(20,3), itemname26 nvarchar(50), itemsubname26 nvarchar(50), weight26 decimal(20,3), rate26 decimal(20,2), measurement26 nvarchar(50), amount26 decimal(23,2),
													Industry_Name nvarchar(500), session nvarchar(50))", connection))
			{
				cmd.ExecuteNonQuery();
			}

			connection.Close();
		}
	}
}
