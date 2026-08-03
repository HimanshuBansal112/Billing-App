using Billing.Classes;
using Billing.Word;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace Billing
{
	public partial class Form1 : Form
	{
		//JSON OPTIONS
		JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };

		bool current_full_screen_state;
		List<ToolStripMenuItem> items2;
		List<String> Session_List;

		public static bool IsNumeric(string text)
		{
			double test;
			return double.TryParse(text, out test);
		}

		public Form1()
		{
			InitializeComponent();

			CustomerEntryPage.Dock = DockStyle.Fill;
			CustomerEntryPage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			CustomerModifyPage.Dock = DockStyle.Fill;
			CustomerModifyPage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			ListNumberPage.Dock = DockStyle.Fill;
			ListNumberPage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			ItemsMasterPage.Dock = DockStyle.Fill;
			ItemsMasterPage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			ModifyItemsEntryPage.Dock = DockStyle.Fill;
			ModifyItemsEntryPage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			GSTInvoicePage.Dock = DockStyle.Fill;
			GSTInvoicePage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			GSTInvoiceItemsPage.Dock = DockStyle.Fill;
			GSTInvoiceItemsPage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			SettingsPage.Dock = DockStyle.Fill;
			SettingsPage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

		}

		//exit starts
		private void exitToolStripMenuItem_Click(object sender, EventArgs e)
		{
			System.Environment.Exit(0);
		}
		//ends

		//Pages loading functions starts
		private void customerEntryToolStripMenuItem_Click(object sender, EventArgs e)
		{
			CustomerEntryPage.Visible = true;
			CustomerModifyPage.Visible = false;
			ListNumberPage.Visible = false;
			ItemsMasterPage.Visible = false;
			ModifyItemsEntryPage.Visible = false;
			GSTInvoicePage.Visible = false;
			GSTInvoiceItemsPage.Visible = false;
			SettingsPage.Visible = false;

			customer = new Single_CustomerData();
			temp_customer = new Single_CustomerData();
			all_customers = new List<Single_CustomerData>();

			Customer_no.Text = null;
			Customer_Name.Text = null;
			Address.Text = null;
			City.Text = null;
			GSTIN.Text = null;
			Date.Text = null;
			State.Text = null;
			State_Code.Text = null;

			LoadCustomers();

			Customer_no.Focus();
		}

		private void customerModifyToolStripMenuItem_Click(object sender, EventArgs e)
		{
			CustomerEntryPage.Visible = true;
			CustomerModifyPage.Visible = true;
			ListNumberPage.Visible = false;
			ItemsMasterPage.Visible = false;
			ModifyItemsEntryPage.Visible = false;
			GSTInvoicePage.Visible = false;
			GSTInvoiceItemsPage.Visible = false;
			SettingsPage.Visible = false;

			customer = new Single_CustomerData();
			temp_customer = new Single_CustomerData();
			all_customers = new List<Single_CustomerData>();
			All_Customers_Name.Items.Clear();
			LoadCustomers_2();

			Modified_Customer_no.Text = null;
			Modified_Customer_Name.Text = null;
			Modified_Customer_Address.Text = null;
			Modified_Customer_City.Text = null;
			Modified_Customer_GSTIN.Text = null;
			Modified_Customer_Date.Text = null;
			Modified_Customer_State.Text = null;
			Modified_Customer_StateCode.Text = null;

			Modified_Customer_no.Focus();
		}

		private void listNumberToolStripMenuItem_Click(object sender, EventArgs e)
		{
			CustomerEntryPage.Visible = true;
			CustomerModifyPage.Visible = true;
			ListNumberPage.Visible = true;
			ItemsMasterPage.Visible = false;
			ModifyItemsEntryPage.Visible = false;
			GSTInvoicePage.Visible = false;
			GSTInvoiceItemsPage.Visible = false;
			SettingsPage.Visible = false;

			ListNumber.Clear();
			List = new List<String>();
			LoadList();

			ListNumber.Focus();
		}

		private void itemMasterToolStripMenuItem_Click(object sender, EventArgs e)
		{
			CustomerEntryPage.Visible = true;
			CustomerModifyPage.Visible = true;
			ListNumberPage.Visible = true;
			ItemsMasterPage.Visible = true;
			ModifyItemsEntryPage.Visible = false;
			GSTInvoicePage.Visible = false;
			GSTInvoiceItemsPage.Visible = false;
			SettingsPage.Visible = false;

			changed_value_index = -1;
			List_No_List.Items.Clear();
			ItemList = new List<Single_ItemData>();
			Previous_Item = new Single_ItemData();
			Item = new Single_ItemData();
			List_No_List.Text = null;
			Clear_Item_Detail();
			LoadList_2();
		}

		private void modifyItemsEntryToolStripMenuItem_Click(object sender, EventArgs e)
		{
			CustomerEntryPage.Visible = true;
			CustomerModifyPage.Visible = true;
			ListNumberPage.Visible = true;
			ItemsMasterPage.Visible = true;
			ModifyItemsEntryPage.Visible = true;
			GSTInvoicePage.Visible = false;
			GSTInvoiceItemsPage.Visible = false;
			SettingsPage.Visible = false;

			List_No_List_2.Items.Clear();
			ItemList = new List<Single_ItemData>();
			Previous_Item = new Single_ItemData();
			Item = new Single_ItemData();
			All_Items.Items.Clear();
			LoadList_3();
			List_No_List_2.Text = null;
			Clear_Item_Detail_2();
		}

		private void gSTInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
		{
			CustomerEntryPage.Visible = true;
			CustomerModifyPage.Visible = true;
			ListNumberPage.Visible = true;
			ItemsMasterPage.Visible = true;
			ModifyItemsEntryPage.Visible = true;
			GSTInvoicePage.Visible = true;
			GSTInvoiceItemsPage.Visible = false;
			SettingsPage.Visible = false;

			MakeNull();
			Clear_From_Page();

			customer = new Single_CustomerData();
			temp_customer = new Single_CustomerData();
			all_customers = new List<Single_CustomerData>();
			All_customers_name_display.Items.Clear();

			List_no_list_3.Items.Clear();
			ItemList = new List<Single_ItemData>();
			Item = new Single_ItemData();

			Total_Each_Pages.Items.Clear();
			Carry_Forward_Each_Pages.Items.Clear();
			Tax_List_1.Items.Clear();
			Tax_List_2.Items.Clear();

			if (BillingDataService.Instance.Item_For_Page == null)
			{
				BillingDataService.Instance.Item_For_Page = new List<ItemList>();
			}

			LoadIndustriesForBill();
			LoadTaxList_1();
			LoadTaxList_2();
			LoadCustomers_3();
			LoadList_4();
			Transport_Date.Text = CurrentDate.Value.ToString("dd-MM-yyyy");
			Chosen_Industry_Name.Text = FullData.Default_Industry;
			Session_choice.Text = session;
			Bill_No.Focus();
		}

		private void TapPage1_Click(object sender, EventArgs e)
		{
			CustomerEntryPage.Visible = true;
			CustomerModifyPage.Visible = true;
			ListNumberPage.Visible = true;
			ItemsMasterPage.Visible = true;
			ModifyItemsEntryPage.Visible = true;
			GSTInvoicePage.Visible = true;
			BillingDataService.Instance.Page_No = 1;
			BillingDataService.Instance.Page_No_Show = "Page " + BillingDataService.Instance.Page_No.ToString();

			MyControl.Save_total();

			if (List_no_list_3.SelectedItem != null)
			{
				MyControl.PreloadList(List_no_list_3.SelectedItem.ToString());
				GSTInvoiceItemsPage.SuspendLayout();
				var prevCursor = this.Cursor;
				this.Cursor = Cursors.WaitCursor;
				for (int i = 0; i < 26; i++)
				{
					controlsList[i].Rate_save = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[i].Rate.ToString("F");
					controlsList[i].Weight_save = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[i].Weight.ToString("F");
					controlsList[i].LoadItems(i, List_no_list_3.SelectedItem.ToString());
				}
				this.Cursor = prevCursor;
				GSTInvoiceItemsPage.ResumeLayout(false);
				GSTInvoiceItemsPage.PerformLayout();
			}

			MyControl.Load_total();

			BeginInvoke(new Action(() =>
			{
				GSTInvoiceItemsPage.Visible = true;
			}));

			menuStrip1.Visible = false;
			Save_To_Data();

			controlsList[0].FocusOnFirstBox();
		}

		private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			gSTInvoiceToolStripMenuItem_Click(sender, e);
			CustomerEntryPage.Visible = true;
			CustomerModifyPage.Visible = true;
			ListNumberPage.Visible = true;
			ItemsMasterPage.Visible = true;
			ModifyItemsEntryPage.Visible = true;
			GSTInvoicePage.Visible = true;
			GSTInvoiceItemsPage.Visible = true;
			SettingsPage.Visible = true;
			FillConfigData();
			LoadIndustriesForConfig();
			Industry_Name.Focus();
		}
		//ends

		private void Form1_Load(object sender, EventArgs e)
		{
			BillingDataService.Instance.Item_For_Page = new List<ItemList>();
			BillingDataService.Instance.Item_For_Page.Add(new ItemList());
			CustomerEntryPage.Visible = false;
			CustomerModifyPage.Visible = false;
			ListNumberPage.Visible = false;
			ItemsMasterPage.Visible = false;
			ModifyItemsEntryPage.Visible = false;
			GSTInvoicePage.Visible = false;
			GSTInvoiceItemsPage.Visible = false;
			SettingsPage.Visible = false;

			DataBase_Functions.Initialize_DataBase.Initialize();
			BillingDataService.Instance.Amount = new Amounts();
			BillingDataService.Instance.Page_No = 1;
			BillingDataService.Instance.Page_No_Show = "Page 0";
			GSTInvoiceItemsPage.AutoScroll = true;
			GSTInvoiceItemsPage.AutoScrollMinSize = new Size(0, 1500);

			var prop = typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
			if (prop != null)
			{
				prop.SetValue(GSTInvoiceItemsPage, true, null);
			}

			controlsList = new List<MyControl>();

			BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items = new ObservableCollection<Classes.Item>();

			for (int i = 0; i < 26; i++)
			{
				BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items.Add(new Classes.Item());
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
			/*var table = new TableLayoutPanel();
			table.Dock = DockStyle.Fill;
			table.RowCount = 26;
			table.ColumnCount = 1;

			for (int i = 0; i < 26; i++)
			{
				var control1 = new MyControl();
				table.Controls.Add(control1, 0, i);
			}

			GSTInvoiceItemsPage.Controls.Add(table);
			GSTInvoiceItemsPage.AutoScroll = true;
			GSTInvoiceItemsPage.AutoSize = true;*/
			LoadConfigJSON();
			items = new List<ToolStripMenuItem>();
			foreach (String Industries in FullData.Industries_Name)
			{
				int count = 1;
				ToolStripMenuItem menuItem = new ToolStripMenuItem();
				menuItem.Text = Industries;
				menuItem.Name = "Industry_" + count.ToString();

				selectedIndustryToolStripMenuItem.DropDownItems.Add(menuItem);

				menuItem.Click += new EventHandler(MenuItem_Click);

				items.Add(menuItem);
				count++;
			}
			int industry_index = FullData.Industries_Name.IndexOf(FullData.Default_Industry);
			if (industry_index >= 0)
			{
				items[industry_index].Checked = true;
			}
			current_full_screen_state = false;
			fullScreenToolStripMenuItem.Checked = current_full_screen_state;
			Session_List_Update();
		}

		private void MenuItem_Click(object sender, EventArgs e)
		{
			foreach (ToolStripMenuItem eachitem in items)
			{
				eachitem.Checked = false;
			}
			ToolStripMenuItem clickedMenuItem = sender as ToolStripMenuItem;
			if (clickedMenuItem != null)
			{
				clickedMenuItem.Checked = true;
				FullData.Default_Industry = clickedMenuItem.Text;

				if (GSTInvoicePage.Visible == true)
				{
					Chosen_Industry_Name.Text = FullData.Default_Industry;
				}

				String json = JsonSerializer.Serialize(FullData, options);
				File.WriteAllText("config.json", json);
			}
		}

		private void GoFullscreen(bool fullscreen)
		{
			if (fullscreen)
			{
				this.WindowState = FormWindowState.Normal;
				this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
				this.Bounds = Screen.PrimaryScreen.Bounds;
			}
			else
			{
				this.WindowState = FormWindowState.Maximized;
				this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
			}
		}

		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (CustomerEntryPage.Visible == true &&
				CustomerModifyPage.Visible == true &&
				ListNumberPage.Visible == true &&
				ItemsMasterPage.Visible == true &&
				ModifyItemsEntryPage.Visible == true &&
				GSTInvoicePage.Visible == true &&
				GSTInvoiceItemsPage.Visible == false &&
				SettingsPage.Visible == false)
			{
				if (keyData == (Keys.Control | Keys.S))
				{
					SaveBill_Click(this, new KeyEventArgs(keyData));
					return true;
				}
				if (keyData == (Keys.Control | Keys.P))
				{
					PrintBill_Click(this, new KeyEventArgs(keyData));
					return true;
				}
				if (keyData == (Keys.Control | Keys.A))
				{
					AddBill_Click(this, new KeyEventArgs(keyData));
					return true;
				}
				if (keyData == (Keys.Control | Keys.D))
				{
					DisplayBill_Click(this, new KeyEventArgs(keyData));
					return true;
				}
				if (keyData == (Keys.Control | Keys.Q))
				{
					DeleteBill_Click(this, new KeyEventArgs(keyData));
					return true;
				}
				if (keyData == (Keys.Control | Keys.M))
				{
					ModifyBill_Click(this, new KeyEventArgs(keyData));
					return true;
				}
				if (keyData == (Keys.Alt | Keys.C))
				{
					gSTInvoiceToolStripMenuItem_Click(this, new KeyEventArgs(keyData));
					return true;
				}
			}

			if (keyData == (Keys.F11))
			{
				current_full_screen_state = !current_full_screen_state;
				GoFullscreen(current_full_screen_state);
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}

		private void fullScreenToolStripMenuItem_Click(object sender, EventArgs e)
		{
			current_full_screen_state = !current_full_screen_state;
			GoFullscreen(current_full_screen_state);
			fullScreenToolStripMenuItem.Checked = current_full_screen_state;
		}

		public void Session_List_Update()
		{
			Session_List = new List<String>();

			SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True");

			connection.Open();

			using (SqlCommand cmd = new SqlCommand("select DISTINCT session from Retail", connection))
			{
				using (SqlDataReader reader = cmd.ExecuteReader())
				{
					while (reader.Read())
					{
						Session_List.Add(reader.GetString(0));
					}
				}
			}

			if (File.Exists("config2.json"))
			{
				String json = File.ReadAllText("config2.json");
				session = JsonSerializer.Deserialize<IDictionary<String, String>>(json)["Session"];
			}
			else if (Session_List.Count > 0)
			{
				var data = new
				{
					Session = Session_List[0]
				};
				session = data.Session;
				String json = JsonSerializer.Serialize(data, options);
				File.WriteAllText("config2.json", json);
			}
			else
			{
				session = "";
			}

			items2 = new List<ToolStripMenuItem>();
			foreach (String Industries in Session_List)
			{
				int count = 1;
				ToolStripMenuItem menuItem = new ToolStripMenuItem();
				menuItem.Text = Industries;
				menuItem.Name = "Session_name_" + count.ToString();

				sessionToolStripMenuItem.DropDownItems.Add(menuItem);

				menuItem.Click += new EventHandler(MenuItem_Click2);

				items2.Add(menuItem);
				count++;
			}
			int session_index = Session_List.IndexOf(session);
			if (session_index >= 0)
			{
				items2[session_index].Checked = true;
			}
		}

		private void MenuItem_Click2(object sender, EventArgs e)
		{
			foreach (ToolStripMenuItem eachitem in items2)
			{
				eachitem.Checked = false;
			}
			ToolStripMenuItem clickedMenuItem = sender as ToolStripMenuItem;
			if (clickedMenuItem != null)
			{
				clickedMenuItem.Checked = true;
				session = clickedMenuItem.Text;

				if (GSTInvoicePage.Visible == true)
				{
					Session_choice.Text = session;
				}

				var data = new
				{
					Session = session
				};
				String json = JsonSerializer.Serialize(data, options);
				File.WriteAllText("config2.json", json);
			}
		}
	}
}
