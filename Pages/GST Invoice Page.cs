using Billing.Classes;
using Billing.Word;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace Billing
{
	public partial class Form1
	{
		//GST Invoice variables
		//conversions
		double Discount_Percentage_double;
		double Discount_Amount_double;
		double Tax_1_Percentage_double;
		double Tax_2_Percentage_double;
		double Tax_1_Amount_double;
		double Tax_2_Amount_double;
		double Total_Of_Pages_double;
		double Round_Off_double;
		double Total_double;
		String session;
		String old_session;
		String old_industry_name;
		String old_bill_number;
		int page_number_store_for_delete;
		//ends
		//Items Page variables
		List<MyControl> controlsList;
		double temp_calculate;
		double weight_calculate;
		double quantity_calculate;
		double temp_number_conversion;
		//ends

		//GST Invoice Page
		public void DiscountChanged()
		{
			double.TryParse(Total_Of_Pages.Text, out Total_Of_Pages_double);
			double.TryParse(Discount_Percentage.Text, out Discount_Percentage_double);
			if (!string.IsNullOrWhiteSpace(Discount_Percentage.Text))
			{
				Discount_Amount.Text = (Math.Round(Discount_Percentage_double * (Total_Of_Pages_double) / 100, 2)).ToString("F");
			}
			BillingDataService.Instance.Amount.Discount_Amount = Discount_Amount.Text;
			BillingDataService.Instance.Amount.Discount_Percentage = Discount_Percentage.Text;
			double.TryParse(Discount_Amount.Text, out Discount_Amount_double);

			BillingDataService.Instance.Amount.After_Discount_Amount = (Math.Round(Total_Of_Pages_double - Discount_Amount_double, 2)).ToString("F");
			Tax_1_Changed();
			Tax_2_Changed();
		}

		public void Tax_1_Changed()
		{
			double.TryParse(Total_Of_Pages.Text, out Total_Of_Pages_double);
			double.TryParse(Tax_1_Percentage.Text, out Tax_1_Percentage_double);
			double.TryParse(Discount_Amount.Text, out Discount_Amount_double);
			if (Tax_List_1.SelectedItem != null)
			{
				if (!(String.IsNullOrEmpty(Tax_List_1.SelectedItem.ToString()) || String.IsNullOrWhiteSpace(Tax_List_1.SelectedItem.ToString())))
				{
					Tax_1_Amount.Text = (Math.Round(Tax_1_Percentage_double * (Total_Of_Pages_double - Discount_Amount_double) / 100, 2)).ToString("F");
					BillingDataService.Instance.Amount.Tax_1_Method = Tax_List_1.SelectedItem.ToString();
					BillingDataService.Instance.Amount.Tax_1_Percentage = Tax_1_Percentage.Text;
					BillingDataService.Instance.Amount.Tax_1_Amount = Tax_1_Amount.Text;
				}
			}
			SecondLastTotalUpdate();
		}

		public void Tax_2_Changed()
		{
			double.TryParse(Total_Of_Pages.Text, out Total_Of_Pages_double);
			double.TryParse(Tax_2_Percentage.Text, out Tax_2_Percentage_double);
			double.TryParse(Discount_Amount.Text, out Discount_Amount_double);
			if (Tax_List_2.SelectedItem != null)
			{
				if (!(String.IsNullOrEmpty(Tax_List_2.SelectedItem.ToString()) || String.IsNullOrWhiteSpace(Tax_List_2.SelectedItem.ToString())))
				{
					Tax_2_Amount.Text = (Math.Round(Tax_2_Percentage_double * (Total_Of_Pages_double - Discount_Amount_double) / 100, 2)).ToString("F");
					BillingDataService.Instance.Amount.Tax_2_Method = Tax_List_2.SelectedItem.ToString();
					BillingDataService.Instance.Amount.Tax_2_Percentage = Tax_2_Percentage.Text;
					BillingDataService.Instance.Amount.Tax_2_Amount = Tax_2_Amount.Text;
				}
			}
			SecondLastTotalUpdate();
		}

		public void SecondLastTotalUpdate()
		{
			double.TryParse(Total_Of_Pages.Text, out Total_Of_Pages_double);
			double.TryParse(Tax_1_Amount.Text, out Tax_1_Amount_double);
			double.TryParse(Tax_2_Amount.Text, out Tax_2_Amount_double);
			double.TryParse(Discount_Amount.Text, out Discount_Amount_double);

			Total_double = Math.Round(Total_Of_Pages_double - Discount_Amount_double + Tax_1_Amount_double + Tax_2_Amount_double, 2);
			Total_Main.Text = Total_double.ToString("F");
			BillingDataService.Instance.Amount.Total = Total_Main.Text;
			RoundOffUpdate();
		}

		public void RoundOffUpdate()
		{
			double.TryParse(Total_Main.Text, out Total_double);
			if (Math.Round(Total_double) > Total_double)
			{
				Round_Off.Text = "+" + (Math.Round(Total_double) - Total_double).ToString("F");
			}
			else if (Math.Round(Total_double) < Total_double)
			{
				Round_Off.Text = "-" + (Total_double - Math.Round(Total_double)).ToString("F");
			}
			else
			{
				Round_Off.Text = "0.00";
			}
			BillingDataService.Instance.Amount.Round_Off = Round_Off.Text;
			LastAmountUpdate();
		}

		public void LastAmountUpdate()
		{
			double.TryParse(Total_Main.Text, out Total_double);
			double.TryParse(Round_Off.Text, out Round_Off_double);
			Gross_Bill_Amount.Text = (Total_double + Round_Off_double).ToString("F");
			BillingDataService.Instance.Amount.Gross_Bill_Amount = Gross_Bill_Amount.Text;
		}

		public void LoadCustomers_3()
		{
			All_customers_name_display.Items.Clear();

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
				All_customers_name_display.Items.Add(all_customers[i].Name);
			}
		}

		public void LoadList_4()
		{
			List_no_list_3.Items.Clear();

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
							List_no_list_3.Items.Add(reader.GetString(0));
						}
					}
				}
			}

			connection.Close();
		}

		public void CustomerSelected()
		{
			if (All_customers_name_display.SelectedIndex >= 0)
			{
				customer = all_customers[All_customers_name_display.SelectedIndex];
				Address_2.Text = customer.Address;
				City_2.Text = customer.City;
				GSTIN_2.Text = customer.GSTIN;
				Customer_GSTIN_Date.Text = customer.Date;
				State_2.Text = customer.State;
				StateCode_2.Text = customer.StateCode;
				Destination.Text = customer.City;
			}
		}

		private void All_customers_name_display_SelectedIndexChanged(object sender, EventArgs e)
		{
			CustomerSelected();
		}

		private void Total_Of_Pages_TextChanged(object sender, EventArgs e)
		{
			DiscountChanged();
		}

		private void Discount_Percentage_TextChanged(object sender, EventArgs e)
		{
			DiscountChanged();
		}

		private void Tax_1_Percentage_TextChanged(object sender, EventArgs e)
		{
			Tax_1_Changed();
		}

		private void Tax_2_Percentage_TextChanged(object sender, EventArgs e)
		{
			Tax_2_Changed();
		}

		private void Discount_Amount_TextChanged(object sender, EventArgs e)
		{
			Tax_1_Changed();
			Tax_2_Changed();
		}

		private void Tax_1_Amount_TextChanged(object sender, EventArgs e)
		{
			SecondLastTotalUpdate();
		}

		private void Tax_2_Amount_TextChanged(object sender, EventArgs e)
		{
			SecondLastTotalUpdate();
		}

		private void Total_TextChanged(object sender, EventArgs e)
		{
			RoundOffUpdate();
		}

		private void Round_Off_TextChanged(object sender, EventArgs e)
		{
			LastAmountUpdate();
		}

		public void LoadTaxList_1()
		{
			if (!Tax_List_1.Items.Contains("CGST"))
			{
				Tax_List_1.Items.Add("CGST");
			}
			if (!Tax_List_1.Items.Contains("SGST"))
			{
				Tax_List_1.Items.Add("SGST");
			}
			if (!Tax_List_1.Items.Contains("IGST"))
			{
				Tax_List_1.Items.Add("IGST");
			}
			if (Tax_List_1.Items.Contains(" "))
			{
				Tax_List_1.Items.Remove(" ");
			}
		}

		public void LoadTaxList_2()
		{
			if (!Tax_List_2.Items.Contains("CGST"))
			{
				Tax_List_2.Items.Add("CGST");
			}
			if (!Tax_List_2.Items.Contains("SGST"))
			{
				Tax_List_2.Items.Add("SGST");
			}
			if (!Tax_List_2.Items.Contains("IGST"))
			{
				Tax_List_2.Items.Add("IGST");
			}
			if (Tax_List_2.Items.Contains(" "))
			{
				Tax_List_2.Items.Remove(" ");
			}
		}

		public void TaxChosen_1()
		{
			if (Tax_List_1.Text == "CGST" && Tax_List_2.Text != "SGST")
			{
				LoadTaxList_2();
				Tax_List_2.Items.Remove("IGST");
				Tax_List_2.Items.Remove("CGST");
				Tax_List_2.Text = "SGST";
			}
			else if (Tax_List_1.Text == "SGST" && Tax_List_2.Text != "CGST")
			{
				LoadTaxList_2();
				Tax_List_2.Items.Remove("IGST");
				Tax_List_2.Items.Remove("SGST");
				Tax_List_2.Text = "CGST";
			}
			else if (Tax_List_1.Text == "IGST")
			{
				if (!Tax_List_2.Items.Contains(" "))
				{
					Tax_List_2.Items.Add(" ");
				}
				Tax_List_2.Items.Remove("CGST");
				Tax_List_2.Items.Remove("SGST");
				Tax_List_2.Items.Remove("IGST");
				Tax_List_2.Text = " ";
			}
		}

		public void TaxChosen_2()
		{
			if (Tax_List_2.Text == "CGST" && Tax_List_1.Text != "SGST")
			{
				LoadTaxList_1();
				Tax_List_1.Items.Remove("IGST");
				Tax_List_1.Items.Remove("CGST");
				Tax_List_1.Text = "SGST";
			}
			else if (Tax_List_2.Text == "SGST" && Tax_List_1.Text != "CGST")
			{
				LoadTaxList_1();
				Tax_List_1.Items.Remove("IGST");
				Tax_List_1.Items.Remove("SGST");
				Tax_List_1.Text = "CGST";
			}
			else if (Tax_List_2.Text == "IGST")
			{
				if (!Tax_List_1.Items.Contains(" "))
				{
					Tax_List_1.Items.Add(" ");
				}
				Tax_List_1.Items.Remove("CGST");
				Tax_List_1.Items.Remove("SGST");
				Tax_List_1.Items.Remove("IGST");
				Tax_List_1.Text = " ";
			}
		}

		private void Tax_List_1_SelectedIndexChanged(object sender, EventArgs e)
		{
			TaxChosen_1();
		}

		private void Tax_List_2_SelectedIndexChanged(object sender, EventArgs e)
		{
			TaxChosen_2();
		}

		private void CurrentDate_ValueChanged(object sender, EventArgs e)
		{
			Transport_Date.Text = CurrentDate.Value.ToString("dd-MM-yyyy");
		}

		public void Save_To_Data()
		{
			if (!(String.IsNullOrEmpty(Bill_No.Text) || String.IsNullOrWhiteSpace(Bill_No.Text)))
			{
				BillingDataService.Instance.BillNo = Bill_No.Text;
			}
			if (!(String.IsNullOrEmpty(Chosen_Industry_Name.Text) || String.IsNullOrWhiteSpace(Chosen_Industry_Name.Text)))
			{
				BillingDataService.Instance.Industry_Name = Chosen_Industry_Name.Text;
			}
			if (CurrentDate.Value != DateTime.MinValue)
			{
				BillingDataService.Instance.Chosen_Date = CurrentDate.Value;
			}

			if (BillingDataService.Instance.chosen_customer == null)
			{
				BillingDataService.Instance.chosen_customer = new Single_CustomerData();
			}

			//entering in datatype of billing data service
			//part 1 starts
			if (!(String.IsNullOrEmpty(All_customers_name_display.Text) || String.IsNullOrWhiteSpace(All_customers_name_display.Text)))
			{
				BillingDataService.Instance.chosen_customer.Name = All_customers_name_display.Text;
			}
			if (!(String.IsNullOrEmpty(Address_2.Text) || String.IsNullOrWhiteSpace(Address_2.Text)))
			{
				BillingDataService.Instance.chosen_customer.Address = Address_2.Text;
			}
			if (!(String.IsNullOrEmpty(City_2.Text) || String.IsNullOrWhiteSpace(City_2.Text)))
			{
				BillingDataService.Instance.chosen_customer.City = City_2.Text;
			}
			if (!(String.IsNullOrEmpty(GSTIN_2.Text) || String.IsNullOrWhiteSpace(GSTIN_2.Text)))
			{
				BillingDataService.Instance.chosen_customer.GSTIN = GSTIN_2.Text;
			}
			if (!(String.IsNullOrEmpty(Customer_GSTIN_Date.Text) || String.IsNullOrWhiteSpace(Customer_GSTIN_Date.Text)))
			{
				BillingDataService.Instance.chosen_customer.Date = Customer_GSTIN_Date.Text;
			}
			if (!(String.IsNullOrEmpty(State_2.Text) || String.IsNullOrWhiteSpace(State_2.Text)))
			{
				BillingDataService.Instance.chosen_customer.State = State_2.Text;
			}
			if (!(String.IsNullOrEmpty(StateCode_2.Text) || String.IsNullOrWhiteSpace(StateCode_2.Text)))
			{
				BillingDataService.Instance.chosen_customer.StateCode = StateCode_2.Text;
			}
			if (!(String.IsNullOrEmpty(List_no_list_3.Text) || String.IsNullOrWhiteSpace(List_no_list_3.Text)))
			{
				BillingDataService.Instance.chosen_Listno = List_no_list_3.Text;
			}
			//ends

			//part 2 starts
			BillingDataService.Instance.Transport = new Transport_Detail();
			if (!(String.IsNullOrEmpty(Transport.Text) || String.IsNullOrWhiteSpace(Transport.Text)))
			{
				BillingDataService.Instance.Transport.Transport = Transport.Text;
			}
			if (!(String.IsNullOrEmpty(Destination.Text) || String.IsNullOrWhiteSpace(Destination.Text)))
			{
				BillingDataService.Instance.Transport.Destination = Destination.Text;
			}
			if (!(String.IsNullOrEmpty(Freight.Text) || String.IsNullOrWhiteSpace(Freight.Text)))
			{
				BillingDataService.Instance.Transport.Freight = Freight.Text;
			}
			if (!(String.IsNullOrEmpty(L_R_No.Text) || String.IsNullOrWhiteSpace(L_R_No.Text)))
			{
				BillingDataService.Instance.Transport.L_R_No = L_R_No.Text;
			}
			if (!(String.IsNullOrEmpty(Transport_Date.Text) || String.IsNullOrWhiteSpace(Transport_Date.Text)))
			{
				BillingDataService.Instance.Transport.Transport_date = Transport_Date.Text;
			}
			if (!(String.IsNullOrEmpty(P_Mark.Text) || String.IsNullOrWhiteSpace(P_Mark.Text)))
			{
				BillingDataService.Instance.Transport.P_Mark = P_Mark.Text;
			}
			if (!(String.IsNullOrEmpty(HSN_Code.Text) || String.IsNullOrWhiteSpace(HSN_Code.Text)))
			{
				BillingDataService.Instance.Transport.HSN_Code = HSN_Code.Text;
			}
			if (!(String.IsNullOrEmpty(Total_Weight.Text) || String.IsNullOrWhiteSpace(Total_Weight.Text)))
			{
				BillingDataService.Instance.Transport.Total_Weight = Total_Weight.Text;
			}
			if (!(String.IsNullOrEmpty(E_R_N_No.Text) || String.IsNullOrWhiteSpace(E_R_N_No.Text)))
			{
				BillingDataService.Instance.Transport.E_R_N_No = E_R_N_No.Text;
			}
			if (!(String.IsNullOrEmpty(Total_Qty.Text) || String.IsNullOrWhiteSpace(Total_Qty.Text)))
			{
				BillingDataService.Instance.Transport.Total_Qty = Total_Qty.Text;
			}
			//ends

			//part 3 starts
			if (BillingDataService.Instance.Amount == null)
			{
				BillingDataService.Instance.Amount = new Amounts();
			}
			if (!(String.IsNullOrEmpty(Total_Of_Pages.Text) || String.IsNullOrWhiteSpace(Total_Of_Pages.Text)))
			{
				BillingDataService.Instance.Amount.Total_Of_Pages = Total_Of_Pages.Text;
			}
			if (Total_Each_Pages.Items.Count >= 1)
			{
				if (BillingDataService.Instance.Amount.Total_Each_Pages != null)
				{
					BillingDataService.Instance.Amount.Total_Each_Pages.Clear();
				}
				BillingDataService.Instance.Amount.Total_Each_Pages = new List<String>();
				foreach (var item in Total_Each_Pages.Items)
				{
					BillingDataService.Instance.Amount.Total_Each_Pages.Add(item.ToString());
				}
			}
			if (!(String.IsNullOrEmpty(Discount_Percentage.Text) || String.IsNullOrWhiteSpace(Discount_Percentage.Text)))
			{
				BillingDataService.Instance.Amount.Discount_Percentage = Discount_Percentage.Text;
			}
			if (!(String.IsNullOrEmpty(Discount_Amount.Text) || String.IsNullOrWhiteSpace(Discount_Amount.Text)))
			{
				BillingDataService.Instance.Amount.Discount_Amount = Discount_Amount.Text;
			}
			if (Tax_List_1.SelectedItem != null)
			{
				BillingDataService.Instance.Amount.Tax_1_Method = Tax_List_1.SelectedItem.ToString();
			}
			if (Tax_List_2.SelectedItem != null)
			{
				BillingDataService.Instance.Amount.Tax_2_Method = Tax_List_2.SelectedItem.ToString();
			}
			if (!(String.IsNullOrEmpty(Tax_1_Percentage.Text) || String.IsNullOrWhiteSpace(Tax_1_Percentage.Text)))
			{
				BillingDataService.Instance.Amount.Tax_1_Percentage = Tax_1_Percentage.Text;
			}
			if (!(String.IsNullOrEmpty(Tax_2_Percentage.Text) || String.IsNullOrWhiteSpace(Tax_2_Percentage.Text)))
			{
				BillingDataService.Instance.Amount.Tax_2_Percentage = Tax_2_Percentage.Text;
			}
			if (!(String.IsNullOrEmpty(Tax_1_Amount.Text) || String.IsNullOrWhiteSpace(Tax_1_Amount.Text)))
			{
				BillingDataService.Instance.Amount.Tax_1_Amount = Tax_1_Amount.Text;
			}
			if (!(String.IsNullOrEmpty(Tax_2_Amount.Text) || String.IsNullOrWhiteSpace(Tax_2_Amount.Text)))
			{
				BillingDataService.Instance.Amount.Tax_2_Amount = Tax_2_Amount.Text;
			}
			if (!(String.IsNullOrEmpty(Total_Main.Text) || String.IsNullOrWhiteSpace(Total_Main.Text)))
			{
				BillingDataService.Instance.Amount.Total = Total_Main.Text;
			}
			if (!(String.IsNullOrEmpty(Round_Off.Text) || String.IsNullOrWhiteSpace(Round_Off.Text)))
			{
				BillingDataService.Instance.Amount.Round_Off = Round_Off.Text;
			}
			if (!(String.IsNullOrEmpty(Gross_Bill_Amount.Text) || String.IsNullOrWhiteSpace(Gross_Bill_Amount.Text)))
			{
				BillingDataService.Instance.Amount.Gross_Bill_Amount = Gross_Bill_Amount.Text;
			}
		}

		public void MakeNull()
		{
			old_bill_number = null;
			old_industry_name = null;
			old_session = null;
			BillingDataService.Instance.BillNo = null;
			BillingDataService.Instance.Industry_Name = null;
			BillingDataService.Instance.Billing_Copy = null;
			BillingDataService.Instance.Page_No = 1;
			BillingDataService.Instance.Page_No_Show = "Page 0";
			BillingDataService.Instance.chosen_Listno = null;
			BillingDataService.Instance.Transport = new Transport_Detail();
			BillingDataService.Instance.chosen_customer = new Single_CustomerData();
			BillingDataService.Instance.Amount = new Amounts();
			BillingDataService.Instance.Total_Weight = null;
			BillingDataService.Instance.Total_Quantity = null;
			for (int i = BillingDataService.Instance.Item_For_Page.Count() - 1; i > 0; i--)
			{
				BillingDataService.Instance.Item_For_Page.RemoveAt(i);
			}
			BillingDataService.Instance.Item_For_Page[0].Total = 0.00d;
			for (int i = 0; i < BillingDataService.Instance.Item_For_Page[0].Items.Count(); i++)
			{
				BillingDataService.Instance.Item_For_Page[0].Items[i].Quantity = 0.00d;
				BillingDataService.Instance.Item_For_Page[0].Items[i].Item_Name = null;
				BillingDataService.Instance.Item_For_Page[0].Items[i].Item_Sub_Name = null;
				BillingDataService.Instance.Item_For_Page[0].Items[i].Rate = 0.00d;
				BillingDataService.Instance.Item_For_Page[0].Items[i].Weight = 0.00d;
				BillingDataService.Instance.Item_For_Page[0].Items[i].Amount = 0.00d;
				BillingDataService.Instance.Item_For_Page[0].Items[i].Chosen_Item = new Single_ItemData();
			}
		}

		public void Clear_From_Page()
		{
			foreach (Control control in GSTInvoicePage.Controls)
			{
				if (control is TextBox textBox)
				{
					textBox.Text = string.Empty;
				}
				else if (control is ComboBox comboBox)
				{
					comboBox.SelectedIndex = -1;
				}
				else if (control is CheckBox checkBox)
				{
					checkBox.Checked = false;
				}
			}
			Label quantitylabel = GSTInvoicePage.Controls["Total_Qty"] as Label;
			quantitylabel.Text = "0.000";

			foreach (Control control in GSTInvoiceItemsPage.Controls)
			{
				if (control is MyControl control1)
				{
					ComboBox itemComboBox = control1.Controls["Item_Name"] as ComboBox;
					itemComboBox.SelectedIndex = -1;

					ComboBox measurementComboBox = control1.Controls["Measurement"] as ComboBox;
					measurementComboBox.SelectedIndex = -1;
					measurementComboBox.Items.Clear();
					measurementComboBox.Items.Add("PC");
					measurementComboBox.Items.Add("Kg");
				}
				if (control is TextBox textBox)
				{
					textBox.Text = string.Empty;
				}
				else if (control is ComboBox comboBox)
				{
					comboBox.SelectedIndex = -1;
				}
				else if (control is CheckBox checkBox)
				{
					checkBox.Checked = false;
				}
			}

			for (int i = 0; i < 26; i++)
			{
				controlsList[i].ClearItems();
			}
			CurrentDate.Value = DateTime.Now;
			All_customers_name_display.Text = "";
			All_customers_name_display.SelectedIndex = -1;
		}

		private void customControl2_ButtonClicked(object sender, EventArgs e)
		{
			BillingDataService.Instance.Page_No += 1;
			BillingDataService.Instance.Page_No_Show = "Page " + BillingDataService.Instance.Page_No;
			if (BillingDataService.Instance.Item_For_Page.Count < BillingDataService.Instance.Page_No)
			{
				BillingDataService.Instance.Item_For_Page.Add(new ItemList());
				BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items = new ObservableCollection<Classes.Item>();
			}
			if (controlsList != null)
			{
				foreach (var ctrl in controlsList)
				{
					ctrl.Dispose();
				}
			}
			GSTInvoiceItemsPage.Controls.Clear();
			controlsList = new List<MyControl>();
			while (BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items.Count < 26)
			{
				BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items.Add(new Classes.Item());
			}
			for (int i = 0; i < 26; i++)
			{
				var control = new MyControl(i);
				control.Name = "myControl" + i;
				control.row_index = i;
				controlsList.Add(control);

				//GSTInvoiceItemsPage.Controls.Add(control);
			}
			var control2 = new MyControlHeading();
			GSTInvoiceItemsPage.Controls.Add(control2);
			var control4 = new MyControlButtons();
			control4.ButtonClicked += customControl1_ButtonClicked;
			control4.ButtonClicked2 += customControl2_ButtonClicked;
			GSTInvoiceItemsPage.Controls.Add(control4);
			GSTInvoiceItemsPage.Controls.AddRange(controlsList.ToArray());
			GSTInvoiceItemsPage.AutoScrollPosition = new Point(0, 0);
			var control3 = new MyControlTotal();
			GSTInvoiceItemsPage.Controls.Add(control3);
			control4 = new MyControlButtons();
			control4.ButtonClicked += customControl1_ButtonClicked;
			control4.ButtonClicked2 += customControl2_ButtonClicked;
			GSTInvoiceItemsPage.Controls.Add(control4);

			MyControl.Save_total();

			if (List_no_list_3.SelectedItem != null)
			{
				for (int i = 0; i < 26; i++)
				{
					controlsList[i].LoadItems(i, List_no_list_3.SelectedItem.ToString());
				}
			}
			controlsList[0].FocusOnFirstBox();

			MyControl.Load_total();
		}

		private void customControl1_ButtonClicked(object sender, EventArgs e)
		{
			if (BillingDataService.Instance.Page_No <= 1)
			{
				GSTInvoiceItemsPage.Visible = false;
				temp_calculate = 0.00d;
				weight_calculate = 0.00d;
				quantity_calculate = 0.00d;
				Total_Each_Pages.Items.Clear();
				Carry_Forward_Each_Pages.Items.Clear();
				int count2 = 0;
				foreach (ItemList list_temp in BillingDataService.Instance.Item_For_Page)
				{
					Total_Each_Pages.Items.Add("Page " + (count2 + 1).ToString() + ": " + list_temp.Total.ToString());
					if (count2 < BillingDataService.Instance.Item_For_Page.Count - 1)
					{
						Carry_Forward_Each_Pages.Items.Add("Page " + (count2 + 1).ToString() + ": " + list_temp.Total.ToString());
					}
					temp_calculate += list_temp.Total;
					foreach (Item list_temp_child in list_temp.Items)
					{
						weight_calculate += (list_temp_child.Weight * list_temp_child.Quantity);
						quantity_calculate += list_temp_child.Quantity;
					}
					count2++;
				}
				Total_Of_Pages.Text = temp_calculate.ToString("F");
				Total_Weight.Text = weight_calculate.ToString("F");
				Total_Qty.Text = quantity_calculate.ToString("F3");
				menuStrip1.Visible = true;
				DiscountChanged();
				Bill_No.Focus();
			}
			else
			{
				BillingDataService.Instance.Page_No -= 1;
				BillingDataService.Instance.Page_No_Show = "Page " + BillingDataService.Instance.Page_No;
				if (controlsList != null)
				{
					foreach (var ctrl in controlsList)
					{
						ctrl.Dispose();
					}
				}
				GSTInvoiceItemsPage.Controls.Clear();
				controlsList = new List<MyControl>();

				MyControl.Save_total();

				for (int i = 0; i < 26; i++)
				{
					var control = new MyControl(i);
					control.Name = "myControl" + i;
					control.row_index = i;
					controlsList.Add(control);

					//GSTInvoiceItemsPage.Controls.Add(control);
				}
				var control2 = new MyControlHeading();
				GSTInvoiceItemsPage.Controls.Add(control2);
				var control4 = new MyControlButtons();
				control4.ButtonClicked += customControl1_ButtonClicked;
				control4.ButtonClicked2 += customControl2_ButtonClicked;
				GSTInvoiceItemsPage.Controls.Add(control4);
				GSTInvoiceItemsPage.Controls.AddRange(controlsList.ToArray());
				GSTInvoiceItemsPage.AutoScrollPosition = new Point(0, 0);
				var control3 = new MyControlTotal();
				GSTInvoiceItemsPage.Controls.Add(control3);
				control4 = new MyControlButtons();
				control4.ButtonClicked += customControl1_ButtonClicked;
				control4.ButtonClicked2 += customControl2_ButtonClicked;
				GSTInvoiceItemsPage.Controls.Add(control4);

				if (List_no_list_3.SelectedItem != null)
				{
					for (int i = 0; i < 26; i++)
					{
						controlsList[i].LoadItems(i, List_no_list_3.SelectedItem.ToString());
					}
				}
				controlsList[0].FocusOnFirstBox();

				MyControl.Load_total();
			}
		}

		private void SaveBill_Click(object sender, EventArgs e)
		{
			if (String.IsNullOrEmpty(Chosen_Industry_Name.Text) || String.IsNullOrWhiteSpace(Chosen_Industry_Name.Text))
			{
				string message = "You did not entered Industry name!!!";
				string caption = "Error Detected in Input";
				MessageBoxButtons buttons = MessageBoxButtons.OK;
				DialogResult result;

				// Displays the MessageBox.
				result = MessageBox.Show(message, caption, buttons);
				return;
			}

			Save_To_Data();
			int count_occurrence = 0;

			SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

			connection.Open();

			int billno;
			int.TryParse(Bill_No.Text, out billno);

			using (SqlCommand cmd = new SqlCommand("select count(*) from Retail where billno = @billno and Industry_Name = @Industry_Name and session=@session", connection))
			{
				cmd.Parameters.AddWithValue("@billno", billno.ToString());
				cmd.Parameters.AddWithValue("@Industry_Name", Chosen_Industry_Name.Text);
				cmd.Parameters.AddWithValue("@session", Session_choice.Text);
				using (SqlDataReader reader = cmd.ExecuteReader())
				{
					while (reader.Read())
					{
						count_occurrence = reader.GetInt32(0);
					}
				}
			}

			if (billno <= 0)
			{
				string message = "You entered wrong bill no";
				string caption = "Error Detected in Input";
				MessageBoxButtons buttons = MessageBoxButtons.OK;
				DialogResult result;

				// Displays the MessageBox.
				result = MessageBox.Show(message, caption, buttons);
				return;
			}

			for (int i = 0; i < BillingDataService.Instance.Item_For_Page.Count(); i++)
			{
				if (count_occurrence == 0)
				{
					using (SqlCommand cmd = new SqlCommand(@"Insert into Retail values(@billno, @billdate, @customerno, @customername, @customeraddress, @customercity, @customergstin, @customerdate, @customerstate, @customerstatecode, @listno, @transportname, @destination, @freight, @l_r_no, @transportdate, @p_mark, @hsn_code, @total_weight, @e_r_n_no, @total_qty, @page_total, @total_of_pages, @discount, @discount_amount, @cgst, @cgst_amount, @sgst, @sgst_amount, @igst, @igst_amount, @total, @round_off, @gross_bill_amount,
														@qty_1, @itemname1, @itemsubname1, @weight1, @rate1, @measurement1, @amount1,
														@qty_2, @itemname2, @itemsubname2, @weight2, @rate2, @measurement2, @amount2,
														@qty_3, @itemname3, @itemsubname3, @weight3, @rate3, @measurement3, @amount3,
														@qty_4, @itemname4, @itemsubname4, @weight4, @rate4, @measurement4, @amount4,
														@qty_5, @itemname5, @itemsubname5, @weight5, @rate5, @measurement5, @amount5,
														@qty_6, @itemname6, @itemsubname6, @weight6, @rate6, @measurement6, @amount6,
														@qty_7, @itemname7, @itemsubname7, @weight7, @rate7, @measurement7, @amount7,
														@qty_8, @itemname8, @itemsubname8, @weight8, @rate8, @measurement8, @amount8,
														@qty_9, @itemname9, @itemsubname9, @weight9, @rate9, @measurement9, @amount9,
														@qty_10, @itemname10, @itemsubname10, @weight10, @rate10, @measurement10, @amount10,
														@qty_11, @itemname11, @itemsubname11, @weight11, @rate11, @measurement11, @amount11,
														@qty_12, @itemname12, @itemsubname12, @weight12, @rate12, @measurement12, @amount12,
														@qty_13, @itemname13, @itemsubname13, @weight13, @rate13, @measurement13, @amount13,
														@qty_14, @itemname14, @itemsubname14, @weight14, @rate14, @measurement14, @amount14,
														@qty_15, @itemname15, @itemsubname15, @weight15, @rate15, @measurement15, @amount15,
														@qty_16, @itemname16, @itemsubname16, @weight16, @rate16, @measurement16, @amount16,
														@qty_17, @itemname17, @itemsubname17, @weight17, @rate17, @measurement17, @amount17,
														@qty_18, @itemname18, @itemsubname18, @weight18, @rate18, @measurement18, @amount18,
														@qty_19, @itemname19, @itemsubname19, @weight19, @rate19, @measurement19, @amount19,
														@qty_20, @itemname20, @itemsubname20, @weight20, @rate20, @measurement20, @amount20,
														@qty_21, @itemname21, @itemsubname21, @weight21, @rate21, @measurement21, @amount21,
														@qty_22, @itemname22, @itemsubname22, @weight22, @rate22, @measurement22, @amount22,
														@qty_23, @itemname23, @itemsubname23, @weight23, @rate23, @measurement23, @amount23,
														@qty_24, @itemname24, @itemsubname24, @weight24, @rate24, @measurement24, @amount24,
														@qty_25, @itemname25, @itemsubname25, @weight25, @rate25, @measurement25, @amount25,
														@qty_26, @itemname26, @itemsubname26, @weight26, @rate26, @measurement26, @amount26,
														@Industry_Name, @session)", connection))
					{

						cmd.Parameters.AddWithValue("@billno", ((object)billno.ToString()) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@Industry_Name", ((object)BillingDataService.Instance.Industry_Name) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@session", ((object)Session_choice.Text) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@billdate", ((object)CurrentDate.Value.ToString("yyyy-MM-dd")) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@customerno", ((object)BillingDataService.Instance.chosen_customer.CustomerNo) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@customername", ((object)BillingDataService.Instance.chosen_customer.Name) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@customeraddress", ((object)BillingDataService.Instance.chosen_customer.Address) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@customercity", ((object)BillingDataService.Instance.chosen_customer.City) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@customergstin", ((object)BillingDataService.Instance.chosen_customer.GSTIN) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@customerdate", ((object)BillingDataService.Instance.chosen_customer.Date) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@customerstate", ((object)BillingDataService.Instance.chosen_customer.State) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@customerstatecode", ((object)BillingDataService.Instance.chosen_customer.StateCode) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@listno", ((object)BillingDataService.Instance.chosen_Listno) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@transportname", ((object)BillingDataService.Instance.Transport.Transport) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@destination", ((object)BillingDataService.Instance.Transport.Destination) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@freight", ((object)BillingDataService.Instance.Transport.Freight) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@l_r_no", ((object)BillingDataService.Instance.Transport.L_R_No) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@transportdate", ((object)BillingDataService.Instance.Transport.Transport_date) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@p_mark", ((object)BillingDataService.Instance.Transport.P_Mark) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@hsn_code", ((object)BillingDataService.Instance.Transport.HSN_Code) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@total_weight", ((object)BillingDataService.Instance.Transport.Total_Weight) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@e_r_n_no", ((object)BillingDataService.Instance.Transport.E_R_N_No) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@total_qty", ((object)BillingDataService.Instance.Transport.Total_Qty) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@page_total", ((object)BillingDataService.Instance.Item_For_Page[i].Total) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@total_of_pages", ((object)BillingDataService.Instance.Amount.Total_Of_Pages) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@discount", ((object)BillingDataService.Instance.Amount.Discount_Percentage) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@discount_amount", ((object)BillingDataService.Instance.Amount.Discount_Amount) ?? DBNull.Value);
						if (BillingDataService.Instance.Amount != null)
						{
							if (BillingDataService.Instance.Amount.Tax_1_Method == "CGST")
							{
								cmd.Parameters.AddWithValue("@cgst", ((object)BillingDataService.Instance.Amount.Tax_1_Percentage) ?? DBNull.Value);
								cmd.Parameters.AddWithValue("@cgst_amount", ((object)BillingDataService.Instance.Amount.Tax_1_Amount) ?? DBNull.Value);
							}
							else if (BillingDataService.Instance.Amount.Tax_2_Method == "CGST")
							{
								cmd.Parameters.AddWithValue("@cgst", ((object)BillingDataService.Instance.Amount.Tax_2_Percentage) ?? DBNull.Value);
								cmd.Parameters.AddWithValue("@cgst_amount", ((object)BillingDataService.Instance.Amount.Tax_2_Amount) ?? DBNull.Value);
							}
							else
							{
								cmd.Parameters.AddWithValue("@cgst", "0");
								cmd.Parameters.AddWithValue("@cgst_amount", "0.00");
							}

							if (BillingDataService.Instance.Amount.Tax_1_Method == "SGST")
							{
								cmd.Parameters.AddWithValue("@sgst", ((object)BillingDataService.Instance.Amount.Tax_1_Percentage) ?? DBNull.Value);
								cmd.Parameters.AddWithValue("@sgst_amount", ((object)BillingDataService.Instance.Amount.Tax_1_Amount) ?? DBNull.Value);
							}
							else if (BillingDataService.Instance.Amount.Tax_2_Method == "SGST")
							{
								cmd.Parameters.AddWithValue("@sgst", ((object)BillingDataService.Instance.Amount.Tax_2_Percentage) ?? DBNull.Value);
								cmd.Parameters.AddWithValue("@sgst_amount", ((object)BillingDataService.Instance.Amount.Tax_2_Amount) ?? DBNull.Value);
							}
							else
							{
								cmd.Parameters.AddWithValue("@sgst", "0");
								cmd.Parameters.AddWithValue("@sgst_amount", "0.00");
							}

							if (BillingDataService.Instance.Amount.Tax_1_Method == "IGST")
							{
								cmd.Parameters.AddWithValue("@igst", ((object)BillingDataService.Instance.Amount.Tax_1_Percentage) ?? DBNull.Value);
								cmd.Parameters.AddWithValue("@igst_amount", ((object)BillingDataService.Instance.Amount.Tax_1_Amount) ?? DBNull.Value);
							}
							else if (BillingDataService.Instance.Amount.Tax_2_Method == "IGST")
							{
								cmd.Parameters.AddWithValue("@igst", ((object)BillingDataService.Instance.Amount.Tax_2_Percentage) ?? DBNull.Value);
								cmd.Parameters.AddWithValue("@igst_amount", ((object)BillingDataService.Instance.Amount.Tax_2_Amount) ?? DBNull.Value);
							}
							else
							{
								cmd.Parameters.AddWithValue("@igst", "0");
								cmd.Parameters.AddWithValue("@igst_amount", "0.00");
							}
						}
						else
						{
							cmd.Parameters.AddWithValue("@cgst", "0");
							cmd.Parameters.AddWithValue("@cgst_amount", "0.00");
							cmd.Parameters.AddWithValue("@sgst", "0");
							cmd.Parameters.AddWithValue("@sgst_amount", "0.00");
							cmd.Parameters.AddWithValue("@igst", "0");
							cmd.Parameters.AddWithValue("@igst_amount", "0.00");
						}
						cmd.Parameters.AddWithValue("@total", ((object)BillingDataService.Instance.Amount.Total) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@round_off", ((object)BillingDataService.Instance.Amount.Round_Off) ?? DBNull.Value);
						cmd.Parameters.AddWithValue("@gross_bill_amount", ((object)BillingDataService.Instance.Amount.Gross_Bill_Amount) ?? DBNull.Value);

						for (int j = 1; j < 27; j++)
						{
							cmd.Parameters.AddWithValue("@qty_" + j.ToString(), ((object)BillingDataService.Instance.Item_For_Page[i].Items[j - 1].Quantity) ?? DBNull.Value);
							cmd.Parameters.AddWithValue("@itemname" + j.ToString(), ((object)BillingDataService.Instance.Item_For_Page[i].Items[j - 1].Item_Name) ?? DBNull.Value);
							cmd.Parameters.AddWithValue("@itemsubname" + j.ToString(), ((object)BillingDataService.Instance.Item_For_Page[i].Items[j - 1].Item_Sub_Name) ?? DBNull.Value);
							cmd.Parameters.AddWithValue("@weight" + j.ToString(), ((object)BillingDataService.Instance.Item_For_Page[i].Items[j - 1].Weight) ?? DBNull.Value);
							cmd.Parameters.AddWithValue("@rate" + j.ToString(), ((object)BillingDataService.Instance.Item_For_Page[i].Items[j - 1].Rate) ?? DBNull.Value);
							cmd.Parameters.AddWithValue("@measurement" + j.ToString(), ((object)BillingDataService.Instance.Item_For_Page[i].Items[j - 1].Measurement) ?? DBNull.Value);
							cmd.Parameters.AddWithValue("@amount" + j.ToString(), ((object)BillingDataService.Instance.Item_For_Page[i].Items[j - 1].Amount) ?? DBNull.Value);
						}
						cmd.ExecuteNonQuery();
					}
				}
				else
				{
					string message = "You entered already existing bill no!!!";
					string caption = "Error Detected in Input";
					MessageBoxButtons buttons = MessageBoxButtons.OK;
					DialogResult result;

					// Displays the MessageBox.
					result = MessageBox.Show(message, caption, buttons);
				}
			}

			connection.Close();
			if (Session_choice.Text != null)
			{
				old_session = Session_choice.Text;
			}
			else
			{
				old_session = null;
			}
			if (Chosen_Industry_Name.Text != null)
			{
				old_industry_name = Chosen_Industry_Name.Text;
			}
			else
			{
				old_industry_name = null;
			}
			if (Bill_No.Text != null)
			{
				old_bill_number = Bill_No.Text;
			}
			else
			{
				old_bill_number = null;
			}

			Session_List_Update();
		}

		private void PrintBill_Click(object sender, EventArgs e)
		{
			if (String.IsNullOrEmpty(Chosen_Industry_Name.Text) || String.IsNullOrWhiteSpace(Chosen_Industry_Name.Text))
			{
				string message = "You did not entered Industry name!!!";
				string caption = "Error Detected in Input";
				MessageBoxButtons buttons = MessageBoxButtons.OK;
				DialogResult result;

				// Displays the MessageBox.
				result = MessageBox.Show(message, caption, buttons);
				return;
			}

			Save_To_Data();

			Word_Saving.Word_Saver(Word_Formatter.FullFormat(Chosen_Industry_Name.Text));

			//System.Diagnostics.Process.Start(@"D:\Document.doc");
			var p1 = new Process();
			p1.StartInfo = new ProcessStartInfo(@"D:\Document.doc")
			{
				UseShellExecute = true
			};
			p1.Start();
		}

		private void AddBill_Click(object sender, EventArgs e)
		{
			if (String.IsNullOrEmpty(Chosen_Industry_Name.Text) || String.IsNullOrWhiteSpace(Chosen_Industry_Name.Text))
			{
				string message = "You did not entered Industry name";
				string caption = "Error Detected in Input";
				MessageBoxButtons buttons = MessageBoxButtons.OK;
				DialogResult result;

				// Displays the MessageBox.
				result = MessageBox.Show(message, caption, buttons);
				return;
			}

			int check_occurrence = 0;
			int BillNo_int = 0;

			SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

			connection.Open();

			using (SqlCommand cmd = new SqlCommand("select Count(*), Max(cast(billno as int)) from Retail where Industry_Name = @Industry_Name and session=@session", connection))
			{
				cmd.Parameters.AddWithValue("@Industry_Name", Chosen_Industry_Name.Text);
				cmd.Parameters.AddWithValue("@session", Session_choice.Text);
				using (SqlDataReader reader = cmd.ExecuteReader())
				{
					while (reader.Read())
					{
						check_occurrence = reader.GetInt32(0);
						if (check_occurrence > 0)
						{
							BillNo_int = reader.GetInt32(1);
							BillNo_int += 1;
						}
						else
						{
							BillNo_int = 1;
						}
					}
				}
			}

			Bill_No.Text = BillNo_int.ToString();
		}

		private void DisplayBill_Click(object sender, EventArgs e)
		{
			if (String.IsNullOrEmpty(Chosen_Industry_Name.Text) || String.IsNullOrWhiteSpace(Chosen_Industry_Name.Text))
			{
				string message = "You did not entered Industry name!!!";
				string caption = "Error Detected in Input";
				MessageBoxButtons buttons = MessageBoxButtons.OK;
				DialogResult result;

				// Displays the MessageBox.
				result = MessageBox.Show(message, caption, buttons);
				return;
			}

			MyDialogForm dialog = new MyDialogForm();

			if (dialog.ShowDialog() == DialogResult.OK)
			{
				string display_bill_no = dialog.InputText;
				int display_bill_no_int = 0;
				int.TryParse(display_bill_no, out display_bill_no_int);
				if (display_bill_no_int <= 0)
				{
					string message = "You entered wrong bill no!!!";
					string caption = "Error Detected in Input";
					MessageBoxButtons buttons = MessageBoxButtons.OK;
					DialogResult result;

					// Displays the MessageBox.
					result = MessageBox.Show(message, caption, buttons);
					return;
				}
				display_bill_no = display_bill_no_int.ToString();



				int count_occurrence = 0;
				SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

				connection.Open();

				using (SqlCommand cmd = new SqlCommand("select count(*) from Retail where billno = @billno and Industry_Name = @Industry_Name and session=@session", connection))
				{
					cmd.Parameters.AddWithValue("@billno", display_bill_no);
					cmd.Parameters.AddWithValue("@Industry_Name", Chosen_Industry_Name.Text);
					cmd.Parameters.AddWithValue("@session", Session_choice.Text);
					using (SqlDataReader reader = cmd.ExecuteReader())
					{
						while (reader.Read())
						{
							count_occurrence = reader.GetInt32(0);
						}
					}
				}

				if (count_occurrence != 0)
				{
					int count = 0;
					using (SqlCommand cmd = new SqlCommand("select * from Retail where billno = @billno and Industry_Name = @Industry_Name and session=@session", connection))
					{
						cmd.Parameters.AddWithValue("@billno", display_bill_no);
						cmd.Parameters.AddWithValue("@Industry_Name", Chosen_Industry_Name.Text);
						cmd.Parameters.AddWithValue("@session", Session_choice.Text);
						using (SqlDataReader reader = cmd.ExecuteReader())
						{
							while (reader.Read())
							{
								if (count == 0)
								{
									Bill_No.Text = reader.GetString(0);
									Chosen_Industry_Name.Text = reader.IsDBNull(216) ? null : reader.GetString(216);
									CurrentDate.Value = reader.GetDateTime(1);
									All_customers_name_display.Text = reader.IsDBNull(3) ? null : reader.GetString(3);
									Address_2.Text = reader.IsDBNull(4) ? null : reader.GetString(4);
									City_2.Text = reader.IsDBNull(5) ? null : reader.GetString(5);
									GSTIN_2.Text = reader.IsDBNull(6) ? null : reader.GetString(6);
									Customer_GSTIN_Date.Text = reader.IsDBNull(7) ? null : reader.GetString(7);
									State_2.Text = reader.IsDBNull(8) ? null : reader.GetString(8);
									StateCode_2.Text = reader.IsDBNull(9) ? null : reader.GetString(9);
									List_no_list_3.Text = reader.IsDBNull(10) ? null : reader.GetString(10);
									Transport.Text = reader.IsDBNull(11) ? null : reader.GetString(11);
									Destination.Text = reader.IsDBNull(12) ? null : reader.GetString(12);
									Freight.Text = reader.IsDBNull(13) ? null : reader.GetString(13);
									L_R_No.Text = reader.IsDBNull(14) ? null : reader.GetString(14);
									Transport_Date.Text = reader.IsDBNull(15) ? null : reader.GetString(15);
									P_Mark.Text = reader.IsDBNull(16) ? null : reader.GetString(16);
									HSN_Code.Text = reader.IsDBNull(17) ? null : reader.GetString(17);
									Total_Weight.Text = reader.IsDBNull(18) ? null : reader.GetString(18);
									E_R_N_No.Text = reader.IsDBNull(19) ? null : reader.GetString(19);
									Total_Qty.Text = reader.IsDBNull(20) ? null : reader.GetString(20);
									Total_Of_Pages.Text = reader.IsDBNull(22) ? null : reader.GetString(22);
									Discount_Percentage.Text = reader.IsDBNull(23) ? null : reader.GetString(23);
									Discount_Amount.Text = reader.IsDBNull(24) ? null : reader.GetString(24);

									if (!Tax_List_1.Items.Contains("CGST"))
									{
										Tax_List_1.Items.Add("CGST");
									}
									if (!Tax_List_1.Items.Contains("SGST"))
									{
										Tax_List_1.Items.Add("SGST");
									}
									if (!Tax_List_1.Items.Contains("IGST"))
									{
										Tax_List_1.Items.Add("IGST");
									}
									if (!Tax_List_2.Items.Contains("CGST"))
									{
										Tax_List_2.Items.Add("CGST");
									}
									if (!Tax_List_2.Items.Contains("SGST"))
									{
										Tax_List_2.Items.Add("SGST");
									}
									if (!Tax_List_2.Items.Contains("IGST"))
									{
										Tax_List_2.Items.Add("IGST");
									}
									if (!Tax_List_1.Items.Contains(" "))
									{
										Tax_List_1.Items.Add(" ");
									}
									if (!Tax_List_2.Items.Contains(" "))
									{
										Tax_List_2.Items.Add(" ");
									}
									Tax_List_1.Text = " ";
									Tax_List_2.Text = " ";
									Tax_1_Percentage.Text = "0";
									Tax_2_Percentage.Text = "0";
									if (!reader.IsDBNull(25))
									{
										if (reader.GetString(25) != "0")
										{
											Tax_List_1.Text = "CGST";
											Tax_List_1.Items.Remove(" ");
											Tax_1_Percentage.Text = reader.GetString(25);
											if (!reader.IsDBNull(27))
											{
												if (reader.GetString(27) != "0")
												{
													Tax_List_2.Text = "SGST";
													Tax_List_2.Items.Remove(" ");
													Tax_2_Percentage.Text = reader.GetString(27);
												}
											}
										}
									}
									if (!reader.IsDBNull(29))
									{
										if (reader.GetString(29) != "0")
										{
											Tax_List_1.Text = "IGST";
											Tax_1_Percentage.Text = reader.GetString(29);
											Tax_List_2.Text = " ";
											Tax_2_Percentage.Text = "0";
										}
									}

									Tax_1_Amount.Text = "0.00";
									Tax_2_Amount.Text = "0.00";

									if (!reader.IsDBNull(26))
									{
										if (reader.GetString(26) != "0.00")
										{
											Tax_1_Amount.Text = reader.GetString(26);
											if (!reader.IsDBNull(28))
											{
												if (reader.GetString(28) != "0.00")
												{
													Tax_2_Amount.Text = reader.GetString(28);
												}
											}
										}
									}
									if (!reader.IsDBNull(30))
									{
										if (reader.GetString(30) != "0.00")
										{
											Tax_1_Amount.Text = reader.GetString(30);
											Tax_2_Amount.Text = "0.00";
										}
									}

									Total_Main.Text = reader.IsDBNull(31) ? null : reader.GetString(31);
									Round_Off.Text = reader.IsDBNull(32) ? null : reader.GetString(32);
									Gross_Bill_Amount.Text = reader.IsDBNull(33) ? null : reader.GetString(33);

									Total_Each_Pages.Items.Clear();
									Carry_Forward_Each_Pages.Items.Clear();
								}
								if (count == 0)
								{
									BillingDataService.Instance.Item_For_Page = new List<ItemList>();
								}
								BillingDataService.Instance.Item_For_Page.Add(new ItemList());
								BillingDataService.Instance.Item_For_Page[count].Items = new ObservableCollection<Classes.Item>();
								for (int i = 0; i < 26; i++)
								{
									BillingDataService.Instance.Item_For_Page[count].Items.Add(new Classes.Item());
									BillingDataService.Instance.Item_For_Page[count].Items[i].Chosen_Item = new Single_ItemData();

									BillingDataService.Instance.Item_For_Page[count].Items[i].Quantity = reader.IsDBNull(34 + (7 * i))
										? 0.00d
										: Convert.ToDouble(reader.GetDecimal(34 + (7 * i)));

									BillingDataService.Instance.Item_For_Page[count].Items[i].Item_Name = reader.IsDBNull(35 + (7 * i))
										? null
										: reader.GetString(35 + (7 * i));

									BillingDataService.Instance.Item_For_Page[count].Items[i].Item_Sub_Name = reader.IsDBNull(36 + (7 * i))
										? null
										: reader.GetString(36 + (7 * i));

									BillingDataService.Instance.Item_For_Page[count].Items[i].Weight = reader.IsDBNull(37 + (7 * i))
										? 0.0d
										: Convert.ToDouble(reader.GetDecimal(37 + (7 * i)));

									BillingDataService.Instance.Item_For_Page[count].Items[i].Rate = reader.IsDBNull(38 + (7 * i))
										? 0.0d
										: Convert.ToDouble(reader.GetDecimal(38 + (7 * i)));

									BillingDataService.Instance.Item_For_Page[count].Items[i].Measurement = reader.IsDBNull(39 + (7 * i))
										? null
										: reader.GetString(39 + (7 * i));

									BillingDataService.Instance.Item_For_Page[count].Items[i].Amount = reader.IsDBNull(40 + (7 * i))
										? 0.0d
										: Convert.ToDouble(reader.GetDecimal(40 + (7 * i)));
								}
								if (!reader.IsDBNull(21))
								{
									temp_number_conversion = 0.0d;
									Double.TryParse(reader.GetString(21), out temp_number_conversion);
									BillingDataService.Instance.Item_For_Page[count].Total = temp_number_conversion;
								}
								else
								{
									BillingDataService.Instance.Item_For_Page[count].Total = 0.0d;
								}
								if (!reader.IsDBNull(21))
								{
									Total_Each_Pages.Items.Add(reader.GetString(21));
								}
								count++;
							}
						}
					}
				}
				connection.Close();
				Save_To_Data();

				//making a copy
				BillingDataService.Instance.Billing_Copy = new BillingCopy();
				if (BillingDataService.Instance.BillNo != null)
				{
					BillingDataService.Instance.Billing_Copy.BillNo = BillingDataService.Instance.BillNo;
				}
				else
				{
					BillingDataService.Instance.Billing_Copy.BillNo = null;
				}

				if (BillingDataService.Instance.Chosen_Date != DateTime.MinValue)
				{
					BillingDataService.Instance.Billing_Copy.Chosen_Date = BillingDataService.Instance.Chosen_Date;
				}
				else
				{
					BillingDataService.Instance.Billing_Copy.Chosen_Date = DateTime.Now;
				}

				if (BillingDataService.Instance.chosen_customer != null)
				{
					BillingDataService.Instance.Billing_Copy.chosen_customer = BillingDataService.Instance.chosen_customer;
				}
				else
				{
					BillingDataService.Instance.Billing_Copy.chosen_customer = null;
				}

				if (BillingDataService.Instance.chosen_Listno != null)
				{
					BillingDataService.Instance.Billing_Copy.chosen_Listno = BillingDataService.Instance.chosen_Listno;
				}
				else
				{
					BillingDataService.Instance.Billing_Copy.chosen_Listno = null;
				}

				if (BillingDataService.Instance.Transport != null)
				{
					BillingDataService.Instance.Billing_Copy.Transport = BillingDataService.Instance.Transport;
				}
				else
				{
					BillingDataService.Instance.Billing_Copy.Transport = null;
				}

				if (BillingDataService.Instance.Amount != null)
				{
					BillingDataService.Instance.Billing_Copy.Amount = BillingDataService.Instance.Amount;
				}
				else
				{
					BillingDataService.Instance.Billing_Copy.Amount = null;
				}

				BillingDataService.Instance.Billing_Copy.Page_No = BillingDataService.Instance.Page_No;

				if (BillingDataService.Instance.Item_For_Page != null)
				{
					BillingDataService.Instance.Billing_Copy.Item_For_Page = BillingDataService.Instance.Item_For_Page;
				}
				else
				{
					BillingDataService.Instance.Billing_Copy.Item_For_Page = null;
				}

				if (BillingDataService.Instance.Total_Weight != null)
				{
					BillingDataService.Instance.Billing_Copy.Total_Weight = BillingDataService.Instance.Total_Weight;
				}
				else
				{
					BillingDataService.Instance.Billing_Copy.Total_Weight = null;
				}

				if (BillingDataService.Instance.Total_Quantity != null)
				{
					BillingDataService.Instance.Billing_Copy.Total_Quantity = BillingDataService.Instance.Total_Quantity;
				}
				else
				{
					BillingDataService.Instance.Billing_Copy.Total_Quantity = null;
				}
				if (session != null)
				{
					old_session = Session_choice.Text;
				}
				else
				{
					old_session = null;
				}
				if (Chosen_Industry_Name.Text != null)
				{
					old_industry_name = Chosen_Industry_Name.Text;
				}
				else
				{
					old_industry_name = null;
				}
				if (Bill_No.Text != null)
				{
					old_bill_number = Bill_No.Text;
				}
				else
				{
					old_bill_number = null;
				}

				if (controlsList != null)
				{
					foreach (var ctrl in controlsList)
					{
						ctrl.Dispose();
					}
				}
				GSTInvoiceItemsPage.Controls.Clear();

				MyControl.Save_total();

				controlsList = new List<MyControl>();

				for (int i = 0; i < 26; i++)
				{
					var control = new MyControl(i);
					control.Name = "myControl" + i;
					control.row_index = i;
					controlsList.Add(control);

					//GSTInvoiceItemsPage.Controls.Add(control);
				}
				var control2 = new MyControlHeading();
				GSTInvoiceItemsPage.Controls.Add(control2);
				var control4 = new MyControlButtons();
				control4.ButtonClicked += customControl1_ButtonClicked;
				control4.ButtonClicked2 += customControl2_ButtonClicked;
				GSTInvoiceItemsPage.Controls.Add(control4);
				GSTInvoiceItemsPage.Controls.AddRange(controlsList.ToArray());
				GSTInvoiceItemsPage.AutoScrollPosition = new Point(0, 0);
				var control3 = new MyControlTotal();
				GSTInvoiceItemsPage.Controls.Add(control3);
				control4 = new MyControlButtons();
				control4.ButtonClicked += customControl1_ButtonClicked;
				control4.ButtonClicked2 += customControl2_ButtonClicked;
				GSTInvoiceItemsPage.Controls.Add(control4);

				if (List_no_list_3.SelectedItem != null)
				{
					for (int i = 0; i < 26; i++)
					{
						controlsList[i].LoadItems(i, List_no_list_3.SelectedItem.ToString());
					}
				}

				MyControl.Load_total();
				dialog.Close();
			}
		}

		public void Delete_Bill()
		{
			if (String.IsNullOrEmpty(Chosen_Industry_Name.Text) || String.IsNullOrWhiteSpace(Chosen_Industry_Name.Text))
			{
				string message = "You did not entered Industry name!!!";
				string caption = "Error Detected in Input";
				MessageBoxButtons buttons = MessageBoxButtons.OK;
				DialogResult result;

				// Displays the MessageBox.
				result = MessageBox.Show(message, caption, buttons);
				return;
			}

			int count_occurrence = 0;
			SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

			connection.Open();

			using (SqlCommand cmd = new SqlCommand("select count(*) from Retail where billno = @billno and Industry_Name = @Industry_Name and session=@session", connection))
			{
				cmd.Parameters.AddWithValue("@billno", old_bill_number);
				cmd.Parameters.AddWithValue("@Industry_Name", old_industry_name);
				cmd.Parameters.AddWithValue("@session", old_session);

				using (SqlDataReader reader = cmd.ExecuteReader())
				{
					while (reader.Read())
					{
						count_occurrence = reader.GetInt32(0);
					}
				}
			}

			if (count_occurrence != 0)
			{
				using (SqlCommand cmd = new SqlCommand("Delete from Retail where billno = @billno and Industry_Name = @Industry_Name and session=@session", connection))
				{
					cmd.Parameters.AddWithValue("@billno", old_bill_number);
					cmd.Parameters.AddWithValue("@Industry_Name", old_industry_name);
					cmd.Parameters.AddWithValue("@session", old_session);
					cmd.ExecuteNonQuery();
				}
			}
			connection.Close();
		}

		private void DeleteBill_Click(object sender, EventArgs e)
		{
			String industry_name = Chosen_Industry_Name.Text;
			Delete_Bill();
			MakeNull();
			Clear_From_Page();
			Chosen_Industry_Name.Text = industry_name;
			Session_List_Update();
		}

		private void ModifyBill_Click(object sender, EventArgs e)
		{
			Delete_Bill();
			SaveBill_Click(sender, e);
			Session_List_Update();
		}

		private void Freight_Leave(object sender, EventArgs e)
		{
			if (!(String.IsNullOrEmpty(Freight.Text) || String.IsNullOrWhiteSpace(Freight.Text)))
			{
				if (IsNumeric(Freight.Text))
				{
					if (!Freight.Text.Contains(".00"))
					{
						Freight.Text = Freight.Text + ".00";
					}
				}
			}
		}

		private void BillSlip_Click(object sender, EventArgs e)
		{
			Save_To_Data();
			Slip_Word_Saving.SlipWordSaver(Slip_Formatting.Formatter());

			var p1 = new Process();
			p1.StartInfo = new ProcessStartInfo(@"D:\Document Slip.doc")
			{
				UseShellExecute = true
			};
			p1.Start();
		}

		private void Bill_No_TextChanged(object sender, EventArgs e)
		{

		}

		private void StateCode_2_TextChanged(object sender, EventArgs e)
		{
			if (StateCode_2.Text == "03")
			{
				if (!Tax_List_1.Items.Contains("CGST"))
				{
					Tax_List_1.Items.Add("CGST");
				}
				if (!Tax_List_1.Items.Contains("SGST"))
				{
					Tax_List_1.Items.Add("SGST");
				}
				if (Tax_List_1.Items.Contains("IGST"))
				{
					Tax_List_1.Items.Remove("IGST");
				}
				if (Tax_List_1.Items.Contains(" "))
				{
					Tax_List_1.Items.Remove(" ");
				}

				if (!Tax_List_2.Items.Contains("CGST"))
				{
					Tax_List_2.Items.Add("CGST");
				}
				if (!Tax_List_2.Items.Contains("SGST"))
				{
					Tax_List_2.Items.Add("SGST");
				}
				if (Tax_List_2.Items.Contains("IGST"))
				{
					Tax_List_2.Items.Remove("IGST");
				}
				if (Tax_List_2.Items.Contains(" "))
				{
					Tax_List_2.Items.Remove(" ");
				}
			}
			else
			{
				LoadTaxList_1();
				LoadTaxList_2();
			}
		}

		private void DeletePage_Click(object sender, EventArgs e)
		{
			if (!(String.IsNullOrEmpty(Total_Each_Pages.Text) || String.IsNullOrWhiteSpace(Total_Each_Pages.Text)))
			{
				if (Total_Each_Pages.SelectedIndex >= 0)
				{
					page_number_store_for_delete = Total_Each_Pages.SelectedIndex;
					BillingDataService.Instance.Item_For_Page.RemoveAt(page_number_store_for_delete);
					if (BillingDataService.Instance.Item_For_Page.Count == 0)
					{
						BillingDataService.Instance.Item_For_Page.Add(new ItemList());
						BillingDataService.Instance.Item_For_Page[0].Items = new ObservableCollection<Classes.Item>();
						while (BillingDataService.Instance.Item_For_Page[0].Items.Count < 26)
						{
							BillingDataService.Instance.Item_For_Page[0].Items.Add(new Classes.Item());
						}
					}
					temp_calculate = 0.00d;
					weight_calculate = 0.00d;
					quantity_calculate = 0.00d;
					Total_Each_Pages.Items.Clear();
					Carry_Forward_Each_Pages.Items.Clear();
					int count2 = 0;
					foreach (ItemList list_temp in BillingDataService.Instance.Item_For_Page)
					{
						Total_Each_Pages.Items.Add("Page " + (count2 + 1).ToString() + ": " + list_temp.Total.ToString());
						if (count2 < BillingDataService.Instance.Item_For_Page.Count - 1)
						{
							Carry_Forward_Each_Pages.Items.Add("Page " + (count2 + 1).ToString() + ": " + list_temp.Total.ToString());
						}
						temp_calculate += list_temp.Total;
						foreach (Item list_temp_child in list_temp.Items)
						{
							weight_calculate += (list_temp_child.Weight * list_temp_child.Quantity);
							quantity_calculate += list_temp_child.Quantity;
						}
						count2++;
					}
					Total_Of_Pages.Text = temp_calculate.ToString("F");
					Total_Weight.Text = weight_calculate.ToString("F");
					Total_Qty.Text = quantity_calculate.ToString("F3");
					menuStrip1.Visible = true;
					DiscountChanged();
				}
				else
				{
					string message = "Page number couldn't be found";
					string caption = "Error Detected in Processing";
					MessageBoxButtons buttons = MessageBoxButtons.OK;
					DialogResult result;

					// Displays the MessageBox.
					result = MessageBox.Show(message, caption, buttons);
				}
			}
		}
	}
}
