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
		//Modify Items Entry
		public void LoadList_3()
		{
			List_No_List_2.Items.Clear();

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
							List_No_List_2.Items.Add(reader.GetString(0));
						}
					}
				}
			}

			connection.Close();
		}

		public void Clear_Item_Detail_2()
		{
			Item_No_2.Text = null;
			Item_Name_2.Text = null;
			Item_SubName_2.Text = null;
			Item_Rate_2.Text = null;
			Item_Weight_2.Text = null;

			Previous_Item = null;
			Previous_Item = new Single_ItemData();
		}

		public void Load_Items_2()
		{
			ItemList.Clear();
			ItemList = new List<Single_ItemData>();

			All_Items.Items.Clear();

			Clear_Item_Detail_2();

			if (!(String.IsNullOrEmpty(List_No_List_2.Text) || String.IsNullOrWhiteSpace(List_No_List_2.Text)))
			{
				SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

				connection.Open();

				using (SqlCommand cmd = new SqlCommand("select * from Item_mas where listno = @listno order by cast(itemcode as int)", connection))
				{
					cmd.Parameters.AddWithValue("@listno", List_No_List_2.Text);

					using (SqlDataReader reader = cmd.ExecuteReader())
					{
						while (reader.Read())
						{
							Temp_Item = new Single_ItemData();
							Temp_Item.ItemNo = reader.IsDBNull(0) ? null : reader.GetString(0);
							Temp_Item.Name = reader.IsDBNull(1) ? null : reader.GetString(1);
							Temp_Item.SubName = reader.IsDBNull(2) ? null : reader.GetString(2);
							Temp_Item.Rate = reader.IsDBNull(3) ? null : reader.GetString(3);
							Temp_Item.Weight = reader.IsDBNull(4) ? null : reader.GetString(4);
							Temp_Item.ListNo = reader.IsDBNull(5) ? null : reader.GetString(5);

							ItemList.Add(Temp_Item);
						}
					}
				}
				connection.Close();

				for (int i = 0; i < ItemList.Count(); i++)
				{
					All_Items.Items.Add(ItemList[i].Name + " " + ItemList[i].SubName);
				}
			}
		}

		private void List_No_List_2_TextChanged(object sender, EventArgs e)
		{
			Load_Items_2();
		}

		private void All_Items_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (All_Items.SelectedIndex >= 0)
			{
				Item = null;
				Item = new Single_ItemData();
				Item = ItemList[All_Items.SelectedIndex];
				Item_No_2.Text = Item.ItemNo;
				Item_Name_2.Text = Item.Name;
				Item_SubName_2.Text = Item.SubName;
				Item_Rate_2.Text = Item.Rate;
				Item_Weight_2.Text = Item.Weight;

				Previous_Item = null;
				Previous_Item = new Single_ItemData();
				Previous_Item = ItemList[All_Items.SelectedIndex];
			}
		}

		private void ModifyItem_2_Click(object sender, EventArgs e)
		{
			if (!((((String.IsNullOrEmpty(Previous_Item.ItemNo) || String.IsNullOrWhiteSpace(Previous_Item.ItemNo)) || (String.IsNullOrEmpty(Previous_Item.Name) || String.IsNullOrWhiteSpace(Previous_Item.Name)) || (String.IsNullOrEmpty(Previous_Item.SubName) || String.IsNullOrWhiteSpace(Previous_Item.SubName)) || (String.IsNullOrEmpty(Previous_Item.Rate) || String.IsNullOrWhiteSpace(Previous_Item.Rate)) || (String.IsNullOrEmpty(Previous_Item.Weight) || String.IsNullOrWhiteSpace(Previous_Item.Weight)) || (String.IsNullOrEmpty(Previous_Item.ListNo) || String.IsNullOrWhiteSpace(Previous_Item.ListNo)))) || (((String.IsNullOrEmpty(Item_No_2.Text) || String.IsNullOrWhiteSpace(Item_No_2.Text)) || (String.IsNullOrEmpty(Item_Name_2.Text) || String.IsNullOrWhiteSpace(Item_Name_2.Text)) || (String.IsNullOrEmpty(Item_SubName_2.Text) || String.IsNullOrWhiteSpace(Item_SubName_2.Text)) || (String.IsNullOrEmpty(Item_Rate_2.Text) || String.IsNullOrWhiteSpace(Item_Rate_2.Text)) || (String.IsNullOrEmpty(Item_Weight_2.Text) || String.IsNullOrWhiteSpace(Item_Rate_2.Text)) || List_No_List_2.SelectedItem == null))))
			{
				Item = new Single_ItemData();
				Item.ItemNo = Item_No_2.Text;
				Item.Name = Item_Name_2.Text;
				Item.SubName = Item_SubName_2.Text;
				Item.Rate = Item_Rate_2.Text;
				Item.Weight = Item_Weight_2.Text;
				Item.ListNo = List_No_List_2.SelectedItem.ToString();

				SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

				connection.Open();

				int check_occurrence = 0;

				using (SqlCommand cmd = new SqlCommand("select Count(*) from Item_mas where itemcode = @itemcode and name = @name and subname = @subname and rate1 = @rate1 and weight1 = @weight1 and listno = @listno", connection))
				{
					cmd.Parameters.AddWithValue("@itemcode", Item.ItemNo);
					cmd.Parameters.AddWithValue("@Name", Item.Name);
					cmd.Parameters.AddWithValue("@subname", Item.SubName);
					cmd.Parameters.AddWithValue("@rate1", Item.Rate);
					cmd.Parameters.AddWithValue("@weight1", Item.Weight);
					cmd.Parameters.AddWithValue("@listno", Item.ListNo);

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
					using (SqlCommand cmd = new SqlCommand("UPDATE Item_mas SET itemcode = @itemcode, name = @name, subname = @subname, rate1 = @rate1, weight1 = @weight1, listno = @listno where itemcode = @old_itemcode and name = @old_name and subname = @old_subname and rate1 = @old_rate1 and weight1 = @old_weight1 and listno = @old_listno", connection))
					{
						cmd.Parameters.AddWithValue("@itemcode", Item.ItemNo);
						cmd.Parameters.AddWithValue("@Name", Item.Name);
						cmd.Parameters.AddWithValue("@subname", Item.SubName);
						cmd.Parameters.AddWithValue("@rate1", Item.Rate);
						cmd.Parameters.AddWithValue("@weight1", Item.Weight);
						cmd.Parameters.AddWithValue("@listno", Item.ListNo);

						cmd.Parameters.AddWithValue("@old_itemcode", Previous_Item.ItemNo);
						cmd.Parameters.AddWithValue("@old_Name", Previous_Item.Name);
						cmd.Parameters.AddWithValue("@old_subname", Previous_Item.SubName);
						cmd.Parameters.AddWithValue("@old_rate1", Previous_Item.Rate);
						cmd.Parameters.AddWithValue("@old_weight1", Previous_Item.Weight);
						cmd.Parameters.AddWithValue("@old_listno", Previous_Item.ListNo);

						cmd.ExecuteNonQuery();
					}
					connection.Close();

					changed_value_index = -1;

					for (int i = 0; i < ItemList.Count(); i++)
					{
						if (ItemList[i].ItemNo == Item.ItemNo)
						{
							changed_value_index = i;
							break;
						}
					}

					Previous_Item = null;
					Previous_Item = new Single_ItemData();
					Previous_Item = Item;

					Load_Items_2();
				}
			}
		}

		private void DeleteItem2_Click(object sender, EventArgs e)
		{
			if (!((String.IsNullOrEmpty(Item_No_2.Text) || String.IsNullOrWhiteSpace(Item_No_2.Text)) || (String.IsNullOrEmpty(Item_Name_2.Text) || String.IsNullOrWhiteSpace(Item_Name_2.Text)) || (String.IsNullOrEmpty(Item_SubName_2.Text) || String.IsNullOrWhiteSpace(Item_SubName_2.Text)) || (String.IsNullOrEmpty(Item_Rate_2.Text) || String.IsNullOrWhiteSpace(Item_Rate_2.Text)) || (String.IsNullOrEmpty(Item_Weight_2.Text) || String.IsNullOrWhiteSpace(Item_Weight_2.Text)) || (String.IsNullOrEmpty(List_No_List_2.Text) || String.IsNullOrWhiteSpace(List_No_List_2.Text))))
			{
				Item = new Single_ItemData();
				Item.ItemNo = Item_No_2.Text;
				Item.Name = Item_Name_2.Text;
				Item.SubName = Item_SubName_2.Text;
				Item.Rate = Item_Rate_2.Text;
				Item.Weight = Item_Weight_2.Text;
				Item.ListNo = List_No_List_2.Text;

				SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

				connection.Open();

				string temp_command = "DELETE FROM Item_mas where itemcode = @itemcode and name = @name and subname = @subname and rate1 = @rate1 and weight1 = @weight1 and listno = @listno";
				using (SqlCommand cmd = new SqlCommand(temp_command, connection))
				{
					cmd.Parameters.AddWithValue("@itemcode", Item.ItemNo);
					cmd.Parameters.AddWithValue("@Name", Item.Name);
					cmd.Parameters.AddWithValue("@subname", Item.SubName);
					cmd.Parameters.AddWithValue("@rate1", Item.Rate);
					cmd.Parameters.AddWithValue("@weight1", Item.Weight);
					cmd.Parameters.AddWithValue("@listno", Item.ListNo);
					cmd.ExecuteNonQuery();
				}
				connection.Close();

				for (int i = 0; i < ItemList.Count(); i++)
				{
					if (ItemList[i].ItemNo == Item_No_2.Text.Trim())
					{
						ItemList.RemoveAt(i);
						All_Items.Items.RemoveAt(i);
						break;
					}
				}

				Clear_Item_Detail_2();
			}
		}
	}
}
