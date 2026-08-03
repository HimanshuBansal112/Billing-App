using Billing.Classes;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Billing
{
	public partial class Form1
	{
		//customer entry and customer modify variables
		Single_CustomerData customer;

		Single_CustomerData temp_customer;

		List<Single_CustomerData> all_customers;

		Single_CustomerData Previous_customer;

		int highest_customer_no_possible;

		int changed_value_index;

		//Customer Entry Page
		public void LoadCustomers()
		{
			all_customers.Clear();
			all_customers = new List<Single_CustomerData>();

			SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

			connection.Open();

			using (SqlCommand cmd = new SqlCommand("select * from Cus_mas order by CustomerNo", connection))
			{
				using (SqlDataReader reader = cmd.ExecuteReader())
				{
					while (reader.Read())
					{
						temp_customer = new Single_CustomerData();
						temp_customer.CustomerNo = reader.IsDBNull(0) ? null : reader.GetString(0);
						temp_customer.Name = reader.IsDBNull(1) ? null : reader.GetString(1);
						temp_customer.Address = reader.IsDBNull(2) ? null : reader.GetString(2);
						temp_customer.City = reader.IsDBNull(3) ? null : reader.GetString(3);
						temp_customer.GSTIN = reader.IsDBNull(4) ? null : reader.GetString(4);
						temp_customer.Date = reader.IsDBNull(5) ? null : reader.GetString(5);
						temp_customer.State = reader.IsDBNull(6) ? null : reader.GetString(6);
						temp_customer.StateCode = reader.IsDBNull(7) ? null : reader.GetString(7);

						all_customers.Add(temp_customer);
					}
				}
			}
			connection.Close();

			highest_customer_no_possible = (all_customers.Count > 0) ? int.Parse(all_customers[all_customers.Count - 1].CustomerNo) + 1 : 1;
		}

		private void Customer_Name_TextChanged(object sender, EventArgs e)
		{

		}
		
		private void FirstCustomer_Click(object sender, EventArgs e)
		{
			if (all_customers.Count() != 0)
			{
				customer = all_customers[0];

				Customer_no.Text = customer.CustomerNo;
				Customer_Name.Text = customer.Name;
				Address.Text = customer.Address;
				City.Text = customer.City;
				GSTIN.Text = customer.GSTIN;
				Date.Text = customer.Date;
				State.Text = customer.State;
				State_Code.Text = customer.StateCode;
			}
		}

		private void LastCustomer_Click(object sender, EventArgs e)
		{
			if (all_customers.Count() != 0)
			{
				customer = all_customers[all_customers.Count() - 1];

				Customer_no.Text = customer.CustomerNo;
				Customer_Name.Text = customer.Name;
				Address.Text = customer.Address;
				City.Text = customer.City;
				GSTIN.Text = customer.GSTIN;
				Date.Text = customer.Date;
				State.Text = customer.State;
				State_Code.Text = customer.StateCode;
			}
		}

		private void NextCustomer_Click(object sender, EventArgs e)
		{
			if (String.IsNullOrEmpty(Customer_no.Text) || String.IsNullOrWhiteSpace(Customer_no.Text) || Customer_no.Text.Length == 0)
			{
				FirstCustomer_Click(sender, e);
			}
			else
			{
				for (int i = 0; i < all_customers.Count(); i++)
				{
					if (all_customers[i].CustomerNo == Customer_no.Text)
					{
						if (i + 1 < all_customers.Count())
						{
							customer = new Single_CustomerData();
							customer = all_customers[i + 1];

							Customer_no.Text = customer.CustomerNo;
							Customer_Name.Text = customer.Name;
							Address.Text = customer.Address;
							City.Text = customer.City;
							GSTIN.Text = customer.GSTIN;
							Date.Text = customer.Date;
							State.Text = customer.State;
							State_Code.Text = customer.StateCode;
							break;
						}
					}
				}
			}
		}

		private void PreviousCustomer_Click(object sender, EventArgs e)
		{
			if (String.IsNullOrEmpty(Customer_no.Text) || String.IsNullOrWhiteSpace(Customer_no.Text) || Customer_no.Text.Length == 0)
			{
				FirstCustomer_Click(sender, e);
			}
			else
			{
				for (int i = 0; i < all_customers.Count(); i++)
				{
					if (i - 1 >= 0)
					{
						if (all_customers[i].CustomerNo == Customer_no.Text)
						{
							customer = new Single_CustomerData();
							customer = all_customers[i - 1];

							Customer_no.Text = customer.CustomerNo;
							Customer_Name.Text = customer.Name;
							Address.Text = customer.Address;
							City.Text = customer.City;
							GSTIN.Text = customer.GSTIN;
							Date.Text = customer.Date;
							State.Text = customer.State;
							State_Code.Text = customer.StateCode;
							break;
						}
					}
				}
			}
		}

		private void NewCustomer_Click(object sender, EventArgs e)
		{
			customer = new Single_CustomerData();
			customer.CustomerNo = highest_customer_no_possible.ToString(); //first word need to be letter to change it with command
			Customer_no.Text = customer.CustomerNo;
		}

		private void SaveCustomer_Click(object sender, EventArgs e)
		{
			if (!((String.IsNullOrEmpty(Customer_no.Text) || String.IsNullOrWhiteSpace(Customer_no.Text)) || (String.IsNullOrEmpty(Customer_Name.Text) || String.IsNullOrWhiteSpace(Customer_Name.Text))))
			{
				customer = new Single_CustomerData();
				customer.CustomerNo = Customer_no.Text;
				customer.Name = String.IsNullOrEmpty(Customer_Name.Text?.Trim()) ? null : Customer_Name.Text;
				customer.Address = string.IsNullOrEmpty(Address.Text?.Trim()) ? null : Address.Text;
				customer.City = string.IsNullOrEmpty(City.Text?.Trim()) ? null : City.Text;
				customer.GSTIN = string.IsNullOrEmpty(GSTIN.Text?.Trim()) ? null : GSTIN.Text;
				customer.Date = string.IsNullOrEmpty(Date.Text?.Trim()) ? null : Date.Text;
				customer.State = string.IsNullOrEmpty(State.Text?.Trim()) ? null : State.Text;
				customer.StateCode = string.IsNullOrEmpty(State_Code.Text?.Trim()) ? null : State_Code.Text;

				SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

				connection.Open();

				int check_occurrence = 0;

				int check_sno = 0; //sno means serial no

				string temp_command = "INSERT INTO Cus_mas VALUES(@CustomerNo, @Name, @Address, @City, @GSTIN, @Date, @State, @StateCode)";

				using (SqlCommand cmd = new SqlCommand("select Count(*) from Cus_mas where CustomerNo = @CustomerNo and name = @Name and Address = @Address and City = @City and GSTIN = @GSTIN and Date = @Date and CustomerState = @State and StateCode = @StateCode", connection))
				{
					cmd.Parameters.AddWithValue("@CustomerNo", customer.CustomerNo);
					cmd.Parameters.AddWithValue("@Name", ((object)customer.Name) ?? DBNull.Value);
					cmd.Parameters.AddWithValue("@Address", ((object)customer.Address) ?? DBNull.Value);
					cmd.Parameters.AddWithValue("@City", ((object)customer.City) ?? DBNull.Value);
					cmd.Parameters.AddWithValue("@GSTIN", ((object)customer.GSTIN) ?? DBNull.Value);
					cmd.Parameters.AddWithValue("@Date", ((object)customer.Date) ?? DBNull.Value);
					cmd.Parameters.AddWithValue("@State", ((object)customer.State) ?? DBNull.Value);
					cmd.Parameters.AddWithValue("@StateCode", ((object)customer.StateCode) ?? DBNull.Value);
					using (SqlDataReader reader = cmd.ExecuteReader())
					{
						while (reader.Read())
						{
							check_occurrence = reader.GetInt32(0);
						}
					}
				}
				using (SqlCommand cmd = new SqlCommand("select Count(*) from Cus_mas where CustomerNo = @CustomerNo", connection))
				{
					cmd.Parameters.AddWithValue("@CustomerNo", customer.CustomerNo);
					using (SqlDataReader reader = cmd.ExecuteReader())
					{
						while (reader.Read())
						{
							check_sno = reader.GetInt32(0);
						}
					}
				}
				if (check_occurrence == 0 && check_sno == 0)
				{
					using (SqlCommand cmd = new SqlCommand(temp_command, connection))
					{
						cmd.Parameters.AddWithValue("@CustomerNo", customer.CustomerNo);
						cmd.Parameters.AddWithValue("@Name", ((object)customer.Name) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@Address", ((object)customer.Address) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@City", ((object)customer.City) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@GSTIN", ((object)customer.GSTIN) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@Date", ((object)customer.Date) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@State", ((object)customer.State) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@StateCode", ((object)customer.StateCode) ?? DBNull.Value);
						cmd.ExecuteNonQuery();
					}
				}
				else
				{
					connection.Close();

					string message = "Choose new customer no. Same customer number is not allowed!!!";
					string caption = "Error Detected in Input";
					MessageBoxButtons buttons = MessageBoxButtons.OK;
					DialogResult result;

					// Displays the MessageBox.
					result = MessageBox.Show(message, caption, buttons);
					return;
				}
				connection.Close();

				all_customers.Add(customer);
				highest_customer_no_possible += 1;
			}
			else
			{
				string message = "Enter both customer number and name!!!";
				string caption = "Error Detected in Input";
				MessageBoxButtons buttons = MessageBoxButtons.OK;
				DialogResult result;

				// Displays the MessageBox.
				result = MessageBox.Show(message, caption, buttons);
				return;
			}
		}

		private void DeleteCustomer_Click(object sender, EventArgs e)
		{
			if (!(String.IsNullOrEmpty(Customer_no.Text) || String.IsNullOrWhiteSpace(Customer_no.Text)))
			{
				customer = new Single_CustomerData();
				customer.CustomerNo = Customer_no.Text;
				customer.Name = string.IsNullOrEmpty(Customer_Name.Text?.Trim()) ? null : Customer_Name.Text;
				customer.Address = string.IsNullOrEmpty(Address.Text?.Trim()) ? null : Address.Text;
				customer.City = string.IsNullOrEmpty(City.Text?.Trim()) ? null : City.Text;
				customer.GSTIN = string.IsNullOrEmpty(GSTIN.Text?.Trim()) ? null : GSTIN.Text;
				customer.Date = string.IsNullOrEmpty(Date.Text?.Trim()) ? null : Date.Text;
				customer.State = string.IsNullOrEmpty(State.Text?.Trim()) ? null : State.Text;
				customer.StateCode = string.IsNullOrEmpty(State_Code.Text?.Trim()) ? null : State_Code.Text;

				SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

				connection.Open();

				string temp_command = "DELETE FROM Cus_mas where CustomerNo = @CustomerNo and ";
				if (customer.Name == null)
				{
					temp_command += "(Name IS NULL OR Name = '') and ";
				}
				else
				{
					temp_command += "Name = @Name and ";
				}
				if (customer.Address == null)
				{
					temp_command += "(Address IS NULL OR Address = '') and ";
				}
				else
				{
					temp_command += "Address = @Address and ";
				}
				if (customer.City == null)
				{
					temp_command += "(City IS NULL OR City = '') and ";
				}
				else
				{
					temp_command += "City = @City and ";
				}
				if (customer.GSTIN == null)
				{
					temp_command += "(GSTIN IS NULL OR GSTIN = '') and ";
				}
				else
				{
					temp_command += "GSTIN = @GSTIN and ";
				}
				if (customer.Date == null)
				{
					temp_command += "(Date IS NULL OR Date = '') and ";
				}
				else
				{
					temp_command += "Date = @Date and ";
				}
				if (customer.State == null)
				{
					temp_command += "(CustomerState IS NULL OR CustomerState = '') and ";
				}
				else
				{
					temp_command += "CustomerState = @State and ";
				}
				if (customer.StateCode == null)
				{
					temp_command += "(StateCode IS NULL OR StateCode = '')";
				}
				else
				{
					temp_command += "StateCode = @StateCode";
				}

				using (SqlCommand cmd = new SqlCommand(temp_command, connection))
				{
					cmd.Parameters.AddWithValue("@CustomerNo", customer.CustomerNo);
					if (customer.Name != null)
					{
						cmd.Parameters.AddWithValue("@Name", ((object)customer.Name) ?? DBNull.Value);
					}
					if (customer.Address != null)
					{
						cmd.Parameters.AddWithValue("@Address", ((object)customer.Address) ?? DBNull.Value);
					}
					if (customer.City != null)
					{
						cmd.Parameters.AddWithValue("@City", ((object)customer.City) ?? DBNull.Value);
					}
					if (customer.GSTIN != null)
					{
						cmd.Parameters.AddWithValue("@GSTIN", ((object)customer.GSTIN) ?? DBNull.Value);
					}
					if (customer.Date != null)
					{
						cmd.Parameters.AddWithValue("@Date", ((object)customer.Date) ?? DBNull.Value);
					}
					if (customer.State != null)
					{
						cmd.Parameters.AddWithValue("@State", ((object)customer.State) ?? DBNull.Value);
					}
					if (customer.StateCode != null)
					{
						cmd.Parameters.AddWithValue("@StateCode", ((object)customer.StateCode) ?? DBNull.Value);
					}
					cmd.ExecuteNonQuery();
				}

				temp_command = "Select * from Cus_mas where CustomerNo = @CustomerNo";
				using (SqlCommand cmd = new SqlCommand(temp_command, connection))
				{
					cmd.Parameters.AddWithValue("@CustomerNo", customer.CustomerNo);
					using (SqlDataReader reader = cmd.ExecuteReader())
					{
						while (reader.Read())
						{
							customer.CustomerNo = reader.IsDBNull(0) ? null : reader.GetString(0);
							customer.Name = reader.IsDBNull(1) ? null : reader.GetString(1);
							customer.Address = reader.IsDBNull(2) ? null : reader.GetString(2);
							customer.City = reader.IsDBNull(3) ? null : reader.GetString(3);
							customer.GSTIN = reader.IsDBNull(4) ? null : reader.GetString(4);
							customer.Date = reader.IsDBNull(5) ? null : reader.GetString(5);
							customer.State = reader.IsDBNull(6) ? null : reader.GetString(6);
							customer.StateCode = reader.IsDBNull(7) ? null : reader.GetString(7);
						}
					}
				}
				connection.Close();

				for (int i = 0; i < all_customers.Count(); i++)
				{
					if (all_customers[i].CustomerNo == Customer_no.Text.Trim())
					{
						all_customers.RemoveAt(i);
						break;
					}
				}

				customer = new Single_CustomerData();

				Customer_no.Text = null;
				Customer_Name.Text = null;
				Address.Text = null;
				City.Text = null;
				GSTIN.Text = null;
				Date.Text = null;
				State.Text = null;
				State_Code.Text = null;
			}
			else
			{
				string message = "Enter customer number!!!";
				string caption = "Error Detected in Input";
				MessageBoxButtons buttons = MessageBoxButtons.OK;
				DialogResult result;

				// Displays the MessageBox.
				result = MessageBox.Show(message, caption, buttons);
				return;
			}
		}
	}
}
