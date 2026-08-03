using Billing.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Billing
{
	public partial class Form1
	{
		//Settings Page
		ConfigJSONData Data;
		FullConfigJSON FullData;
		//ends

		//default industry
		List<ToolStripMenuItem> items;
		//ends

		public void LoadConfigJSONInConfig(String Industry_Name)
		{
			if (File.Exists("config.json"))
			{
				String json = File.ReadAllText("config.json");
				FullData = new FullConfigJSON();
				FullData = JsonSerializer.Deserialize<FullConfigJSON>(json);
				if (FullData.Industries_Data.Select(p => p.Owner_Industry_Name).ToList().Contains(Industry_Name))
				{
					Data = new ConfigJSONData();
					int index = FullData.Industries_Data.Select(p => p.Owner_Industry_Name).ToList().FindIndex(a => a == Industry_Name);
					Data = FullData.Industries_Data[index];
					FillConfigData2();
				}
			}
			else
			{
				string message = "Config file which stores settings data could not be found!!! Recreating new config file.";
				string caption = "Error Detected in File!!!";
				MessageBoxButtons buttons = MessageBoxButtons.OK;
				DialogResult result;

				// Displays the MessageBox.
				result = MessageBox.Show(message, caption, buttons);
				CreateConfigJSON();
			}
		}

		public void FillConfigData2()
		{
			LoadConfigJSON();

			No_Of_Pages_Per_Item_Page.Text = Data.Pages_Count_Per_Item_Page.ToString();
			Page_Headings_Enabled.Checked = Data.Pages_Heading_Enabled;
			Page_Headings.Items.Clear();
			for (int i = 0; i < Data.Pages_Count_Per_Item_Page; i++)
			{
				Page_Headings.Items.Add(Data.Pages_Heading[i]);
			}

			GST_No_Enabled.Checked = Data.Owner_GST_Enabled;
			GST_No.Text = Data.Owner_GST;

			Pan_No_Enabled.Checked = Data.Owner_Pan_Enabled;
			Pan_No.Text = Data.Owner_Pan;

			Office_Number_Enabled.Checked = Data.Owner_Office_Number_Enabled;
			Office_Number.Text = Data.Owner_Office_Number;

			Mobile_Number_Enabled.Checked = Data.Owner_Mobile_Number_Enabled;
			Mobile_Number.Text = Data.Owner_Mobile_Number;

			Industry_Name.Text = Data.Owner_Industry_Name;

			Industry_Address_Enabled.Checked = Data.Owner_Industry_Address_Enabled;
			Industry_Address.Text = Data.Owner_Industry_Address;

			Industry_Work_Line_Enabled.Checked = Data.Owner_Work_Line_Enabled;
			Industry_Work_Line.Text = Data.Owner_Work_Line;

			Account_Name_Enabled.Checked = Data.Account_Name_Enabled;
			Account_Name.Text = Data.Account_Name;

			Account_No_Enabled.Checked = Data.Account_No_Enabled;
			Account_No.Text = Data.Account_No;

			IFSC_Code_Enabled.Checked = Data.IFSC_Code_Enabled;
			IFSC_Code.Text = Data.IFSC_Code;

			Terms_and_Conditions_Enabled.Checked = Data.Owner_Terms_Conditions_Apply;
			Terms_and_Conditions_Count.Text = Data.Owner_Terms_Conditions_Count.ToString();
			Terms_and_Conditions.Items.Clear();
			for (int i = 0; i < Data.Owner_Terms_Conditions_Count; i++)
			{
				Terms_and_Conditions.Items.Add(Data.Owner_Terms_Conditions_Points[i]);
			}

			Author_Signature_Heading_Enabled.Checked = Data.Owner_Signature_Heading_Enabled;
			Author_Signature_Heading.Text = Data.Owner_Signature_Heading;
		}

		public void DefaultConfigJSON()
		{
			Data = new ConfigJSONData();

			Data.Pages_Count_Per_Item_Page = 3;
			Data.Pages_Heading_Enabled = true;
			Data.Pages_Heading = new List<String>();
			Data.Pages_Heading.Add("ORIGINAL FOR RECIPIENT");
			Data.Pages_Heading.Add("DUPLICATE FOR TRANSPORTER");
			Data.Pages_Heading.Add("TRIPLICATE FOR SUPPLIER");
			Data.Owner_GST_Enabled = true;
			Data.Owner_GST = "GST No.";
			Data.Owner_Pan_Enabled = true;
			Data.Owner_Pan = "PAN No.";
			Data.Owner_Office_Number_Enabled = true;
			Data.Owner_Office_Number = "+91-XXXXXXXXXX";
			Data.Owner_Mobile_Number_Enabled = true;
			Data.Owner_Mobile_Number = "+91-XXXXXXXXXX";
			Data.Owner_Industry_Name = "DEFAULT";
			Data.Owner_Industry_Address_Enabled = true;
			Data.Owner_Industry_Address = "Company Address";
			Data.Owner_Work_Line_Enabled = true;
			Data.Owner_Work_Line = "Area of work or work line";
			Data.Account_Name_Enabled = true;
			Data.Account_Name = "Account Bank Name";
			Data.Account_No_Enabled = true;
			Data.Account_No = "A/c No.: (Add here)";
			Data.IFSC_Code_Enabled = true;
			Data.IFSC_Code = "IFSC : (Add here)";
			Data.Owner_Terms_Conditions_Apply = true;
			Data.Owner_Terms_Conditions_Count = 4;
			Data.Owner_Terms_Conditions_Points = new List<String>();
			Data.Owner_Terms_Conditions_Points.Add("1. All disputes are subject to Malerkotla Jurisdiction only.");
			Data.Owner_Terms_Conditions_Points.Add("2. Our responsibility ceases after the goods delivered to carrier");
			Data.Owner_Terms_Conditions_Points.Add("3. Goods once sold are not returnable");
			Data.Owner_Terms_Conditions_Points.Add("4. In case the bill is not paid on the first presentation interest @18% will be charged.");
			Data.Owner_Signature_Heading_Enabled = true;
			Data.Owner_Signature_Heading = "Auth. Signatory";
			FullData.Default = Data;
		}

		public void CreateConfigJSON()
		{
			FullData = new FullConfigJSON();
			FullData.Default = new ConfigJSONData();
			FullData.Industries_Name = new List<String>();
			FullData.Industries_Data = new List<ConfigJSONData>();
			DefaultConfigJSON();
			FullData.Default_Industry = null;
			String json = JsonSerializer.Serialize(FullData,options);
			File.WriteAllText("config.json", json);
		}

		public void LoadConfigJSON()
		{
			if (File.Exists("config.json"))
			{
				String json = File.ReadAllText("config.json");
				FullData = JsonSerializer.Deserialize<FullConfigJSON>(json);
			}
			else
			{
				CreateConfigJSON();
			}
		}

		public void FillConfigData()
		{
			LoadConfigJSON();
			Data = FullData.Default;

			No_Of_Pages_Per_Item_Page.Text = Data.Pages_Count_Per_Item_Page.ToString();
			Page_Headings_Enabled.Checked = Data.Pages_Heading_Enabled;
			Page_Headings.Items.Clear();
			for (int i = 0; i < Data.Pages_Count_Per_Item_Page; i++)
			{
				Page_Headings.Items.Add(Data.Pages_Heading[i]);
			}

			GST_No_Enabled.Checked = Data.Owner_GST_Enabled;
			GST_No.Text = Data.Owner_GST;

			Pan_No_Enabled.Checked = Data.Owner_Pan_Enabled;
			Pan_No.Text = Data.Owner_Pan;

			Office_Number_Enabled.Checked = Data.Owner_Office_Number_Enabled;
			Office_Number.Text = Data.Owner_Office_Number;

			Mobile_Number_Enabled.Checked = Data.Owner_Mobile_Number_Enabled;
			Mobile_Number.Text = Data.Owner_Mobile_Number;

			Industry_Name.Text = Data.Owner_Industry_Name;

			Industry_Address_Enabled.Checked = Data.Owner_Industry_Address_Enabled;
			Industry_Address.Text = Data.Owner_Industry_Address;

			Industry_Work_Line_Enabled.Checked = Data.Owner_Work_Line_Enabled;
			Industry_Work_Line.Text = Data.Owner_Work_Line;

			Account_Name_Enabled.Checked = Data.Account_Name_Enabled;
			Account_Name.Text = Data.Account_Name;

			Account_No_Enabled.Checked = Data.Account_No_Enabled;
			Account_No.Text = Data.Account_No;

			IFSC_Code_Enabled.Checked = Data.IFSC_Code_Enabled;
			IFSC_Code.Text = Data.IFSC_Code;

			Terms_and_Conditions_Enabled.Checked = Data.Owner_Terms_Conditions_Apply;
			Terms_and_Conditions_Count.Text = Data.Owner_Terms_Conditions_Count.ToString();
			Terms_and_Conditions.Items.Clear();
			for (int i = 0; i < Data.Owner_Terms_Conditions_Count; i++)
			{
				Terms_and_Conditions.Items.Add(Data.Owner_Terms_Conditions_Points[i]);
			}

			Author_Signature_Heading_Enabled.Checked = Data.Owner_Signature_Heading_Enabled;
			Author_Signature_Heading.Text = Data.Owner_Signature_Heading;
		}

		private void Page_Headings_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (Page_Headings.SelectedIndex >= 0)
			{
				Chosen_Heading.Text = Page_Headings.Items[Page_Headings.SelectedIndex].ToString();
			}
		}

		private void No_Of_Pages_Per_Item_Page_TextChanged(object sender, EventArgs e)
		{
			int no_of_pages = 0;
			bool isnumeric = int.TryParse(No_Of_Pages_Per_Item_Page.Text, out no_of_pages);
			if (isnumeric)
			{
				while (no_of_pages < Page_Headings.Items.Count)
				{
					Page_Headings.Items.RemoveAt(Page_Headings.Items.Count - 1);
				}
				while (no_of_pages > Page_Headings.Items.Count)
				{
					Page_Headings.Items.Add("");
				}
			}
		}

		private void Terms_and_Conditions_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (Terms_and_Conditions.SelectedIndex >= 0)
			{
				Chosen_Term_and_Condition.Text = Terms_and_Conditions.Items[Terms_and_Conditions.SelectedIndex].ToString();
			}
		}

		private void Terms_and_Conditions_Count_TextChanged(object sender, EventArgs e)
		{
			int no_of_terms_and_conditions = 0;
			bool isnumeric = int.TryParse(Terms_and_Conditions_Count.Text, out no_of_terms_and_conditions);
			if (isnumeric)
			{
				while (no_of_terms_and_conditions < Terms_and_Conditions.Items.Count)
				{
					Terms_and_Conditions.Items.RemoveAt(Terms_and_Conditions.Items.Count - 1);
				}
				while (no_of_terms_and_conditions > Terms_and_Conditions.Items.Count)
				{
					Terms_and_Conditions.Items.Add("");
				}
			}
		}

		private void Chosen_Heading_TextChanged(object sender, EventArgs e)
		{
			if (Page_Headings.SelectedItem != null)
			{
				Page_Headings.Items[Page_Headings.SelectedIndex] = Chosen_Heading.Text;
			}
		}

		private void Chosen_Term_and_Condition_TextChanged(object sender, EventArgs e)
		{
			if (Terms_and_Conditions.SelectedItem != null)
			{
				Terms_and_Conditions.Items[Terms_and_Conditions.SelectedIndex] = Chosen_Term_and_Condition.Text;
			}
		}

		private void SaveConfigJSON_Click(object sender, EventArgs e)
		{
			Data = new ConfigJSONData();

			int temp = 0;
			bool isnumeric = int.TryParse(No_Of_Pages_Per_Item_Page.Text, out temp);
			if (isnumeric)
			{
				Data.Pages_Count_Per_Item_Page = temp;
			}

			Data.Pages_Heading_Enabled = Page_Headings_Enabled.Checked;

			if (Data.Pages_Heading != null)
			{
				Data.Pages_Heading.Clear();
			}
			Data.Pages_Heading = new List<String>();
			foreach (String item in Page_Headings.Items)
			{
				Data.Pages_Heading.Add(item);
			}

			Data.Owner_GST_Enabled = GST_No_Enabled.Checked;
			Data.Owner_GST = GST_No.Text;

			Data.Owner_Pan_Enabled = Pan_No_Enabled.Checked;
			Data.Owner_Pan = Pan_No.Text;

			Data.Owner_Office_Number_Enabled = Office_Number_Enabled.Checked;
			Data.Owner_Office_Number = Office_Number.Text;

			Data.Owner_Mobile_Number_Enabled = Mobile_Number_Enabled.Checked;
			Data.Owner_Mobile_Number = Mobile_Number.Text;

			Data.Owner_Industry_Name = Industry_Name.Text;

			Data.Owner_Industry_Address_Enabled = Industry_Address_Enabled.Checked;
			Data.Owner_Industry_Address = Industry_Address.Text;

			Data.Owner_Work_Line_Enabled = Industry_Work_Line_Enabled.Checked;
			Data.Owner_Work_Line = Industry_Work_Line.Text;

			Data.Account_Name_Enabled = Account_Name_Enabled.Checked;
			Data.Account_Name = Account_Name.Text;

			Data.Account_No_Enabled = Account_No_Enabled.Checked;
			Data.Account_No = Account_No.Text;

			Data.IFSC_Code_Enabled = IFSC_Code_Enabled.Checked;
			Data.IFSC_Code = IFSC_Code.Text;

			Data.Owner_Terms_Conditions_Apply = Terms_and_Conditions_Enabled.Checked;

			temp = 0;
			isnumeric = int.TryParse(Terms_and_Conditions_Count.Text, out temp);
			if (isnumeric)
			{
				Data.Owner_Terms_Conditions_Count = temp;
			}

			if (Data.Owner_Terms_Conditions_Points != null)
			{
				Data.Owner_Terms_Conditions_Points.Clear();
			}
			Data.Owner_Terms_Conditions_Points = new List<String>();
			foreach (String item in Terms_and_Conditions.Items)
			{
				Data.Owner_Terms_Conditions_Points.Add(item);
			}

			Data.Owner_Signature_Heading_Enabled = Author_Signature_Heading_Enabled.Checked;
			Data.Owner_Signature_Heading = Author_Signature_Heading.Text;

			if (FullData.Industries_Data.Select(p => p.Owner_Industry_Name).ToList().Contains(Industry_Name.Text))
			{
				int index = FullData.Industries_Data.Select(p => p.Owner_Industry_Name).ToList().FindIndex(a => a == Industry_Name.Text);
				FullData.Industries_Data.RemoveAt(index);
				index = FullData.Industries_Name.FindIndex(a => a == Industry_Name.Text);
				FullData.Industries_Name.RemoveAt(index);
				FullData.Industries_Data.Add(Data);
				FullData.Industries_Name.Add(Data.Owner_Industry_Name);
			}
			else
			{
				FullData.Industries_Data.Add(Data);
				FullData.Industries_Name.Add(Data.Owner_Industry_Name);
				Industry_Name.Items.Add(Industry_Name.Text);

				ToolStripMenuItem menuItem = new ToolStripMenuItem();
				menuItem.Text = Industry_Name.Text;
				menuItem.Name = "Industry_" + (items.Count() + 1).ToString();

				selectedIndustryToolStripMenuItem.DropDownItems.Add(menuItem);

				menuItem.Click += new EventHandler(MenuItem_Click);

				items.Add(menuItem);
			}


			String json = JsonSerializer.Serialize(FullData,options);
			File.WriteAllText("config.json", json);
		}

		public void LoadIndustriesForBill()
		{
			List<String> Industries_List = FullData.Industries_Data.Select(p => p.Owner_Industry_Name).ToList();
			Chosen_Industry_Name.Items.Clear();
			foreach (String IndustryName in Industries_List)
			{
				Chosen_Industry_Name.Items.Add(IndustryName);
			}
		}

		public void LoadIndustriesForConfig()
		{
			List<String> Industries_List = FullData.Industries_Data.Select(p => p.Owner_Industry_Name).ToList();
			Industry_Name.Items.Clear();
			foreach (String IndustryName in Industries_List)
			{
				Industry_Name.Items.Add(IndustryName);
			}
		}

		private void Industry_Name_TextChanged(object sender, EventArgs e)
		{
			LoadConfigJSONInConfig(Industry_Name.Text);
		}

		private void DeleteConfigJSON_Click(object sender, EventArgs e)
		{
			if (FullData.Industries_Data.Select(p => p.Owner_Industry_Name).ToList().Contains(Industry_Name.Text))
			{
				int index = FullData.Industries_Data.Select(p => p.Owner_Industry_Name).ToList().FindIndex(a => a == Industry_Name.Text);
				FullData.Industries_Data.RemoveAt(index);
				index = FullData.Industries_Name.FindIndex(a => a == Industry_Name.Text);
				FullData.Industries_Name.RemoveAt(index);

				String json = JsonSerializer.Serialize(FullData,options);
				File.WriteAllText("config.json", json);

				Industry_Name.Items.Remove(Industry_Name.Text);

				selectedIndustryToolStripMenuItem.DropDownItems.RemoveAt(index);
				items.RemoveAt(index);

				FillConfigData();
			}
		}
	}
}
