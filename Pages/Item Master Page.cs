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
		//Item Master Page
		public void LoadList_2()
		{
			List_No_List.Items.Clear();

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
							List_No_List.Items.Add(reader.GetString(0));
						}
					}
				}
			}

			connection.Close();
		}

		public void Clear_Item_Detail()
		{
			Previous_Item = null;
			Previous_Item = new Single_ItemData();

			Item_No.Text = null;
			Item_Name.Text = null;
			Item_SubName.Text = null;
			Item_Rate.Text = null;
			Item_Weight.Text = null;
		}

		private void List_No_List_TextChanged(object sender, EventArgs e)
		{
			LoadItems(List_No_List.Text);
		}

		public void LoadItems(String Listno)
		{
			ItemList.Clear();
			ItemList = new List<Single_ItemData>();

			Clear_Item_Detail();

			if (!(String.IsNullOrEmpty(Listno) || String.IsNullOrWhiteSpace(Listno)))
			{
				SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

				connection.Open();

				using (SqlCommand cmd = new SqlCommand("select * from Item_mas where listno = @listno order by cast(itemcode as int)", connection))
				{
					cmd.Parameters.AddWithValue("@listno", Listno);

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

				if (ItemList.Count - 1 >= 0)
				{
					highest_item_no_possible = int.Parse(ItemList[ItemList.Count - 1].ItemNo) + 1;
				}
				else
				{
					highest_item_no_possible = 1;
				}
			}
		}

		private void NewItem_Click(object sender, EventArgs e)
		{
			if (List_No_List.SelectedItem != null)
			{
				Item = new Single_ItemData();
				Item.ItemNo = highest_item_no_possible.ToString(); //first word need to be letter to change it with command
				Item_No.Text = Item.ItemNo;
			}
		}

		private void SaveItem_Click(object sender, EventArgs e)
		{
			if (!((String.IsNullOrEmpty(Item_No.Text) || String.IsNullOrWhiteSpace(Item_No.Text)) || (String.IsNullOrEmpty(Item_Name.Text) || String.IsNullOrWhiteSpace(Item_Name.Text)) || (String.IsNullOrEmpty(Item_SubName.Text) || String.IsNullOrWhiteSpace(Item_SubName.Text)) || (String.IsNullOrEmpty(Item_Rate.Text) || String.IsNullOrWhiteSpace(Item_Rate.Text)) || (String.IsNullOrEmpty(Item_Weight.Text) || String.IsNullOrWhiteSpace(Item_Weight.Text)) || (String.IsNullOrEmpty(List_No_List.SelectedItem.ToString()) || String.IsNullOrWhiteSpace(List_No_List.SelectedItem.ToString()))))
			{
				Item = new Single_ItemData();
				Item.ItemNo = Item_No.Text;
				Item.Name = Item_Name.Text;
				Item.SubName = Item_SubName.Text;
				Item.Rate = Item_Rate.Text;
				Item.Weight = Item_Weight.Text;
				Item.ListNo = List_No_List.SelectedItem.ToString();

				SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");
				connection.Open();

				int check_occurrence = 0;

				int check_sno = 0; //sno means serial no

				string temp_command = "INSERT INTO Item_mas VALUES(@itemcode, @name, @subname, @rate1, @weight1, @listno)";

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
				using (SqlCommand cmd = new SqlCommand("select Count(*) from Item_mas where itemcode = @itemcode and listno = @listno", connection))
				{
					cmd.Parameters.AddWithValue("@itemcode", Item.ItemNo);
					cmd.Parameters.AddWithValue("@listno", Item.ListNo);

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
						cmd.Parameters.AddWithValue("@itemcode", Item.ItemNo);
						cmd.Parameters.AddWithValue("@Name", Item.Name);
						cmd.Parameters.AddWithValue("@subname", Item.SubName);
						cmd.Parameters.AddWithValue("@rate1", Item.Rate);
						cmd.Parameters.AddWithValue("@weight1", Item.Weight);
						cmd.Parameters.AddWithValue("@listno", Item.ListNo);
						cmd.ExecuteNonQuery();
					}
				}
				connection.Close();

				ItemList.Add(Item);
				highest_item_no_possible += 1;
				Previous_Item = null;
				Previous_Item = new Single_ItemData();
				Previous_Item = Item;
			}
		}

		private void ModifyItem_Click(object sender, EventArgs e)
		{
			if (!(((String.IsNullOrEmpty(Previous_Item.ListNo) || String.IsNullOrWhiteSpace(Previous_Item.ListNo)) || (String.IsNullOrEmpty(Previous_Item.ItemNo) || String.IsNullOrWhiteSpace(Previous_Item.ItemNo)) || (String.IsNullOrEmpty(Previous_Item.Name) || String.IsNullOrWhiteSpace(Previous_Item.Name)) || (String.IsNullOrEmpty(Previous_Item.SubName) || String.IsNullOrWhiteSpace(Previous_Item.SubName)) || (String.IsNullOrEmpty(Previous_Item.Rate) || String.IsNullOrWhiteSpace(Previous_Item.Rate)) || (String.IsNullOrEmpty(Previous_Item.Weight) || String.IsNullOrWhiteSpace(Previous_Item.Weight))) || ((String.IsNullOrEmpty(Item_No.Text) || String.IsNullOrWhiteSpace(Item_No.Text)) || (String.IsNullOrEmpty(Item_Name.Text) || String.IsNullOrWhiteSpace(Item_Name.Text)) || (String.IsNullOrEmpty(Item_SubName.Text) || String.IsNullOrWhiteSpace(Item_SubName.Text)) || (String.IsNullOrEmpty(Item_Rate.Text) || String.IsNullOrWhiteSpace(Item_Rate.Text)) || (String.IsNullOrEmpty(Item_Weight.Text) || String.IsNullOrWhiteSpace(Item_Weight.Text)) || (String.IsNullOrEmpty(List_No_List.SelectedItem.ToString()) || String.IsNullOrWhiteSpace(List_No_List.SelectedItem.ToString())))))
			{
				Item = new Single_ItemData();
				Item.ItemNo = Item_No.Text;
				Item.Name = Item_Name.Text;
				Item.SubName = Item_SubName.Text;
				Item.Rate = Item_Rate.Text;
				Item.Weight = Item_Weight.Text;
				Item.ListNo = List_No_List.SelectedItem.ToString();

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

					ItemList.Remove(Previous_Item);
					ItemList.Insert(changed_value_index, Item);
				}
			}

			Previous_Item = null;
			Previous_Item = new Single_ItemData();
			Previous_Item = Item;
		}

		private void DeleteItem_Click(object sender, EventArgs e)
		{
			if (!((String.IsNullOrEmpty(Item_No.Text) || String.IsNullOrWhiteSpace(Item_No.Text)) || (String.IsNullOrEmpty(Item_Name.Text) || String.IsNullOrWhiteSpace(Item_Name.Text)) || (String.IsNullOrEmpty(Item_SubName.Text) || String.IsNullOrWhiteSpace(Item_SubName.Text)) || (String.IsNullOrEmpty(Item_Rate.Text) || String.IsNullOrWhiteSpace(Item_Rate.Text)) || (String.IsNullOrEmpty(Item_Weight.Text) || String.IsNullOrWhiteSpace(Item_Weight.Text)) || (String.IsNullOrEmpty(List_No_List.Text) || String.IsNullOrWhiteSpace(List_No_List.Text))))
			{
				Item = new Single_ItemData();
				Item.ItemNo = Item_No.Text;
				Item.Name = Item_Name.Text;
				Item.SubName = Item_SubName.Text;
				Item.Rate = Item_Rate.Text;
				Item.Weight = Item_Weight.Text;
				Item.ListNo = List_No_List.Text;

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
					if (ItemList[i].ItemNo == Item_No.Text.Trim())
					{
						ItemList.RemoveAt(i);
						break;
					}
				}

				Clear_Item_Detail();
			}
		}

		private void FirstItem_Click(object sender, EventArgs e)
		{
			if (ItemList.Count() != 0)
			{
				Item = ItemList[0];

				Item_No.Text = Item.ItemNo;
				Item_Name.Text = Item.Name;
				Item_SubName.Text = Item.SubName;
				Item_Rate.Text = Item.Rate;
				Item_Weight.Text = Item.Weight;

				Previous_Item = null;
				Previous_Item = new Single_ItemData();
				Previous_Item = Item;
			}
			else
			{
				Clear_Item_Detail();
			}
		}

		private void PreviousItem_Click(object sender, EventArgs e)
		{
			if (String.IsNullOrEmpty(Item_No.Text) || String.IsNullOrWhiteSpace(Item_No.Text))
			{
				FirstItem_Click(sender, e);
			}
			else
			{
				if (ItemList.Count == 0)
				{
					Clear_Item_Detail();
				}
				for (int i = 0; i < ItemList.Count(); i++)
				{
					if (ItemList[i].ListNo == List_No_List.SelectedItem.ToString() && ItemList[i].ItemNo == Item_No.Text)
					{
						if (i - 1 >= 0)
						{
							Item = new Single_ItemData();
							Item = ItemList[i - 1];
							Item_No.Text = Item.ItemNo;
							Item_Name.Text = Item.Name;
							Item_SubName.Text = Item.SubName;
							Item_Rate.Text = Item.Rate;
							Item_Weight.Text = Item.Weight;

							Previous_Item = null;
							Previous_Item = new Single_ItemData();
							Previous_Item = Item;

							break;
						}
						else
						{
							Item_No.Text = null;
							Item_Name.Text = null;
							Item_SubName.Text = null;
							Item_Rate.Text = null;
							Item_Weight.Text = null;
							break;
						}
					}
				}
			}
		}

		private void NextItem_Click(object sender, EventArgs e)
		{
			if (String.IsNullOrEmpty(Item_No.Text) || String.IsNullOrWhiteSpace(Item_No.Text))
			{
				FirstItem_Click(sender, e);
			}
			else
			{
				if (ItemList.Count == 0)
				{
					Clear_Item_Detail();
				}
				for (int i = 0; i < ItemList.Count(); i++)
				{
					if (ItemList[i].ListNo == List_No_List.SelectedItem.ToString() && ItemList[i].ItemNo == Item_No.Text)
					{
						if (i + 1 < ItemList.Count())
						{
							Item = new Single_ItemData();
							Item = ItemList[i + 1];
							Item_No.Text = Item.ItemNo;
							Item_Name.Text = Item.Name;
							Item_SubName.Text = Item.SubName;
							Item_Rate.Text = Item.Rate;
							Item_Weight.Text = Item.Weight;

							Previous_Item = null;
							Previous_Item = new Single_ItemData();
							Previous_Item = Item;

							break;
						}
					}
				}
			}
		}

		private void LastItem_Click(object sender, EventArgs e)
		{
			if (ItemList.Count() != 0)
			{
				Item = ItemList[ItemList.Count() - 1];

				Item_No.Text = Item.ItemNo;
				Item_Name.Text = Item.Name;
				Item_SubName.Text = Item.SubName;
				Item_Rate.Text = Item.Rate;
				Item_Weight.Text = Item.Weight;

				Previous_Item = null;
				Previous_Item = new Single_ItemData();
				Previous_Item = Item;
			}
			else
			{
				Clear_Item_Detail();
			}
		}
	}
}
