using Billing.Classes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Billing.Word
{
	internal class Word_Formatter
	{
		public static List<List<List<String>>> result;
		public static List<List<List<List<String>>>> data;
		//public static int data_count;

		static FullConfigJSON FullData;

		static ConfigJSONData Data;

		public static void DefaultConfigJSON()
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

		public static void CreateConfigJSON()
		{
			FullData = new FullConfigJSON();
			FullData.Default = new ConfigJSONData();
			FullData.Industries_Name = new List<String>();
			FullData.Industries_Data = new List<ConfigJSONData>();
			DefaultConfigJSON();
			String json = JsonSerializer.Serialize(FullData);
			File.WriteAllText("config.json", json);
		}

		public static void LoadConfigJSON(String Industry_Name)
		{
			if (File.Exists("config.json"))
			{
				String json = File.ReadAllText("config.json");
				Data = new ConfigJSONData();
				FullData = new FullConfigJSON();
				FullData = JsonSerializer.Deserialize<FullConfigJSON>(json);
				if (FullData.Industries_Data.Select(p => p.Owner_Industry_Name).ToList().Contains(Industry_Name))
				{
					int index = FullData.Industries_Data.Select(p => p.Owner_Industry_Name).ToList().FindIndex(a => a==Industry_Name);
					Data = FullData.Industries_Data[index];
				}
				else
				{
					Data = FullData.Default;
					Data.Owner_Industry_Name = Industry_Name;
				}
			}
			else
			{
				string message = "Config file which stores settings data could not be found! Recreating new config file.";
				string caption = "Error Detected in File!";
				MessageBoxButtons buttons = MessageBoxButtons.OK;
				DialogResult result;

				// Displays the MessageBox.
				result = MessageBox.Show(message, caption, buttons);
				CreateConfigJSON();
			}
		}

		public static String ConvertNumbertoWords(long number)
		{
			if (number == 0) return "Zero";
			if (number < 0) return "minus " + ConvertNumbertoWords(Math.Abs(number));
			String words = "";
			if ((number / 10000000) > 0)
			{
				words += ConvertNumbertoWords(number / 10000000) + " Crores ";
				number %= 10000000;
			}
			if ((number / 100000) > 0)
			{
				words += ConvertNumbertoWords(number / 100000) + " Lakhs ";
				number %= 100000;
			}
			if ((number / 1000) > 0)
			{
				words += ConvertNumbertoWords(number / 1000) + " Thousand ";
				number %= 1000;
			}
			if ((number / 100) > 0)
			{
				words += ConvertNumbertoWords(number / 100) + " Hundred ";
				number %= 100;
			}
			//if ((number / 10) > 0)  
			//{  
			// words += ConvertNumbertoWords(number / 10) + " RUPEES ";  
			// number %= 10;  
			//}  
			if (number > 0)
			{
				if (words != "") words += "and ";
				var unitsMap = new[]
				{
			"Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen"
		};
				var tensMap = new[]
				{
			"Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"
		};
				if (number < 20) words += unitsMap[number];
				else
				{
					words += tensMap[number / 10];
					if ((number % 10) > 0) words += " " + unitsMap[number % 10];
				}
			}
			return words;
		}

		/*public static void test()
		{
			result = new List<List<List<String>>>();

			//test list starts
			List<List<String>> result_child = new List<List<String>>();

			List<String> result_child_temp = new List<String>();
			result_child_temp.Add("11111111111111111111111");
			result_child_temp.Add("111111111111111111111111");
			result_child_temp.Add("111111111111111111111");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();
			result_child_temp.Add("1111111112");
			result_child_temp.Add("111111111");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();
			result_child_temp.Add("AAAAAAAAAAA");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();
			result_child_temp.Add("AAAAAAAAAAAAAAAAAAAAAA");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();
			result_child_temp.Add("AAAAAAAAAAAAAAAAAAaaA");

			result_child.Add(result_child_temp);

			result.Add(result_child);

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();

			result_child_temp.Add("M A");
			result_child_temp.Add("B");
			result_child_temp.Add("C");
			result_child_temp.Add("D a");
			result_child_temp.Add("E a b c");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();
			result_child_temp.Add("M");
			result_child_temp.Add("D");
			result_child_temp.Add("E");
			result_child_temp.Add("b");

			result_child.Add(result_child_temp);

			result.Add(result_child);

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();

			result_child_temp.Add("A B");
			result_child_temp.Add("test 1");
			result_child_temp.Add("test1 1");
			result_child_temp.Add("test2 2");
			result_child_temp.Add("test3");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();

			result_child_temp.Add("A");
			result_child_temp.Add("test");
			result_child_temp.Add("test1");
			result_child_temp.Add("test2");
			result_child_temp.Add("test3");

			result_child.Add(result_child_temp);
			result.Add(result_child);

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();

			result_child_temp.Add("B 200");
			result_child_temp.Add("D 14");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();

			result_child_temp.Add("200");
			result_child_temp.Add("14");

			result_child.Add(result_child_temp);

			result.Add(result_child);

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();

			result_child_temp.Add("  Qty.");
			result_child_temp.Add("  Description of goods");
			result_child_temp.Add("  HSN Code");
			result_child_temp.Add("  Rate");
			result_child_temp.Add("  Per");
			result_child_temp.Add("  Amount");
			result_child.Add(result_child_temp);
			result.Add(result_child);

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();

			result_child_temp.Add("1 Kg");
			result_child_temp.Add("2 Kg");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();

			result_child_temp.Add("Leaf Springs");
			result_child_temp.Add("Leaf Springs");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();

			result_child_temp.Add("00000000");
			result_child_temp.Add("00000000");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();

			result_child_temp.Add("58.00");
			result_child_temp.Add("64.00");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();

			result_child_temp.Add("Kg");
			result_child_temp.Add("Kg");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();

			result_child_temp.Add("8584.00");
			result_child_temp.Add("4160.00");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();

			result_child_temp.Add("Test");
			result_child_temp.Add("Test2");

			result_child.Add(result_child_temp);
			result.Add(result_child);

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();

			result_child_temp.Add("Test");
			result_child_temp.Add(" ");
			result_child_temp.Add(" ");
			result_child_temp.Add("Test2");
			result_child_temp.Add("Test3");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();

			result_child_temp.Add("No");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();

			result_child_temp.Add(" ");
			result_child_temp.Add(" ");
			result_child_temp.Add("Sggg 9%");
			result_child_temp.Add("cggg 9%");
			result_child_temp.Add("Round off");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();

			result_child_temp.Add("12744.00");
			result_child_temp.Add(" ");
			result_child_temp.Add(" ");
			result_child_temp.Add("1146.96");
			result_child_temp.Add("1146.96");
			result_child_temp.Add("0.08");

			result_child.Add(result_child_temp);

			result.Add(result_child);

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();

			result_child_temp.Add("Amount In Word: Fifteen Thousand Thirty Eight Only");
			result_child_temp.Add("15038.00");

			result_child.Add(result_child_temp);
			result.Add(result_child);

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();

			result_child_temp.Add("Ter");
			result_child_temp.Add("F");
			result_child_temp.Add("1. test");
			result_child_temp.Add("2. test");
			result_child_temp.Add("3. test");
			result_child_temp.Add("4. test");
			result_child_temp.Add("Auth");

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();

			result_child_temp.Add("Ter");

			result_child.Add(result_child_temp);

			result.Add(result_child);
			//ends

			json = "";
			json = JsonSerializer.Serialize(result);
			File.WriteAllText(@"D:\result.json", json);

			ProcessStartInfo pInfo = new ProcessStartInfo(@"C:\Users\HP\source\repos\Billing_Word\bin\Debug\Billing_Word.exe");
			pInfo.UseShellExecute = false;
			pInfo.CreateNoWindow = true;
			pInfo.RedirectStandardOutput = true;
			Process p = Process.Start(pInfo);
			p.WaitForExit();

			var p1 = new Process();
			p1.StartInfo = new ProcessStartInfo(@"D:\Document.doc")
			{
				UseShellExecute = true
			};
			p1.Start();
		}*/

		public static List<List<List<String>>> Format(int given, String heading)
		{
			given = given - 1;
			result = new List<List<List<String>>>();
			Decimal Conversion_temp;
			long Conversion_temp_2;
			double Conversion_temp_3;

			//adding data
			List<List<String>> result_child = new List<List<String>>();

			List<String> result_child_temp = new List<String>();
			if (Data.Owner_GST_Enabled == true)
			{
				result_child_temp.Add(" GSTIN : " + Data.Owner_GST);
			}
			else
			{
				result_child_temp.Add("");
			}

			if (Data.Pages_Heading_Enabled == true)
			{
				result_child_temp.Add(heading);
			}
			else
			{
				result_child_temp.Add("");
			}

			if (Data.Owner_Office_Number_Enabled == true)
			{
				result_child_temp.Add("Off. : " + Data.Owner_Office_Number);
			}
			else
			{
				result_child_temp.Add("");
			}

			result_child.Add(result_child_temp);
			result_child_temp = new List<String>();

			if (Data.Owner_Pan_Enabled == true)
			{
				result_child_temp.Add(" PAN : "+ Data.Owner_Pan);
			}
			else
			{
				result_child_temp.Add("");
			}

			if (Data.Owner_Mobile_Number_Enabled == true)
			{
				result_child_temp.Add("Mob : " + Data.Owner_Mobile_Number);
			}
			else
			{
				result_child_temp.Add("");
			}

			result_child.Add(result_child_temp);
			result_child_temp = new List<String>();

			result_child_temp.Add(Data.Owner_Industry_Name);

			result_child.Add(result_child_temp);
			result_child_temp = new List<String>();

			if (Data.Owner_Industry_Address_Enabled == true)
			{
				result_child_temp.Add(Data.Owner_Industry_Address);
			}
			else
			{
				result_child_temp.Add("");
			}

			result_child.Add(result_child_temp);
			result_child_temp = new List<String>();

			if (Data.Owner_Work_Line_Enabled == true)
			{
				result_child_temp.Add(Data.Owner_Work_Line);
			}
			else
			{
				result_child_temp.Add("");
			}

			result_child.Add(result_child_temp);

			result.Add(result_child);

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();
			if (!(String.IsNullOrEmpty(BillingDataService.Instance.chosen_customer.Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.chosen_customer.Name)))
			{
				result_child_temp.Add(" M/s  " + BillingDataService.Instance.chosen_customer.Name);
			}
			else
			{
				result_child_temp.Add(" M/s");
			}
			if (!(String.IsNullOrEmpty(BillingDataService.Instance.chosen_customer.Address) || String.IsNullOrWhiteSpace(BillingDataService.Instance.chosen_customer.Address)))
			{
				result_child_temp.Add("           " + BillingDataService.Instance.chosen_customer.Address);
			}
			else
			{
				result_child_temp.Add(" ");
			}
			if (!(String.IsNullOrEmpty(BillingDataService.Instance.chosen_customer.City) || String.IsNullOrWhiteSpace(BillingDataService.Instance.chosen_customer.City)))
			{
				result_child_temp.Add("           " + BillingDataService.Instance.chosen_customer.City);
			}
			else
			{
				result_child_temp.Add(" ");
			}

			if (!(String.IsNullOrEmpty(BillingDataService.Instance.chosen_customer.GSTIN) || String.IsNullOrWhiteSpace(BillingDataService.Instance.chosen_customer.GSTIN)))
			{
				result_child_temp.Add(" GSTIN : \t" + BillingDataService.Instance.chosen_customer.GSTIN);
			}
			else
			{
				result_child_temp.Add(" GSTIN : ");
			}

			if (!(String.IsNullOrEmpty(BillingDataService.Instance.chosen_customer.State) || String.IsNullOrWhiteSpace(BillingDataService.Instance.chosen_customer.State)))
			{
				if (!(String.IsNullOrEmpty(BillingDataService.Instance.chosen_customer.StateCode) || String.IsNullOrWhiteSpace(BillingDataService.Instance.chosen_customer.StateCode)))
				{
					result_child_temp.Add(" State : \t" + BillingDataService.Instance.chosen_customer.State);
					result_child_temp.Add("Code : " + BillingDataService.Instance.chosen_customer.StateCode);
				}
				else
				{
					result_child_temp.Add(" State : \t" + BillingDataService.Instance.chosen_customer.State);
					result_child_temp.Add("Code : ");
				}
			}
			else
			{
				result_child_temp.Add(" State :");
				result_child_temp.Add("Code : ");
			}

			result_child.Add(result_child_temp);
			result_child_temp = new List<String>();

			result_child_temp.Add("M/s");
			result_child_temp.Add("GSTIN : ");
			result_child_temp.Add("State : ");
			result_child_temp.Add("Code : ");

			result_child.Add(result_child_temp);
			result.Add(result_child);

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();

			if (!(String.IsNullOrEmpty(BillingDataService.Instance.Transport.Transport) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Transport.Transport)))
			{
				result_child_temp.Add(" Transport       " + BillingDataService.Instance.Transport.Transport);
			}
			else
			{
				result_child_temp.Add(" Transport");
			}

			if (!(String.IsNullOrEmpty(BillingDataService.Instance.Transport.Destination) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Transport.Destination)))
			{
				result_child_temp.Add(" Destination   " + BillingDataService.Instance.Transport.Destination);
			}
			else
			{
				result_child_temp.Add(" Destination");
			}

			if (!(String.IsNullOrEmpty(BillingDataService.Instance.Transport.L_R_No) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Transport.L_R_No)))
			{
				result_child_temp.Add(" L.R. No.   " + BillingDataService.Instance.Transport.L_R_No);
			}
			else
			{
				result_child_temp.Add(" L.R. No.");
			}

			if (!(String.IsNullOrEmpty(BillingDataService.Instance.Transport.Transport_date) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Transport.Transport_date)))
			{
				result_child_temp.Add("Date " + BillingDataService.Instance.Transport.Transport_date);
			}
			else
			{
				result_child_temp.Add("Date");
			}

			if (!(String.IsNullOrEmpty(BillingDataService.Instance.Transport.Freight) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Transport.Freight)))
			{
				result_child_temp.Add(" Freight\t" + BillingDataService.Instance.Transport.Freight);
			}
			else
			{
				result_child_temp.Add(" Freight");
			}

			if (!(String.IsNullOrEmpty(BillingDataService.Instance.Transport.P_Mark) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Transport.P_Mark)))
			{
				result_child_temp.Add(" P.Mark\t" + BillingDataService.Instance.Transport.P_Mark);
			}
			else
			{
				result_child_temp.Add(" P.Mark");
			}

			result_child.Add(result_child_temp);
			result_child_temp = new List<String>();
			result_child_temp.Add("Transport       ");
			result_child_temp.Add("Destination   ");
			result_child_temp.Add("L.R. No.");
			result_child_temp.Add("Date ");
			result_child_temp.Add("Freight");
			result_child_temp.Add("P.Mark");

			result_child.Add(result_child_temp);
			result.Add(result_child);

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();

			result_child_temp.Add(" Bill No. :");
			if (!(String.IsNullOrEmpty(BillingDataService.Instance.BillNo) || String.IsNullOrWhiteSpace(BillingDataService.Instance.BillNo)))
			{
				if (BillingDataService.Instance.BillNo.ToString().Length == 1)
				{
					result_child_temp.Add("00" + BillingDataService.Instance.BillNo);
				}
				else if (BillingDataService.Instance.BillNo.ToString().Length == 2)
				{
					result_child_temp.Add("0" + BillingDataService.Instance.BillNo);
				}
				else
				{
					result_child_temp.Add(BillingDataService.Instance.BillNo);
				}
			}
			else
			{
				result_child_temp.Add(" ");
			}

			if (!(String.IsNullOrEmpty(BillingDataService.Instance.Chosen_Date.ToString("dd-MM-yyyy")) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Chosen_Date.ToString("yyyy-MM-dd"))))
			{
				result_child_temp.Add(" Date :\t" + BillingDataService.Instance.Chosen_Date.ToString("dd-MM-yyyy"));
			}
			else
			{
				result_child_temp.Add(" Date :");
			}

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();

			if (!(String.IsNullOrEmpty(BillingDataService.Instance.BillNo) || String.IsNullOrWhiteSpace(BillingDataService.Instance.BillNo)))
			{
				if (BillingDataService.Instance.BillNo.ToString().Length == 1)
				{
					result_child_temp.Add("00" + BillingDataService.Instance.BillNo);
				}
				else if (BillingDataService.Instance.BillNo.ToString().Length == 2)
				{
					result_child_temp.Add("0" + BillingDataService.Instance.BillNo);
				}
				else
				{
					result_child_temp.Add(BillingDataService.Instance.BillNo);
				}
			}
			else
			{
				result_child_temp.Add(" ");
			}

			result_child_temp.Add(" ");

			if (!(String.IsNullOrEmpty(BillingDataService.Instance.Chosen_Date.ToString("dd-MM-yyyyy")) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Chosen_Date.ToString("yyyy-MM-dd"))))
			{
				result_child_temp.Add(BillingDataService.Instance.Chosen_Date.ToString("dd-MM-yyyy"));
			}
			else
			{
				result_child_temp.Add(" ");
			}

			result_child.Add(result_child_temp);
			result.Add(result_child);

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();

			result_child_temp.Add("  Qty.");
			result_child_temp.Add("  Description of goods");
			result_child_temp.Add("  HSN Code");
			result_child_temp.Add("  Rate");
			result_child_temp.Add("  Per");
			result_child_temp.Add("  Amount");
			result_child.Add(result_child_temp);
			result.Add(result_child);

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();

			if (given != 0)
			{
				result_child_temp.Add(" ");
			}

			if (BillingDataService.Instance.Item_For_Page != null)
			{
				if (BillingDataService.Instance.Item_For_Page.Count >= 1)
				{
					if (BillingDataService.Instance.Item_For_Page[given].Items != null)
					{
						for (int i = 0; i < BillingDataService.Instance.Item_For_Page[given].Items.Count; i++)
						{
							if (BillingDataService.Instance.Item_For_Page[given].Items[i] != null)
							{
								if (!((String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name)) && (String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name)) && BillingDataService.Instance.Item_For_Page[given].Items[i].Rate == 0.00d && BillingDataService.Instance.Item_For_Page[given].Items[i].Quantity == 0.00d && BillingDataService.Instance.Item_For_Page[given].Items[i].Weight == 0.00d && (String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement)) && BillingDataService.Instance.Item_For_Page[given].Items[i].Amount == 0.00d))
								{
									if (!(String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement)))
									{
										if (BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement == "Kg")
										{
											result_child_temp.Add(" "+BillingDataService.Instance.Item_For_Page[given].Items[i].Quantity + " Kgs");
										}
										else if (BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement == "PC")
										{
											result_child_temp.Add(" " + BillingDataService.Instance.Item_For_Page[given].Items[i].Quantity.ToString("F0") + " PCS");
										}
									}
									else
									{
										result_child_temp.Add(" ");
									}
								}
							}
						}
					}
				}
			}

			if (given + 1 < BillingDataService.Instance.Item_For_Page.Count)
			{
				result_child_temp.Add(" ");
			}

			result_child.Add(result_child_temp);
			result_child_temp = new List<String>();

			if (given != 0)
			{
				result_child_temp.Add(" Brought Forward from Page " + given.ToString());
			}

			if (BillingDataService.Instance.Item_For_Page != null)
			{
				if (BillingDataService.Instance.Item_For_Page.Count >= 1)
				{
					if (BillingDataService.Instance.Item_For_Page[given].Items != null)
					{
						for (int i = 0; i < BillingDataService.Instance.Item_For_Page[given].Items.Count; i++)
						{
							if (BillingDataService.Instance.Item_For_Page[given].Items[i] != null)
							{
								if (!((String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name)) && (String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name)) && BillingDataService.Instance.Item_For_Page[given].Items[i].Rate == 0.00d && BillingDataService.Instance.Item_For_Page[given].Items[i].Quantity == 0.00d && BillingDataService.Instance.Item_For_Page[given].Items[i].Weight == 0.00d && (String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement)) && BillingDataService.Instance.Item_For_Page[given].Items[i].Amount == 0.00d))
								{
									if (!(String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name)))
									{
										String temporary_check = string.Join(" ", BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name.Split().Take(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name.Split().Length - 1));
										String[] words = BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name.Split(' ');
										String LastWord = words[words.Count() - 1];
										if (LastWord == BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[i].Item_Sub_Name)
										{
											result_child_temp.Add(" " + temporary_check);
										}
										else
										{
											result_child_temp.Add(" " + BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name);
										}
									}
									else
									{
										result_child_temp.Add(" ");
									}
								}
							}
						}
					}
				}
			}

			if (given + 1 < BillingDataService.Instance.Item_For_Page.Count)
			{
				result_child_temp.Add(" Carried Over to Page " + (given + 2).ToString());
			}

			result_child.Add(result_child_temp);
			result_child_temp = new List<String>();

			if (given != 0)
			{
				result_child_temp.Add(" ");
			}

			if (BillingDataService.Instance.Item_For_Page != null)
			{
				if (BillingDataService.Instance.Item_For_Page.Count >= 1)
				{
					if (BillingDataService.Instance.Item_For_Page[given].Items != null)
					{
						for (int i = 0; i < BillingDataService.Instance.Item_For_Page[given].Items.Count; i++)
						{
							if (!((String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name)) && (String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name)) && BillingDataService.Instance.Item_For_Page[given].Items[i].Rate == 0.00d && BillingDataService.Instance.Item_For_Page[given].Items[i].Quantity == 0.00d && BillingDataService.Instance.Item_For_Page[given].Items[i].Weight == 0.00d && (String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement)) && BillingDataService.Instance.Item_For_Page[given].Items[i].Amount == 0.00d) && (BillingDataService.Instance.Item_For_Page[given].Items[i].Amount != 0.00d && BillingDataService.Instance.Item_For_Page[given].Items[i].Rate != 0.00d && BillingDataService.Instance.Item_For_Page[given].Items[i].Quantity != 0.00d))
							{
								if (!(String.IsNullOrEmpty(BillingDataService.Instance.Transport.HSN_Code) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Transport.HSN_Code)))
								{
									result_child_temp.Add(BillingDataService.Instance.Transport.HSN_Code);
								}
								else
								{
									result_child_temp.Add(" ");
								}
							}
						}
					}
				}
			}

			if (given + 1 < BillingDataService.Instance.Item_For_Page.Count)
			{
				result_child_temp.Add(" ");
			}

			result_child.Add(result_child_temp);
			result_child_temp = new List<String>();

			if (given != 0)
			{
				result_child_temp.Add(" ");
			}

			if (BillingDataService.Instance.Item_For_Page != null)
			{
				if (BillingDataService.Instance.Item_For_Page.Count >= 1)
				{
					if (BillingDataService.Instance.Item_For_Page[given].Items != null)
					{
						for (int i = 0; i < BillingDataService.Instance.Item_For_Page[given].Items.Count; i++)
						{
							if (BillingDataService.Instance.Item_For_Page[given].Items[i] != null)
							{
								if (!((String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name)) && (String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name)) && BillingDataService.Instance.Item_For_Page[given].Items[i].Rate == 0.00d && BillingDataService.Instance.Item_For_Page[given].Items[i].Quantity == 0.00d && BillingDataService.Instance.Item_For_Page[given].Items[i].Weight == 0.00d && (String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement)) && BillingDataService.Instance.Item_For_Page[given].Items[i].Amount == 0.00d))
								{
									if (BillingDataService.Instance.Item_For_Page[given].Items[i].Rate != 0)
									{
										result_child_temp.Add(BillingDataService.Instance.Item_For_Page[given].Items[i].Rate.ToString("F") + "\u00A0");
									}
									else
									{
										result_child_temp.Add(" ");
									}
								}
							}
						}
					}
				}
			}

			if (given + 1 < BillingDataService.Instance.Item_For_Page.Count)
			{
				result_child_temp.Add(" ");
			}

			result_child.Add(result_child_temp);
			result_child_temp = new List<String>();

			if (given != 0)
			{
				result_child_temp.Add(" ");
			}

			if (BillingDataService.Instance.Item_For_Page != null)
			{
				if (BillingDataService.Instance.Item_For_Page.Count >= 1)
				{
					if (BillingDataService.Instance.Item_For_Page[given].Items != null)
					{
						for (int i = 0; i < BillingDataService.Instance.Item_For_Page[given].Items.Count; i++)
						{
							if (BillingDataService.Instance.Item_For_Page[given].Items[i] != null)
							{
								if (!((String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name)) && (String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name)) && BillingDataService.Instance.Item_For_Page[given].Items[i].Rate == 0.00d && BillingDataService.Instance.Item_For_Page[given].Items[i].Quantity == 0.00d && BillingDataService.Instance.Item_For_Page[given].Items[i].Weight == 0.00d && (String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement)) && BillingDataService.Instance.Item_For_Page[given].Items[i].Amount == 0.00d))
								{
									if (!(String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement)))
									{
										result_child_temp.Add(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement);
									}
									else
									{
										result_child_temp.Add(" ");
									}
								}
							}
						}
					}
				}
			}

			if (given + 1 < BillingDataService.Instance.Item_For_Page.Count)
			{
				result_child_temp.Add(" ");
			}

			result_child.Add(result_child_temp);
			result_child_temp = new List<String>();

			if (given != 0)
			{
				Conversion_temp_3 = 0.0d;
				for (int i = 0; i < given; i++)
				{
					Conversion_temp_3 += BillingDataService.Instance.Item_For_Page[i].Total;
				}
				result_child_temp.Add(Conversion_temp_3.ToString("F"));
			}

			if (BillingDataService.Instance.Item_For_Page != null)
			{
				if (BillingDataService.Instance.Item_For_Page.Count >= 1)
				{
					if (BillingDataService.Instance.Item_For_Page[given].Items != null)
					{
						for (int i = 0; i < BillingDataService.Instance.Item_For_Page[given].Items.Count; i++)
						{
							if (BillingDataService.Instance.Item_For_Page[given].Items[i] != null)
							{
								if (!((String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name)) && (String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name)) && BillingDataService.Instance.Item_For_Page[given].Items[i].Rate == 0.00d && BillingDataService.Instance.Item_For_Page[given].Items[i].Quantity == 0.00d && BillingDataService.Instance.Item_For_Page[given].Items[i].Weight == 0.00d && (String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement)) && BillingDataService.Instance.Item_For_Page[given].Items[i].Amount == 0.00d))
								{
									if (BillingDataService.Instance.Item_For_Page[given].Items[i].Amount != 0)
									{
										result_child_temp.Add(BillingDataService.Instance.Item_For_Page[given].Items[i].Amount.ToString("F") + "\u00A0");
									}
									else
									{
										result_child_temp.Add(" ");
									}
								}
							}
						}
					}
				}
			}

			if (given + 1 < BillingDataService.Instance.Item_For_Page.Count)
			{
				Conversion_temp_3 = 0.0d;
				for (int i = 0; i <= given; i++)
				{
					Conversion_temp_3 += BillingDataService.Instance.Item_For_Page[i].Total;
				}
				result_child_temp.Add(Conversion_temp_3.ToString("F"));
			}

			result_child.Add(result_child_temp);
			result_child_temp = new List<String>();

			if (given != 0)
			{
				result_child_temp.Add(" ");
			}

			if (BillingDataService.Instance.Item_For_Page != null)
			{
				if (BillingDataService.Instance.Item_For_Page.Count >= 1)
				{
					if (BillingDataService.Instance.Item_For_Page[given].Items != null)
					{
						for (int i = 0; i < BillingDataService.Instance.Item_For_Page[given].Items.Count; i++)
						{
							if (BillingDataService.Instance.Item_For_Page[given].Items[i] != null)
							{
								if (!((String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name)) && (String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name)) && BillingDataService.Instance.Item_For_Page[given].Items[i].Rate == 0.00d && BillingDataService.Instance.Item_For_Page[given].Items[i].Quantity == 0.00d && BillingDataService.Instance.Item_For_Page[given].Items[i].Weight == 0.00d && (String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement)) && BillingDataService.Instance.Item_For_Page[given].Items[i].Amount == 0.00d))
								{
									if (!(String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name)))
									{
										result_child_temp.Add(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name);
									}
									else
									{
										result_child_temp.Add(" ");
									}
								}
							}
						}
					}
				}
			}

			if (given + 1 < BillingDataService.Instance.Item_For_Page.Count)
			{
				result_child_temp.Add(" ");
			}

			result_child.Add(result_child_temp);
			result.Add(result_child);

			/*for (int i =result[5][0].Count(); i>0;i--)
			{
				if (((String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Name)) && (String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Item_Sub_Name)) && BillingDataService.Instance.Item_For_Page[given].Items[i].Rate==0.00d && BillingDataService.Instance.Item_For_Page[given].Items[i].Quantity == 0.00d && BillingDataService.Instance.Item_For_Page[given].Items[i].Weight == 0.00d && (String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[given].Items[i].Measurement)) && BillingDataService.Instance.Item_For_Page[given].Items[i].Amount == 0.00d))
				{
					result[5][0].RemoveAt(i);
					result[5][1].RemoveAt(i);
					result[5][2].RemoveAt(i);
					result[5][3].RemoveAt(i);
					result[5][4].RemoveAt(i);
					result[5][5].RemoveAt(i);
					result[5][6].RemoveAt(i);
				}
				else if ((String.IsNullOrEmpty(result[5][0][i]) || String.IsNullOrWhiteSpace(result[5][0][i])) && (String.IsNullOrEmpty(result[5][1][i]) || String.IsNullOrWhiteSpace(result[5][1][i])) && (String.IsNullOrEmpty(result[5][3][i]) || String.IsNullOrWhiteSpace(result[5][3][i])) && (String.IsNullOrEmpty(result[5][4][i]) || String.IsNullOrWhiteSpace(result[5][4][i])) && (String.IsNullOrEmpty(result[5][5][i]) || String.IsNullOrWhiteSpace(result[5][5][i])) && (String.IsNullOrEmpty(result[5][6][i]) || String.IsNullOrWhiteSpace(result[5][6][i])))
				{
					result[5][0].RemoveAt(i);
					result[5][1].RemoveAt(i);
					result[5][2].RemoveAt(i);
					result[5][3].RemoveAt(i);
					result[5][4].RemoveAt(i);
					result[5][5].RemoveAt(i);
					result[5][6].RemoveAt(i);
				}
			}*/

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();

			if (Data.Account_Name_Enabled == true)
			{
				result_child_temp.Add(" "+Data.Account_Name);
			}
			else
			{
				result_child_temp.Add("");
			}

			if (Data.Account_No_Enabled == true)
			{
				result_child_temp.Add(" " + Data.Account_No);
			}
			else
			{
				result_child_temp.Add("");
			}

			if (Data.IFSC_Code_Enabled == true)
			{
				result_child_temp.Add(" " + Data.IFSC_Code);
			}
			else
			{
				result_child_temp.Add("");
			}

			result_child.Add(result_child_temp);
			result_child_temp = new List<String>();

			result_child_temp.Add(" E.R.N. No.: " + BillingDataService.Instance.Transport.E_R_N_No);

			result_child.Add(result_child_temp);
			result_child_temp = new List<String>();

			if (BillingDataService.Instance.Amount == null)
			{
				BillingDataService.Instance.Amount = new Amounts();
			}

			Conversion_temp = 0.0M;
			if (!(String.IsNullOrEmpty(BillingDataService.Instance.Amount.Discount_Amount) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Discount_Amount)))
			{
				Decimal.TryParse(BillingDataService.Instance.Amount.Discount_Amount, out Conversion_temp);
			}

			if (Conversion_temp != 0 && !(given + 1 < BillingDataService.Instance.Item_For_Page.Count))
			{
				if (!(String.IsNullOrEmpty(BillingDataService.Instance.Amount.Discount_Percentage) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Discount_Percentage)))
				{
					result_child_temp.Add("Less Discount " + BillingDataService.Instance.Amount.Discount_Percentage + "%");
				}
				else
				{
					result_child_temp.Add(" ");
				}
			}
			else
			{
				result_child_temp.Add(" ");
			}

			result_child_temp.Add(" ");

			if (!((String.IsNullOrEmpty(BillingDataService.Instance.Amount.Tax_1_Method) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Tax_1_Method)) || (String.IsNullOrEmpty(BillingDataService.Instance.Amount.Tax_1_Percentage) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Tax_1_Percentage))) && !(given + 1 < BillingDataService.Instance.Item_For_Page.Count))
			{
				result_child_temp.Add(BillingDataService.Instance.Amount.Tax_1_Method + "  " + BillingDataService.Instance.Amount.Tax_1_Percentage + "%");
			}
			else
			{
				result_child_temp.Add(" ");
			}
			if (!((String.IsNullOrEmpty(BillingDataService.Instance.Amount.Tax_2_Method) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Tax_2_Method)) || (String.IsNullOrEmpty(BillingDataService.Instance.Amount.Tax_2_Percentage) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Tax_2_Percentage))) && !(given + 1 < BillingDataService.Instance.Item_For_Page.Count))
			{
				result_child_temp.Add(BillingDataService.Instance.Amount.Tax_2_Method + "  " + BillingDataService.Instance.Amount.Tax_2_Percentage + "%");
			}
			else
			{
				result_child_temp.Add(" ");
			}

			if (!(String.IsNullOrEmpty(BillingDataService.Instance.Amount.Round_Off) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Round_Off)) && !(given + 1 < BillingDataService.Instance.Item_For_Page.Count))
			{
				if (BillingDataService.Instance.Amount.Round_Off != "0.00")
				{
					result_child_temp.Add("Round Off");
				}
				else
				{
					result_child_temp.Add(" ");
				}
			}
			else
			{
				result_child_temp.Add(" ");
			}

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();

			if (!(String.IsNullOrEmpty(BillingDataService.Instance.Amount.Total_Of_Pages) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Total_Of_Pages)) && !(given + 1 < BillingDataService.Instance.Item_For_Page.Count))
			{
				result_child_temp.Add(BillingDataService.Instance.Amount.Total_Of_Pages + "\u00A0");
			}
			else
			{
				result_child_temp.Add(" ");
			}

			Conversion_temp = 0.0M;
			if (!(String.IsNullOrEmpty(BillingDataService.Instance.Amount.Discount_Amount) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Discount_Amount)))
			{
				Decimal.TryParse(BillingDataService.Instance.Amount.Discount_Amount, out Conversion_temp);
			}

			if (Conversion_temp != 0 && !(given + 1 < BillingDataService.Instance.Item_For_Page.Count))
			{
				result_child_temp.Add(String.Concat(Enumerable.Repeat("_", BillingDataService.Instance.Amount.Total_Of_Pages.Length - BillingDataService.Instance.Amount.Discount_Amount.Length)) + "-" + BillingDataService.Instance.Amount.Discount_Amount + "\u00A0");
			}
			else
			{
				result_child_temp.Add(" ");
			}
			Conversion_temp = 0.0M;
			if (!(String.IsNullOrEmpty(BillingDataService.Instance.Amount.Discount_Amount) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Discount_Amount)))
			{
				Decimal.TryParse(BillingDataService.Instance.Amount.Discount_Amount, out Conversion_temp);
			}

			if (Conversion_temp != 0 && !(String.IsNullOrEmpty(BillingDataService.Instance.Amount.After_Discount_Amount) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.After_Discount_Amount)) && !(given + 1 < BillingDataService.Instance.Item_For_Page.Count))
			{
				result_child_temp.Add(BillingDataService.Instance.Amount.After_Discount_Amount + "\u00A0");
			}
			else
			{
				result_child_temp.Add(" ");
			}

			if (!((String.IsNullOrEmpty(BillingDataService.Instance.Amount.Tax_1_Method) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Tax_1_Method)) || (String.IsNullOrEmpty(BillingDataService.Instance.Amount.Tax_1_Amount) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Tax_1_Amount))) && !(given + 1 < BillingDataService.Instance.Item_For_Page.Count))
			{
				result_child_temp.Add(BillingDataService.Instance.Amount.Tax_1_Amount + "\u00A0");
			}
			else
			{
				result_child_temp.Add(" ");
			}
			if (!((String.IsNullOrEmpty(BillingDataService.Instance.Amount.Tax_2_Method) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Tax_2_Method)) || (String.IsNullOrEmpty(BillingDataService.Instance.Amount.Tax_2_Amount) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Tax_2_Amount))) && !(given + 1 < BillingDataService.Instance.Item_For_Page.Count))
			{
				result_child_temp.Add(BillingDataService.Instance.Amount.Tax_2_Amount + "\u00A0");
			}
			else
			{
				result_child_temp.Add(" ");
			}

			if (!(String.IsNullOrEmpty(BillingDataService.Instance.Amount.Round_Off) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Round_Off)) && !(given + 1 < BillingDataService.Instance.Item_For_Page.Count))
			{
				if (BillingDataService.Instance.Amount.Round_Off != "0.00")
				{
					result_child_temp.Add(BillingDataService.Instance.Amount.Round_Off + "\u00A0");
				}
				else
				{
					result_child_temp.Add(" ");
				}
			}
			else
			{
				result_child_temp.Add(" ");
			}

			if (!(String.IsNullOrEmpty(BillingDataService.Instance.Amount.Gross_Bill_Amount) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Gross_Bill_Amount)) && !(given + 1 < BillingDataService.Instance.Item_For_Page.Count))
			{
				result_child_temp.Add(BillingDataService.Instance.Amount.Gross_Bill_Amount + "\u00A0");
			}

			result_child.Add(result_child_temp);
			result.Add(result_child);

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();

			Conversion_temp_2 = 0;

			if (!(String.IsNullOrEmpty(BillingDataService.Instance.Amount.Gross_Bill_Amount) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Amount.Gross_Bill_Amount)) && !(given + 1 < BillingDataService.Instance.Item_For_Page.Count))
			{
				long.TryParse(BillingDataService.Instance.Amount.Gross_Bill_Amount.Split('.')[0], out Conversion_temp_2);
			}
			if (!(given + 1 < BillingDataService.Instance.Item_For_Page.Count))
			{
				result_child_temp.Add(" Amount in Words : Rupees " + ConvertNumbertoWords(Conversion_temp_2).TrimEnd() + " Only");
			}
			else
			{
				result_child_temp.Add(" ");
			}

			result_child.Add(result_child_temp);
			result.Add(result_child);

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();
			if (Data.Owner_Terms_Conditions_Apply == true)
			{
				result_child_temp.Add(" Terms & Conditions");
				result_child_temp.Add("For " + Data.Owner_Industry_Name);
				foreach (String Terms in Data.Owner_Terms_Conditions_Points)
				{
					result_child_temp.Add(" "+Terms);
				}
			}
			else
			{
				result_child_temp.Add("");
				result_child_temp.Add("");
				result_child_temp.Add("");
			}
			if (Data.Owner_Signature_Heading_Enabled == true)
			{
				result_child_temp.Add("Auth. Signatory");
			}
			else
			{
				result_child_temp.Add("");
			}

			result_child.Add(result_child_temp);

			result_child_temp = new List<String>();
			if (Data.Owner_Terms_Conditions_Apply == true)
			{
				result_child_temp.Add("Terms & Conditions");
			}
			else
			{
				result_child_temp.Add("");
			}

			result_child.Add(result_child_temp);

			result.Add(result_child);

			result_child = new List<List<String>>();
			result_child_temp = new List<String>();

			result_child_temp.Add((given + 1).ToString());
			result_child.Add(result_child_temp);
			result.Add(result_child);

			return result;

			/*result[0][0][1] = new String("Test bill2");

			data.Add(result);

			result[0][0][1] = new String("Test bill3");

			data.Add(result);*/
		}

		public static List<List<List<List<String>>>> FullFormat(String Industry_Name)
		{
			LoadConfigJSON(Industry_Name);
			data = new List<List<List<List<String>>>>();

			foreach (String Main_Heading in Data.Pages_Heading)
			{
				for (int i = 1; i <= BillingDataService.Instance.Item_For_Page.Count(); i++)
				{
					data.Add(Format(i, Main_Heading));
				}
			}

			return data;
		}
	}
}
