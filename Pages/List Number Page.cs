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
		//lists and items variables
		//lists variables
		String Previous_listno;

		List<String> List;

		//items variables
		int highest_item_no_possible;

		Single_ItemData Temp_Item;

		Single_ItemData Item;
		Single_ItemData Previous_Item;

		List<Single_ItemData> ItemList;

		//List Number Page
		public void LoadList()
		{
			List.Clear();
			List = new List<String>();

			SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

			connection.Open();

			using (SqlCommand cmd = new SqlCommand("select * from listnumber order by cast(listno as int)", connection))
			{
				using (SqlDataReader reader = cmd.ExecuteReader())
				{
					while (reader.Read())
					{
						if (!reader.IsDBNull(0))
						{
							List.Add(reader.GetString(0));
						}
					}
				}
			}

			connection.Close();
		}

		private void FirstList_Click(object sender, EventArgs e)
		{
			if (List.Count() != 0)
			{
				ListNumber.Text = List[0];
			}
			Previous_listno = ListNumber.Text;
		}

		private void SaveList_Click(object sender, EventArgs e)
		{
			if (!(String.IsNullOrEmpty(ListNumber.Text) || String.IsNullOrWhiteSpace(ListNumber.Text)))
			{
				SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

				connection.Open();

				int check_occurrence = 0;

				using (SqlCommand cmd = new SqlCommand("select Count(*) from listnumber where listno = @listno", connection))
				{
					cmd.Parameters.AddWithValue("@listno", ListNumber.Text);
					using (SqlDataReader reader = cmd.ExecuteReader())
					{
						while (reader.Read())
						{
							check_occurrence = reader.GetInt32(0);
						}
					}
				}
				if (check_occurrence == 0)
				{
					using (SqlCommand cmd = new SqlCommand("INSERT INTO listnumber VALUES(@listno)", connection))
					{
						cmd.Parameters.AddWithValue("@listno", ListNumber.Text);
						cmd.ExecuteNonQuery();
					}
					List.Add(ListNumber.Text);
				}
				else
				{
					connection.Close();

					string message = "You entered already existing list number!!!";
					string caption = "Error Detected in Input";
					MessageBoxButtons buttons = MessageBoxButtons.OK;
					DialogResult result;

					// Displays the MessageBox.
					result = MessageBox.Show(message, caption, buttons);
					return;
				}
				connection.Close();
			}

			Previous_listno = ListNumber.Text;
		}

		private void DeleteList_Click(object sender, EventArgs e)
		{
			SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

			connection.Open();

			using (SqlCommand cmd = new SqlCommand("DELETE FROM listnumber where listno = @listno", connection))
			{
				cmd.Parameters.AddWithValue("@listno", ListNumber.Text);
				cmd.ExecuteNonQuery();
			}
			connection.Close();

			List.Remove(ListNumber.Text);
			ListNumber.Text = "";
			Previous_listno = null;
		}

		private void LastList_Click(object sender, EventArgs e)
		{
			if (List.Count() != 0)
			{
				ListNumber.Text = List[List.Count - 1];
			}
			Previous_listno = ListNumber.Text;
		}

		private void NextList_Click(object sender, EventArgs e)
		{
			if (String.IsNullOrEmpty(ListNumber.Text) || String.IsNullOrWhiteSpace(ListNumber.Text) || ListNumber.Text.Length == 0)
			{
				FirstList_Click(sender, e);
			}
			else
			{
				for (int i = 0; i < List.Count(); i++)
				{
					if (List[i] == ListNumber.Text)
					{
						if (i + 1 < List.Count())
						{
							ListNumber.Text = List[i + 1];
							break;
						}
					}
				}
				Previous_listno = ListNumber.Text;
			}
		}

		private void PreviousList_Click(object sender, EventArgs e)
		{
			if (String.IsNullOrEmpty(ListNumber.Text) || String.IsNullOrWhiteSpace(ListNumber.Text) || ListNumber.Text.Length == 0)
			{
				FirstList_Click(sender, e);
			}
			else
			{
				for (int i = 0; i < List.Count(); i++)
				{
					if (List[i] == ListNumber.Text)
					{
						if (i - 1 >= 0)
						{
							ListNumber.Text = List[i - 1];
							break;
						}
					}
				}
				Previous_listno = ListNumber.Text;
			}
		}

		private void ModifyList_Click(object sender, EventArgs e)
		{
			if (!((String.IsNullOrEmpty(Previous_listno) || String.IsNullOrWhiteSpace(Previous_listno)) || (String.IsNullOrEmpty(ListNumber.Text) || String.IsNullOrWhiteSpace(ListNumber.Text))))
			{
				SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

				connection.Open();

				int check_occurrence = 0;

				using (SqlCommand cmd = new SqlCommand("select Count(*) from listnumber where listno = @listno", connection))
				{
					cmd.Parameters.AddWithValue("@listno", ListNumber.Text);
					using (SqlDataReader reader = cmd.ExecuteReader())
					{
						while (reader.Read())
						{
							check_occurrence = reader.GetInt32(0);
						}
					}
				}

				if (check_occurrence == 0)
				{
					using (SqlCommand cmd = new SqlCommand("UPDATE listnumber SET listno = @listno where listno = @oldlistno", connection))
					{
						cmd.Parameters.AddWithValue("@listno", ListNumber.Text);
						cmd.Parameters.AddWithValue("@oldlistno", Previous_listno);
						cmd.ExecuteNonQuery();
					}
					connection.Close();

					List.Remove(Previous_listno);
					List.Add(ListNumber.Text);
				}
			}
		}
	}
}
