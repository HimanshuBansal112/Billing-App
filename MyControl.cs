using Billing.Classes;
using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;

namespace Billing
{
	public partial class MyControl : UserControl
	{
		public int row_index;
		public String Rate_save;
		public String Weight_save;
		public static String Total_save;

		public List<Single_ItemData> ItemsList { get; set; }
		public Single_ItemData Temp_Item { get; set; }
		public Item Temp_Item_2 { get; set; }
		private String List_no { get; set; }
		public List<String> ItemsList_Display_Name { get; set; }
		public int chosen_index_2 { get; set; }

		private static readonly Dictionary<string, List<Single_ItemData>> ItemsCache = new Dictionary<string, List<Single_ItemData>>();
		private static readonly Dictionary<string, List<string>> ItemsDisplayCache = new Dictionary<string, List<string>>();

		private bool _suspendEvents = false;
		private bool _isPopulated = false;

		public static void PreloadList(string listno)
		{
			var sw = Stopwatch.StartNew();
			if (String.IsNullOrEmpty(listno) || String.IsNullOrWhiteSpace(listno)) return;
			if (ItemsCache.ContainsKey(listno) && ItemsDisplayCache.ContainsKey(listno)) return;
			var fetchedItems = new List<Single_ItemData>();
			var fetchedDisplay = new List<string>();
			using (SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True"))
			{
				connection.Open();
				using (SqlCommand cmd = new SqlCommand("select * from Item_mas where listno = @listno order by cast(itemcode as int)", connection))
				{
					cmd.Parameters.AddWithValue("@listno", listno);
					using (SqlDataReader reader = cmd.ExecuteReader())
					{
						while (reader.Read())
						{
							var tmp = new Single_ItemData();
							tmp.ItemNo = reader.IsDBNull(0) ? null : reader.GetString(0);
							tmp.Name = reader.IsDBNull(1) ? null : reader.GetString(1);
							tmp.SubName = reader.IsDBNull(2) ? null : reader.GetString(2);
							tmp.Rate = reader.IsDBNull(3) ? null : reader.GetString(3);
							tmp.Weight = reader.IsDBNull(4) ? null : reader.GetString(4);
							tmp.ListNo = reader.IsDBNull(5) ? null : reader.GetString(5);
							fetchedItems.Add(tmp);
							fetchedDisplay.Add($"{tmp.Name} {tmp.SubName}");
						}
					}
				}
			}
			var blank = new Single_ItemData() { ListNo = null, ItemNo = null, Name = null, SubName = null, Weight = null, Rate = null };
			fetchedItems.Insert(0, blank);
			fetchedDisplay.Insert(0, "");
			ItemsCache[listno] = fetchedItems;
			ItemsDisplayCache[listno] = fetchedDisplay;
			sw.Stop();
			Debug.WriteLine($"PreloadList('{listno}') fetched={fetchedItems.Count} took={sw.ElapsedMilliseconds}ms");
		}

		public void LoadItems(int index, String Listno)
		{
			_suspendEvents = true;
			row_index = index;

			var currentItem = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index];

			Measurement.DataBindings.Clear();
			Rate.DataBindings.Clear();
			Weight.DataBindings.Clear();
			Quantity.DataBindings.Clear();
			Amount.DataBindings.Clear();

			Measurement.DataBindings.Add("Text", currentItem, "Measurement", true, DataSourceUpdateMode.OnPropertyChanged);
			Rate.DataBindings.Add("Text", currentItem, "Rate", true, DataSourceUpdateMode.OnPropertyChanged, null, "0.00;-0.00;#");
			Weight.DataBindings.Add("Text", currentItem, "Weight", true, DataSourceUpdateMode.OnPropertyChanged, null, "0.00;-0.00;#");
			Quantity.DataBindings.Add("Text", currentItem, "Quantity", true, DataSourceUpdateMode.OnPropertyChanged, null, null);
			Amount.DataBindings.Add("Text", currentItem, "Amount", true, DataSourceUpdateMode.OnPropertyChanged, null, "0.00;-0.00;#");

			Item_Subname.Text = currentItem.Item_Sub_Name;

			ItemsList = new List<Single_ItemData>();
			ItemsList_Display_Name = new List<string>();

			if (!(String.IsNullOrEmpty(Listno) || String.IsNullOrWhiteSpace(Listno)))
			{
				if (ItemsCache.TryGetValue(Listno, out var cachedItems) && ItemsDisplayCache.TryGetValue(Listno, out var cachedDisplay))
				{
					ItemsList = cachedItems;
					ItemsList_Display_Name = cachedDisplay;
				}
				else
				{
					var fetchedItems = new List<Single_ItemData>();
					var fetchedDisplay = new List<string>();

					using (SqlConnection connection = new SqlConnection("Data Source=.\\sqlexpress;Initial Catalog=BillingData;Integrated Security=True"))
					{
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

									fetchedItems.Add(Temp_Item);
									fetchedDisplay.Add($"{Temp_Item.Name} {Temp_Item.SubName}");
								}
							}
						}
					}

