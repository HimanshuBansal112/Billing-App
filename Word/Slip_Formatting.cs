using Billing.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Billing.Word
{
	internal class Slip_Formatting
	{
		public static List<List<List<string>>> Formatter()
		{
			BillingDataService.Instance.SlipData = new List<Slip_Data>();
			List<IEnumerable<string>> test = BillingDataService.Instance.Item_For_Page.Select(p=>p.Items.Select(i=>i.Item_Name)).ToList();

			for (int i = 0; i < BillingDataService.Instance.Item_For_Page.Count() * 26; i++)
			{
				int b = i % 26;
				int a = i - b;
				a = a / 26;
				if (!(String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[a].Items[b].Item_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[a].Items[b].Item_Name)))
				{
					if (!BillingDataService.Instance.SlipData.Select(p => p.Item_Name).Contains(BillingDataService.Instance.Item_For_Page[a].Items[b].Item_Name))
					{
						BillingDataService.Instance.SlipData.Add(new Slip_Data());
						BillingDataService.Instance.SlipData[BillingDataService.Instance.SlipData.Count - 1].Item_Name = BillingDataService.Instance.Item_For_Page[a].Items[b].Item_Name;
						BillingDataService.Instance.SlipData[BillingDataService.Instance.SlipData.Count - 1].Item_SubName = new List<String>();
						BillingDataService.Instance.SlipData[BillingDataService.Instance.SlipData.Count - 1].Item_SubName.Add(BillingDataService.Instance.Item_For_Page[a].Items[b].Item_Sub_Name);
						BillingDataService.Instance.SlipData[BillingDataService.Instance.SlipData.Count - 1].Item_Quantity = new List<String>();
						if (BillingDataService.Instance.Item_For_Page[a].Items[b].Measurement == "PC")
						{
							BillingDataService.Instance.SlipData[BillingDataService.Instance.SlipData.Count - 1].Item_Quantity.Add(BillingDataService.Instance.Item_For_Page[a].Items[b].Quantity.ToString("F0"));
						}
						else
						{
							BillingDataService.Instance.SlipData[BillingDataService.Instance.SlipData.Count - 1].Item_Quantity.Add(BillingDataService.Instance.Item_For_Page[a].Items[b].Quantity.ToString());
						}

						BillingDataService.Instance.SlipData[BillingDataService.Instance.SlipData.Count - 1].Item_Rate = new List<String>();
						BillingDataService.Instance.SlipData[BillingDataService.Instance.SlipData.Count - 1].Item_Rate.Add(BillingDataService.Instance.Item_For_Page[a].Items[b].Rate.ToString("F"));

						BillingDataService.Instance.SlipData[BillingDataService.Instance.SlipData.Count - 1].Item_Amount = new List<String>();
						BillingDataService.Instance.SlipData[BillingDataService.Instance.SlipData.Count - 1].Item_Amount.Add(BillingDataService.Instance.Item_For_Page[a].Items[b].Amount.ToString("F"));
					}
					else
					{
						BillingDataService.Instance.SlipData[BillingDataService.Instance.SlipData.Count - 1].Item_SubName.Add(BillingDataService.Instance.Item_For_Page[a].Items[b].Item_Sub_Name);
						BillingDataService.Instance.SlipData[BillingDataService.Instance.SlipData.Count - 1].Item_Quantity.Add(BillingDataService.Instance.Item_For_Page[a].Items[b].Quantity.ToString());
						BillingDataService.Instance.SlipData[BillingDataService.Instance.SlipData.Count - 1].Item_Rate.Add(BillingDataService.Instance.Item_For_Page[a].Items[b].Rate.ToString("F"));
						BillingDataService.Instance.SlipData[BillingDataService.Instance.SlipData.Count - 1].Item_Amount.Add(BillingDataService.Instance.Item_For_Page[a].Items[b].Amount.ToString("F"));
					}
				}
			}

			List<string> Item_name = new List<string>();
			List<List<string>> Item_name_2 = new List<List<string>>();
			List<List<string>> Item_subname = new List<List<string>>();
			List<List<string>> Item_quantity = new List<List<string>>();
			List<List<string>> Item_rate = new List<List<string>>();
			List<List<string>> Item_amount = new List<List<string>>();

			List<List<List<string>>> Slip_Info = new List<List<List<string>>>();

			for (int i =0; i<BillingDataService.Instance.SlipData.Count;i++)
			{
				Item_name.Add(BillingDataService.Instance.SlipData[i].Item_Name);
				Item_subname.Add(BillingDataService.Instance.SlipData[i].Item_SubName);
				Item_quantity.Add(BillingDataService.Instance.SlipData[i].Item_Quantity);
				Item_rate.Add(BillingDataService.Instance.SlipData[i].Item_Rate);
				Item_amount.Add(BillingDataService.Instance.SlipData[i].Item_Amount);
			}
			Item_name_2.Add(Item_name);
			Slip_Info.Add(Item_name_2);
			Slip_Info.Add(Item_subname);
			Slip_Info.Add(Item_quantity);
			Slip_Info.Add(Item_rate);
			Slip_Info.Add(Item_amount);

			List<List<string>> Temp = new List<List<string>>();
			List<string> Temp_child = new List<string>();

			decimal convert_temp = 0.00M;

			decimal.TryParse(BillingDataService.Instance.Amount.Discount_Amount, out convert_temp);
			if (convert_temp != 0)
			{
				Temp_child.Add(BillingDataService.Instance.Amount.Total_Of_Pages);
				Temp_child.Add("TRADE DISCOUNT");
				Temp_child.Add(BillingDataService.Instance.Amount.Discount_Percentage + "%");
				Temp_child.Add(BillingDataService.Instance.Amount.Discount_Amount);
			}

			Temp.Add(Temp_child);

			Temp_child = new List<string>();

			Temp_child.Add(BillingDataService.Instance.Amount.After_Discount_Amount);
			//Temp_child.Add("GST");
			//double convert1 = 0.00d;
			//double convert2 = 0.00d;
			//if (!(String.IsNullOrEmpty(BillingDataService.Instance.Amount.Tax_1_Method) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Tax_1_Method)))
			//{
			//	double.TryParse(BillingDataService.Instance.Amount.Tax_1_Amount, out convert1);
			//}
			//if (!(String.IsNullOrEmpty(BillingDataService.Instance.Amount.Tax_2_Method) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Tax_2_Method)))
			//{
			//	double.TryParse(BillingDataService.Instance.Amount.Tax_2_Amount, out convert2);
			//}
			//double total = convert1+convert2;
			//Temp_child.Add(total.ToString("F"));
			Temp.Add(Temp_child);

			Temp_child = new List<string>();
			Temp_child.Add(BillingDataService.Instance.Amount.Gross_Bill_Amount);
			Temp.Add(Temp_child);
			Slip_Info.Add(Temp);
			Temp = new List<List<string>>();
			Temp_child = new List<string>();

			Temp_child.Add(BillingDataService.Instance.Industry_Name + "\n" + BillingDataService.Instance.chosen_customer.Name + "\nDated " + BillingDataService.Instance.Chosen_Date.ToString("dd-MM-yyyy") + "\n");
			Temp.Add(Temp_child);
			Slip_Info.Add(Temp);
			return Slip_Info;
		}
	}
}
