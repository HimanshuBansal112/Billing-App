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
		//Customer Modify Page
		public void LoadCustomers_2()
		{
			All_Customers_Name.Items.Clear();
			all_customers.Clear();
			all_customers = new List<Single_CustomerData>();

			SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

			connection.Open();

			using (SqlCommand cmd = new SqlCommand("select * from Cus_mas order by name", connection))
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

			for (int i = 0; i < all_customers.Count(); i++)
			{
				All_Customers_Name.Items.Add(all_customers[i].Name ?? "");
			}
		}

		private void All_Customers_Name_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (All_Customers_Name.SelectedIndex >= 0)
			{
				customer = all_customers[All_Customers_Name.SelectedIndex];
				Modified_Customer_no.Text = customer.CustomerNo;
				Modified_Customer_Name.Text = customer.Name;
				Modified_Customer_Address.Text = customer.Address;
				Modified_Customer_City.Text = customer.City;
				Modified_Customer_GSTIN.Text = customer.GSTIN;
				Modified_Customer_Date.Text = customer.Date;
				Modified_Customer_State.Text = customer.State;
				Modified_Customer_StateCode.Text = customer.StateCode;

				Previous_customer = null;
				Previous_customer = new Single_CustomerData();
				Previous_customer = customer;
			}
		}


		private void ModifyCustomer_Click(object sender, EventArgs e)
		{
			if (!((String.IsNullOrEmpty(Modified_Customer_no.Text) || String.IsNullOrWhiteSpace(Modified_Customer_no.Text)) || (String.IsNullOrEmpty(Modified_Customer_Name.Text) || String.IsNullOrWhiteSpace(Modified_Customer_Name.Text))))
			{
				customer = new Single_CustomerData();
				customer.CustomerNo = Modified_Customer_no.Text;
				customer.Name = string.IsNullOrEmpty(Modified_Customer_Name.Text?.Trim()) ? null : Modified_Customer_Name.Text;
				customer.Address = string.IsNullOrEmpty(Modified_Customer_Address.Text?.Trim()) ? null : Modified_Customer_Address.Text;
				customer.City = string.IsNullOrEmpty(Modified_Customer_City.Text?.Trim()) ? null : Modified_Customer_City.Text;
				customer.GSTIN = string.IsNullOrEmpty(Modified_Customer_GSTIN.Text?.Trim()) ? null : Modified_Customer_GSTIN.Text;
				customer.Date = string.IsNullOrEmpty(Modified_Customer_Date.Text?.Trim()) ? null : Modified_Customer_Date.Text;
				customer.State = string.IsNullOrEmpty(Modified_Customer_State.Text?.Trim()) ? null : Modified_Customer_State.Text;
				customer.StateCode = string.IsNullOrEmpty(Modified_Customer_StateCode.Text?.Trim()) ? null : Modified_Customer_StateCode.Text;

				SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

				connection.Open();

				int check_occurrence = 0;

				string temp_command = "Select Count(*) FROM Cus_mas where CustomerNo = @CustomerNo and ";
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
						cmd.Parameters.AddWithValue("@Name", customer.Name);
					}
					if (customer.Address != null)
					{
						cmd.Parameters.AddWithValue("@Address", customer.Address);
					}
					if (customer.City != null)
					{
						cmd.Parameters.AddWithValue("@City", customer.City);
					}
					if (customer.GSTIN != null)
					{
						cmd.Parameters.AddWithValue("@GSTIN", customer.GSTIN);
					}
					if (customer.Date != null)
					{
						cmd.Parameters.AddWithValue("@Date", customer.Date);
					}
					if (customer.State != null)
					{
						cmd.Parameters.AddWithValue("@State", customer.State);
					}
					if (customer.StateCode != null)
					{
						cmd.Parameters.AddWithValue("@StateCode", customer.StateCode);
					}

					using (SqlDataReader reader = cmd.ExecuteReader())
					{
						while (reader.Read())
						{
							check_occurrence = reader.GetInt32(0);
						}
					}
				}

				temp_command = "Update Cus_mas SET CustomerNo = @CustomerNo, name = @Name, Address = @Address, City = @City, GSTIN = @GSTIN, Date = @Date, CustomerState = @State, StateCode = @StateCode where CustomerNo = @old_CustomerNo and ";

				Previous_customer.CustomerNo = Modified_Customer_no.Text;
				Previous_customer.Name = string.IsNullOrEmpty(Previous_customer.Name?.Trim()) ? null : Previous_customer.Name;
				Previous_customer.Address = string.IsNullOrEmpty(Previous_customer.Address?.Trim()) ? null : Previous_customer.Address;
				Previous_customer.City = string.IsNullOrEmpty(Previous_customer.City?.Trim()) ? null : Previous_customer.City;
				Previous_customer.GSTIN = string.IsNullOrEmpty(Previous_customer.GSTIN?.Trim()) ? null : Previous_customer.GSTIN;
				Previous_customer.Date = string.IsNullOrEmpty(Previous_customer.Date?.Trim()) ? null : Previous_customer.Date;
				Previous_customer.State = string.IsNullOrEmpty(Previous_customer.State?.Trim()) ? null : Previous_customer.State;
				Previous_customer.StateCode = string.IsNullOrEmpty(Previous_customer.StateCode?.Trim()) ? null : Previous_customer.StateCode;

				if (Previous_customer.Name == null)
				{
					temp_command += "(Name IS NULL OR Name = '') and ";
				}
				else
				{
					temp_command += "Name = @old_Name and ";
				}
				if (Previous_customer.Address == null)
				{
					temp_command += "(Address IS NULL OR Address = '') and ";
				}
				else
				{
					temp_command += "Address = @old_Address and ";
				}
				if (Previous_customer.City == null)
				{
					temp_command += "(City IS NULL OR City = '') and ";
				}
				else
				{
					temp_command += "City = @old_City and ";
				}
				if (Previous_customer.GSTIN == null)
				{
					temp_command += "(GSTIN IS NULL OR GSTIN = '') and ";
				}
				else
				{
					temp_command += "GSTIN = @old_GSTIN and ";
				}
				if (Previous_customer.Date == null)
				{
					temp_command += "(Date IS NULL OR Date = '') and ";
				}
				else
				{
					temp_command += "Date = @old_Date and ";
				}
				if (Previous_customer.State == null)
				{
					temp_command += "(CustomerState IS NULL OR CustomerState = '') and ";
				}
				else
				{
					temp_command += "CustomerState = @old_State and ";
				}
				if (Previous_customer.StateCode == null)
				{
					temp_command += "(StateCode IS NULL OR StateCode = '')";
				}
				else
				{
					temp_command += "StateCode = @old_StateCode";
				}

				if (check_occurrence == 0)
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

						cmd.Parameters.AddWithValue("@old_CustomerNo", Previous_customer.CustomerNo);
						if (Previous_customer.Name != null)
						{
							cmd.Parameters.AddWithValue("@old_Name", Previous_customer.Name);
						}
						if (Previous_customer.Address != null)
						{
							cmd.Parameters.AddWithValue("@old_Address", Previous_customer.Address);
						}
						if (Previous_customer.City != null)
						{
							cmd.Parameters.AddWithValue("@old_City", Previous_customer.City);
						}
						if (Previous_customer.GSTIN != null)
						{
							cmd.Parameters.AddWithValue("@old_GSTIN", Previous_customer.GSTIN);
						}
						if (Previous_customer.Date != null)
						{
							cmd.Parameters.AddWithValue("@old_Date", Previous_customer.Date);
						}
						if (Previous_customer.State != null)
						{
							cmd.Parameters.AddWithValue("@old_State", Previous_customer.State);
						}
						if (Previous_customer.StateCode != null)
						{
							cmd.Parameters.AddWithValue("@old_StateCode", Previous_customer.StateCode);
						}

						cmd.ExecuteNonQuery();
					}
				}
				else
				{
					connection.Close();
					string message = "You entered alreday existing details!!!";
					string caption = "Error Detected in Input";
					MessageBoxButtons buttons = MessageBoxButtons.OK;
					DialogResult result;

					// Displays the MessageBox.
					result = MessageBox.Show(message, caption, buttons);
					return;
				}
				connection.Close();

				changed_value_index = -1;

				for (int i = 0; i < all_customers.Count(); i++)
				{
					if (all_customers[i].CustomerNo == customer.CustomerNo)
					{
						changed_value_index = i;
						break;
					}
				}

				Previous_customer = null;
				Previous_customer = new Single_CustomerData();
				Previous_customer = customer;

				LoadCustomers_2();
			}
			else
			{
				string message = "Customer Number and Name cannot be empty!!!";
				string caption = "Error Detected in Input";
				MessageBoxButtons buttons = MessageBoxButtons.OK;
				DialogResult result;

				// Displays the MessageBox.
				result = MessageBox.Show(message, caption, buttons);
				return;
			}
		}

		private void DeleteCustomer_2_Click(object sender, EventArgs e)
		{
			if (!(String.IsNullOrEmpty(Modified_Customer_no.Text) || String.IsNullOrWhiteSpace(Modified_Customer_no.Text)))
			{
				SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

				connection.Open();

				string temp_command = "DELETE FROM Cus_mas where CustomerNo = @CustomerNo and ";

				customer = new Single_CustomerData();
				customer.CustomerNo = Modified_Customer_no.Text;
				customer.Name = string.IsNullOrEmpty(Modified_Customer_Name.Text?.Trim()) ? null : Modified_Customer_Name.Text;
				customer.Address = string.IsNullOrEmpty(Modified_Customer_Address.Text?.Trim()) ? null : Modified_Customer_Address.Text;
				customer.City = string.IsNullOrEmpty(Modified_Customer_City.Text?.Trim()) ? null : Modified_Customer_City.Text;
				customer.GSTIN = string.IsNullOrEmpty(Modified_Customer_GSTIN.Text?.Trim()) ? null : Modified_Customer_GSTIN.Text;
				customer.Date = string.IsNullOrEmpty(Modified_Customer_Date.Text?.Trim()) ? null : Modified_Customer_Date.Text;
				customer.State = string.IsNullOrEmpty(Modified_Customer_State.Text?.Trim()) ? null : Modified_Customer_State.Text;
				customer.StateCode = string.IsNullOrEmpty(Modified_Customer_StateCode.Text?.Trim()) ? null : Modified_Customer_StateCode.Text;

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
						cmd.Parameters.AddWithValue("@Name", customer.Name);
					}
					if (customer.Address != null)
					{
						cmd.Parameters.AddWithValue("@Address", customer.Address);
					}
					if (customer.City != null)
					{
						cmd.Parameters.AddWithValue("@City", customer.City);
					}
					if (customer.GSTIN != null)
					{
						cmd.Parameters.AddWithValue("@GSTIN", customer.GSTIN);
					}
					if (customer.Date != null)
					{
						cmd.Parameters.AddWithValue("@Date", customer.Date);
					}
					if (customer.State != null)
					{
						cmd.Parameters.AddWithValue("@State", customer.State);
					}
					if (customer.StateCode != null)
					{
						cmd.Parameters.AddWithValue("@StateCode", customer.StateCode);
					}
					cmd.ExecuteNonQuery();
				}
				connection.Close();

				for (int i = 0; i < all_customers.Count(); i++)
				{
					if (all_customers[i].CustomerNo == Modified_Customer_no.Text)
					{
						all_customers.RemoveAt(i);
						All_Customers_Name.Items.RemoveAt(i);
						break;
					}
				}
			}
		}
	}
}