					Single_ItemData Test2 = new Single_ItemData()
					{
						ListNo = null,
						ItemNo = null,
						Name = null,
						SubName = null,
						Weight = null,
						Rate = null,
					};
					fetchedItems.Insert(0, Test2);
					fetchedDisplay.Insert(0, "");

					ItemsCache[Listno] = fetchedItems;
					ItemsDisplayCache[Listno] = fetchedDisplay;

					ItemsList = fetchedItems;
					ItemsList_Display_Name = fetchedDisplay;
					_isPopulated = true;
				}
			}

			ComboBox itemTextBox = this.Controls["Item_Name"] as ComboBox;

			List<string> displaySource = ItemsList_Display_Name;
			if (displaySource == null || displaySource.Count == 0)
			{
				displaySource = new List<string> { "" };
			}

			if (itemTextBox != null)
			{
				var ac = new AutoCompleteStringCollection();
				ac.AddRange(displaySource.ToArray());
				itemTextBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
				itemTextBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
				itemTextBox.AutoCompleteCustomSource = ac;
				_isPopulated = false;
			}
			if (!(String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index].Item_Sub_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index].Item_Sub_Name)))
			{
				String checking = Item_Name.Text;
				if (checking.Length - BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[row_index].Item_Sub_Name.Length >= 0)
				{
					checking = checking.Substring(checking.Length - BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[row_index].Item_Sub_Name.Length);
				}
				if (checking == BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[row_index].Item_Sub_Name)
				{
					Item_Name.Text = Item_Name.Text.Substring(0, Item_Name.Text.Length - BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[row_index].Item_Sub_Name.Length) + BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index].Item_Sub_Name;
				}
				else
				{
					Item_Name.Text = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[row_index].Item_Name + " " + BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index].Item_Sub_Name;
				}
			}
			else if (!(String.IsNullOrEmpty(BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index].Item_Name) || String.IsNullOrWhiteSpace(BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index].Item_Name)))
			{
				itemTextBox.Text = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index].Item_Name;
			}
			else
			{
				itemTextBox.Text = null;
			}
			if (Rate_save != "0.00")
			{
				Rate.Text = Rate_save;
			}
			else
			{
				Rate.Text = null;
			}
			if (Weight_save != "0.00")
			{
				Weight.Text = Weight_save;
			}
			else
			{
				Weight.Text = null;
			}
			if (currentItem.Quantity != 0.00)
			{
				Quantity.Text = currentItem.Quantity.ToString("0.###");
			}
			else
			{
				Quantity.Text = null;
			}
			if (currentItem.Amount != 0.00)
			{
				Amount.Text = currentItem.Amount.ToString("F");
			}
			else
			{
				Amount.Text = null;
			}
			if (currentItem.Measurement != null)
			{
				Measurement.Text = currentItem.Measurement;
			}
			else
			{
				Measurement.Text = null;
				Measurement.SelectedIndex = -1;
			}
			if (currentItem.Chosen_Item != null && ItemsList != null)
			{
				chosen_index_2 = ItemsList.FindIndex(x => x.ItemNo == currentItem.Chosen_Item.ItemNo && x.Name == currentItem.Chosen_Item.Name && x.SubName == currentItem.Chosen_Item.SubName);
				if (chosen_index_2 < 0) chosen_index_2 = 0;
			}
			else
			{
				chosen_index_2 = 0;
			}
			List_no = Listno;
			_suspendEvents = false;
		}

		public static void Save_total()
		{
		}

		public static void Load_total()
		{
		}

		public MyControl(int index)
		{
			row_index = index;
			InitializeComponent();
			Quantity.TabIndex = 0;
			Item_Name.TabIndex = 1;
			Item_Subname.TabIndex = 2;
			Weight.TabIndex = 3;
			Rate.TabIndex = 4;
			Measurement.TabIndex = 5;
			Amount.TabIndex = 6;

			Rate_save = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index].Rate.ToString("F");
			Weight_save = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index].Weight.ToString("F");

			Measurement.Items.Add("PC");
			Measurement.Items.Add("Kg");

			ComboBox itemTextBox = this.Controls["Item_Name"] as ComboBox;
			if (itemTextBox.SelectedIndex == 0)
			{
				itemTextBox.SelectedIndex = -1;
			}
			itemTextBox.Text = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index].Item_Name;
			Item_Subname.Text = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index].Item_Sub_Name;

			if (BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index].Quantity != 0.00)
			{
				Quantity.Text = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index].Quantity.ToString("0.###");
			}

			if (BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index].Rate != 0)
			{
				Rate.Text = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index].Rate.ToString("F");
			}

			if (BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index].Weight != 0)
			{
				Weight.Text = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index].Weight.ToString("F");
			}

			ComboBox measurementTextBox = this.Controls["Measurement"] as ComboBox;
			measurementTextBox.Text = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index].Measurement;

			measurementTextBox.DataBindings.Add("Text", BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index], "Measurement", true, DataSourceUpdateMode.OnPropertyChanged);

			if (Rate.DataBindings.Count == 0)
			{
				Rate.DataBindings.Add("Text", BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index], "Rate", true, DataSourceUpdateMode.OnPropertyChanged, null, "0.00;-0.00;#");
			}
			if (Weight.DataBindings.Count == 0)
			{
				Weight.DataBindings.Add("Text", BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index], "Weight", true, DataSourceUpdateMode.OnPropertyChanged, null, "0.00;-0.00;#");
			}
			if (Quantity.DataBindings.Count == 0)
			{
				Quantity.DataBindings.Add("Text", BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index], "Quantity", true, DataSourceUpdateMode.OnPropertyChanged, null, null);
			}
			if (Amount.DataBindings.Count == 0)
			{
				Amount.DataBindings.Add("Text", BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index], "Amount", true, DataSourceUpdateMode.OnPropertyChanged, null, "0.00;-0.00;#");
			}
			Temp_Item_2 = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[index];
			ItemsList = new List<Single_ItemData>();
		}

		public void FocusOnFirstBox()
		{
			Quantity.Focus();
		}


		private void Quantity_TextChanged(object sender, EventArgs e)
		{
			if (this.Disposing || this.IsDisposed) return;
			double quantity_convert = 0;
			if (!(String.IsNullOrEmpty(Quantity.Text) || String.IsNullOrWhiteSpace(Quantity.Text)))
			{
				double.TryParse(Quantity.Text, out quantity_convert);
			}
			BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[row_index].Quantity = quantity_convert;
			Amount.Text = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[row_index].Amount.ToString("F");
		}

		private void Item_Name_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.Disposing || this.IsDisposed) return;
			if (_suspendEvents) return;
			if (Item_Name.SelectedIndex < 0) return;

			String temporary_check = string.Join(" ", Item_Name.Text.Split().Take(Item_Name.Text.Split().Length - 1));
			String[] words = Item_Name.Text.Split(' ');
			String LastWord = words[words.Count() - 1];

			List<Single_ItemData> canonicalList = null;
			if (!String.IsNullOrEmpty(List_no) && ItemsCache.TryGetValue(List_no, out var cached))
			{
				canonicalList = cached;
			}
			else
			{
				canonicalList = ItemsList ?? new List<Single_ItemData>();
			}

			List<int> matchingIndices = canonicalList
					.Select((p, index) => new { Object = p, Index = index })
					.Where(obj => obj.Object != null && obj.Object.Name == temporary_check && obj.Object.SubName == LastWord)
					.Select(obj => obj.Index)
					.ToList();

			int index2 = Item_Name.SelectedIndex;

			if (!matchingIndices.Contains(index2) && index2 != 0)
			{
				throw new IndexOutOfRangeException("The item was not where it was expected, crashed to stop mismatch in item rate, weight");
			}

			chosen_index_2 = index2;

			Single_ItemData selected = null;
			if (index2 >= 0 && index2 < canonicalList.Count)
			{
				selected = canonicalList[index2];
			}
			var rowItem = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[row_index];
			if (selected != null && rowItem != null)
			{
				double tmp;
				rowItem.Item_Name = selected.Name;
				rowItem.Item_Sub_Name = selected.SubName;
				if (double.TryParse(selected.Rate, out tmp)) rowItem.Rate = tmp; else rowItem.Rate = 0;
				if (double.TryParse(selected.Weight, out tmp)) rowItem.Weight = tmp; else rowItem.Weight = 0;
				rowItem.Chosen_Item = selected.Clone();

				if (!(String.IsNullOrEmpty(rowItem.Chosen_Item.Rate) || String.IsNullOrWhiteSpace(rowItem.Chosen_Item.Rate)))
				{
					Rate.Text = rowItem.Chosen_Item.Rate;
				}
				if (!(String.IsNullOrEmpty(rowItem.Chosen_Item.Weight) || String.IsNullOrWhiteSpace(rowItem.Chosen_Item.Weight)))
				{
					Weight.Text = rowItem.Chosen_Item.Weight;
				}
				if (!(String.IsNullOrEmpty(rowItem.Chosen_Item.SubName) || String.IsNullOrWhiteSpace(rowItem.Chosen_Item.SubName)))
				{
					Item_Subname.Text = rowItem.Chosen_Item.SubName;
				}
				else
				{
					Item_Subname.Text = null;
				}
			}

			if (Measurement.SelectedIndex < 0 && Item_Name.SelectedIndex > 0)
			{
				Measurement.Text = "PC";
			}
		}

		private void Amount_TextChanged(object sender, EventArgs e)
		{
			if (this.Disposing || this.IsDisposed) return;
			double amount_convert = 0.00d;
			if (!(String.IsNullOrEmpty(Amount.Text) || String.IsNullOrWhiteSpace(Amount.Text)))
			{
				double.TryParse(Amount.Text, out amount_convert);
			}
			BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[row_index].Amount = amount_convert;
			BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].UpdateTotal();
		}

		private void Item_Name_TextChanged(object sender, EventArgs e)
		{
			if (this.Disposing || this.IsDisposed) return;
			if (_suspendEvents) return;

			ComboBox itemComboBox = this.Controls["Item_Name"] as ComboBox;

			if (itemComboBox.Text != "Billing.Classes.Single_ItemData")
			{
				var rowItem = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[row_index];
				string typedText = itemComboBox.Text.Trim();
				int matchedIndex = -1;

				if (ItemsList != null)
				{
					for (int i = 0; i < ItemsList.Count; i++)
					{
						var item = ItemsList[i];
						if (item != null)
						{
							string displayName = ((item.Name ?? "") + " " + (item.SubName ?? "")).Trim();
							if (string.Equals(displayName, typedText, StringComparison.OrdinalIgnoreCase))
							{
								matchedIndex = i;
								break;
							}
						}
					}
				}

				if (matchedIndex != -1)
				{
					chosen_index_2 = matchedIndex;
					var selected = ItemsList[matchedIndex];
					double tmp;
					rowItem.Item_Name = selected.Name;
					rowItem.Item_Sub_Name = selected.SubName;
					if (double.TryParse(selected.Rate, out tmp)) rowItem.Rate = tmp; else rowItem.Rate = 0;
					if (double.TryParse(selected.Weight, out tmp)) rowItem.Weight = tmp; else rowItem.Weight = 0;
					rowItem.Chosen_Item = selected.Clone();

					try
					{
						_suspendEvents = true;
						if (!(String.IsNullOrEmpty(rowItem.Chosen_Item.Rate) || String.IsNullOrWhiteSpace(rowItem.Chosen_Item.Rate)))
						{
							Rate.Text = rowItem.Chosen_Item.Rate;
						}
						else
						{
							Rate.Text = null;
						}
						if (!(String.IsNullOrEmpty(rowItem.Chosen_Item.Weight) || String.IsNullOrWhiteSpace(rowItem.Chosen_Item.Weight)))
						{
							Weight.Text = rowItem.Chosen_Item.Weight;
						}
						else
						{
							Weight.Text = null;
						}
						if (!(String.IsNullOrEmpty(rowItem.Chosen_Item.SubName) || String.IsNullOrWhiteSpace(rowItem.Chosen_Item.SubName)))
						{
							Item_Subname.Text = rowItem.Chosen_Item.SubName;
						}
						else
						{
							Item_Subname.Text = null;
						}
					}
					finally
					{
						_suspendEvents = false;
					}

					if (Measurement.SelectedIndex < 0 && matchedIndex > 0)
					{
						Measurement.Text = "PC";
					}
				}
				else
				{
					if (itemComboBox.Text.Contains(" "))
					{
						String temporary_check = string.Join(" ", itemComboBox.Text.Split().Take(itemComboBox.Text.Split().Length - 1));
						String[] words = itemComboBox.Text.Split(' ');
						String LastWord = words[words.Count() - 1];

						if (!(String.IsNullOrEmpty(temporary_check) || String.IsNullOrWhiteSpace(temporary_check)))
						{
							if (ItemsList != null)
							{
								List<int> matchingIndices = ItemsList
								.Select((p, index) => new { Object = p, Index = index })
								.Where(obj => obj.Object.Name == temporary_check && obj.Object.SubName == LastWord)
								.Select(obj => obj.Index)
								.ToList();
								if (matchingIndices.Count() == 0 && !String.IsNullOrEmpty(rowItem.Item_Sub_Name) && LastWord != rowItem.Item_Sub_Name)
								{
									rowItem.Item_Name = temporary_check;
									rowItem.Item_Sub_Name = LastWord;
									try
									{
										_suspendEvents = true;
										Item_Subname.Text = rowItem.Item_Sub_Name;
									}
									finally
									{
										_suspendEvents = false;
									}
								}
								else if (matchingIndices.Count() == 0 && !String.IsNullOrEmpty(rowItem.Item_Name) && itemComboBox.Text.StartsWith(rowItem.Item_Name + " "))
								{
									string editedSubName = itemComboBox.Text.Substring(rowItem.Item_Name.Length + 1);
									rowItem.Item_Sub_Name = String.IsNullOrWhiteSpace(editedSubName) ? null : editedSubName;
									try
									{
										_suspendEvents = true;
										Item_Subname.Text = rowItem.Item_Sub_Name;
									}
									finally
									{
										_suspendEvents = false;
									}
								}
								else if (matchingIndices.Count() == 0 && LastWord != rowItem.Item_Sub_Name)
								{
									if (!String.IsNullOrEmpty(itemComboBox.Text))
									{
										rowItem.Item_Name = itemComboBox.Text;
									}
									else
									{
										rowItem.Item_Name = null;
									}
								}
								else if (matchingIndices.Count() == 0)
								{
									if (!String.IsNullOrEmpty(temporary_check))
									{
										rowItem.Item_Name = temporary_check;
									}
									else
									{
										rowItem.Item_Name = null;
									}
								}
							}
						}
					}
					else
					{
						String temporary_check = itemComboBox.Text;
						if (ItemsList != null)
						{
							bool isTemporaryCheckPresent = false;
							foreach (var item in ItemsList)
							{
								if (item.Name == temporary_check)
								{
									isTemporaryCheckPresent = true;
									break;
								}
							}

							if (!isTemporaryCheckPresent)
							{
								if (!String.IsNullOrEmpty(itemComboBox.Text))
								{
									BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[row_index].Item_Name = itemComboBox.Text;
								}
							}
						}
					}
				}
			}
		}

		private void Weight_TextChanged(object sender, EventArgs e)
		{
			if (this.Disposing || this.IsDisposed) return;
			double weight_convert = 0.00d;
			if (!(String.IsNullOrEmpty(Weight.Text) || String.IsNullOrWhiteSpace(Weight.Text)))
			{
				double.TryParse(Weight.Text, out weight_convert);
			}
			BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[row_index].Weight = weight_convert;
		}

		private void Rate_TextChanged(object sender, EventArgs e)
		{
			if (this.Disposing || this.IsDisposed) return;
			double rate_convert = 0.00d;
			if (!(String.IsNullOrEmpty(Rate.Text) || String.IsNullOrWhiteSpace(Rate.Text)))
			{
				double.TryParse(Rate.Text, out rate_convert);
			}
			BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[row_index].Rate = rate_convert;
			Amount.Text = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[row_index].Amount.ToString("F");
		}

		public void ClearItems()
		{
			for (int i = 0; i < BillingDataService.Instance.Item_For_Page.Count(); i++)
			{
				BillingDataService.Instance.Item_For_Page[i].Items[row_index].Item_Name = null;
				BillingDataService.Instance.Item_For_Page[i].Items[row_index].Item_Sub_Name = null;
				BillingDataService.Instance.Item_For_Page[i].Items[row_index].Measurement = null;
				BillingDataService.Instance.Item_For_Page[i].Items[row_index].Rate = 0.00d;
				BillingDataService.Instance.Item_For_Page[i].Items[row_index].Weight = 0.00d;
				BillingDataService.Instance.Item_For_Page[i].Items[row_index].Amount = 0.00d;
				BillingDataService.Instance.Item_For_Page[i].Items[row_index].Chosen_Item = new Single_ItemData();
			}
			Item_Name.Text = null;
			Item_Subname.Text = null;
			Quantity.Text = null;
			Weight.Text = null;
			Rate.Text = null;
			Amount.Text = null;
			Measurement.Text = null;
			Measurement.SelectedIndex = -1;
			ItemsList = new List<Single_ItemData>();
			Temp_Item = new Single_ItemData();
			Temp_Item_2 = new Item();
			Item_Name.DataSource = null;
			Item_Name.DataBindings.Clear();
			Item_Name.Items.Clear();
			List_no = null;
			Rate_save = "0.00";
			Weight_save = "0.00";
		}

		private void Item_Subname_TextChanged(object sender, EventArgs e)
		{
			if (this.Disposing || this.IsDisposed) return;
			var itemModel = BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1].Items[row_index];
			itemModel.Item_Sub_Name = Item_Subname.Text;
			if (!_suspendEvents)
			{
				try
				{
					_suspendEvents = true;
					string baseName = itemModel.Item_Name ?? string.Empty;
					if (!string.IsNullOrEmpty(baseName) && !string.IsNullOrEmpty(itemModel.Item_Sub_Name))
					{
						Item_Name.Text = baseName + " " + itemModel.Item_Sub_Name;
					}
					else if (!string.IsNullOrEmpty(baseName))
					{
						Item_Name.Text = baseName;
					}
					else
					{
						Item_Name.Text = itemModel.Item_Sub_Name ?? string.Empty;
					}
				}
				finally
				{
					_suspendEvents = false;
				}
			}
		}

		private void Item_Name_KeyDown(object sender, KeyEventArgs e)
		{
			//if (e.KeyCode == Keys.Enter)
			//{
			//	test = Item_Name.DroppedDown;

			//	e.Handled = true;
			//}
		}

		private void Item_Name_KeyUp(object sender, KeyEventArgs e)
		{
			//if (e.KeyCode == Keys.Enter)
			//{
			//	if (test == Item_Name.DroppedDown)
			//	{
			//		Item_Name.DroppedDown = !test;
			//	}
			//	e.Handled = true;
			//}
		}

		private void Item_Name_DropDown(object sender, EventArgs e)
		{
			if (_suspendEvents) return;
			if (!_isPopulated)
			{
				if (ItemsList_Display_Name != null)
				{
					_suspendEvents = true;
					Item_Name.BeginUpdate();
					try
					{
						Item_Name.DataSource = null;
						Item_Name.DataSource = ItemsList_Display_Name.ToArray();
						Item_Name.SelectedIndex = -1;
						_isPopulated = true;
					}
					finally
					{
						Item_Name.EndUpdate();
						_suspendEvents = false;
					}
				}
			}

			int desiredIndex = chosen_index_2;

			if (chosen_index_2 >= 0 && chosen_index_2 < Item_Name.Items.Count)
			{
				Item_Name.SelectedIndex = chosen_index_2;
			}
		}
	}
}
