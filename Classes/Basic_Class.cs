using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Billing.Classes
{
	public class BillingCopy
	{
		public String BillNo { get; set; }
		//public String Industry_Name { get; set; }
		public DateTime Chosen_Date { get; set; }
		public Single_CustomerData chosen_customer { get; set; }
		public String chosen_Listno { get; set; }
		public Transport_Detail Transport { get; set; }
		public Amounts Amount { get; set; }
		public int Page_No { get; set; }
		//public String Page_No_Show { get; set; }
		public List<ItemList> Item_For_Page { get; set; }
		//public bool Loaded { get; set; }
		//public List<Slip_Data> SlipData { get; set; }
		public String Total_Weight { get; set; }
		public String Total_Quantity { get; set; }
	}

	public class Slip_Data
	{
		public String Item_Name { get; set; }
		//public List<int> Index { get; set; }
		public List<String> Item_SubName { get; set; }
		public List<String> Item_Quantity { get; set; }
		public List<String> Item_Rate { get; set; }
		public List<String> Item_Amount { get; set; }
	}

	public class Single_CustomerData
	{
		public String CustomerNo { get; set; }
		public String Name { get; set; }
		public String Address { get; set; }
		public String City { get; set; }
		public String GSTIN { get; set; }
		public String Date { get; set; }
		public String State { get; set; }
		public String StateCode { get; set; }
	}

	public class Single_ItemData
	{
		public String ListNo { get; set; }
		public String ItemNo { get; set; }
		public String Name { get; set; }
		public String SubName { get; set; }
		public String Weight { get; set; }
		public String Rate { get; set; }
		//public string DisplayName => $"{Name} {SubName}";

		public Single_ItemData Clone()
		{
			return new Single_ItemData
			{
				ListNo = this.ListNo,
				ItemNo = this.ItemNo,
				Name = this.Name,
				SubName = this.SubName,
				Weight = this.Weight,
				Rate = this.Rate
			};
		}
	}

	public class Transport_Detail
	{
		public String Transport { get; set; }
		public String Destination { get; set; }
		public String Freight { get; set; }
		public String L_R_No { get; set; }
		public String Transport_date { get; set; }
		public String P_Mark { get; set; }
		public String HSN_Code { get; set; }
		public String Total_Weight { get; set; }
		public String E_R_N_No { get; set; }
		public String Total_Qty { get; set; }
	}

	public class Amounts
	{
		public List<String> Total_Each_Pages { get; set; }
		//public List<String> Carry_Forward_Each_Pages { get; set; }
		public String Total_Of_Pages { get; set; }
		public String Discount_Percentage { get; set; }
		public String Discount_Amount { get; set; }
		public String After_Discount_Amount { get; set; }
		public String Tax_1_Method { get; set; }
		public String Tax_1_Percentage { get; set; }
		public String Tax_1_Amount { get; set; }
		public String Tax_2_Method { get; set; }
		public String Tax_2_Percentage { get; set; }
		public String Tax_2_Amount { get; set; }
		public String Total { get; set; }
		public String Round_Off { get; set; }
		public String Gross_Bill_Amount { get; set; }
	}

	public class Item : INotifyPropertyChanged
	{
		public double Conversion_tool;
		public event PropertyChangedEventHandler PropertyChanged;

		private double _rate;
		public double Rate
		{
			get => _rate;
			set
			{
				if (_rate != value)
				{
					_rate = value;
					OnPropertyChanged();
					UpdateAmount();
				}
			}
		}

		private Single_ItemData _chosen_Item;
		public Single_ItemData Chosen_Item
		{
			get => _chosen_Item;
			set
			{
				// always store a clone to prevent shared-reference bugs between rows and the cache
				if (value == null)
				{
					if (_chosen_Item != null)
					{
						_chosen_Item = null;
						OnPropertyChanged();
						Item_Changed();
					}
					return;
				}

				var incoming = value.Clone();
				// shallow value-equality check to avoid unnecessary notifications
				if (_chosen_Item == null || _chosen_Item.ItemNo != incoming.ItemNo || _chosen_Item.Name != incoming.Name || _chosen_Item.SubName != incoming.SubName || _chosen_Item.Rate != incoming.Rate || _chosen_Item.Weight != incoming.Weight)
				{
					_chosen_Item = incoming;
					OnPropertyChanged();
					Item_Changed();
				}
			}
		}

		public Single_ItemData Save_chosen_item;

		private string _item_Name;
		public string Item_Name
		{
			get => _item_Name;
			set
			{
				if (_item_Name != value)
				{
					_item_Name = value;
					OnPropertyChanged();
				}
			}
		}

		private string _item_Sub_Name;
		public string Item_Sub_Name
		{
			get => _item_Sub_Name;
			set
			{
				if (_item_Sub_Name != value)
				{
					_item_Sub_Name = value;
					OnPropertyChanged();
				}
			}
		}

		private double _quantity;
		public double Quantity
		{
			get => _quantity;
			set
			{
				if (_quantity != value)
				{
					_quantity = value;
					OnPropertyChanged();
					UpdateAmount();
				}
			}
		}


		private double _weight;
		public double Weight
		{
			get => _weight;
			set
			{
				if (_weight != value)
				{
					_weight = value;
					OnPropertyChanged();
					UpdateAmount();
				}
			}
		}

		private string _measurement;
		public string Measurement
		{
			get => _measurement;
			set
			{
				if (_measurement != value)
				{
					_measurement = value;
					OnPropertyChanged();
					UpdateAmount();
				}
			}
		}

		private double _amount;
		public double Amount
		{
			get => _amount;
			set
			{
				if (_amount != value)
				{
					_amount = value;
					OnPropertyChanged(nameof(Amount));
				}
			}
		}

		protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		private void UpdateAmount()
		{
			Amount = Quantity * Rate;
		}

		private void Item_Changed()
		{
			if (Chosen_Item != null)
			{
				Conversion_tool = 0.0d;
				if (!(String.IsNullOrEmpty(Chosen_Item.Rate) || String.IsNullOrWhiteSpace(Chosen_Item.Rate)))
				{
					Double.TryParse(Chosen_Item.Rate, out Conversion_tool);
					Rate = Conversion_tool;
				}
				if (!(String.IsNullOrEmpty(Chosen_Item.Name) || String.IsNullOrWhiteSpace(Chosen_Item.Name)))
				{
					Item_Name = Chosen_Item.Name;
				}
				if (!(String.IsNullOrEmpty(Chosen_Item.SubName) || String.IsNullOrWhiteSpace(Chosen_Item.SubName)))
				{
					Item_Sub_Name = Chosen_Item.SubName;
				}
				if (!(String.IsNullOrEmpty(Chosen_Item.Weight) || String.IsNullOrWhiteSpace(Chosen_Item.Weight)))
				{
					Conversion_tool = 0.0d;
					Double.TryParse(Chosen_Item.Weight, out Conversion_tool);
					Weight = Conversion_tool;
				}
			}
		}
	}


	public class ItemList : INotifyPropertyChanged
	{
		private ObservableCollection<Item> _items;
		public ObservableCollection<Item> Items
		{
			get => _items;
			set
			{
				if (_items != value)
				{
					if (_items != null)
					{
						foreach (var item in _items)
							item.PropertyChanged -= Item_PropertyChanged;
					}

					_items = value;

					if (_items != null)
					{
						foreach (var item in _items)
							item.PropertyChanged += Item_PropertyChanged;
					}

					UpdateTotal();
				}
			}
		}

		private double _total;
		public double Total
		{
			get => _total;
			set
			{
				if (_total != value)
				{
					_total = value;
					OnPropertyChanged();
				}
			}
		}

		public ItemList()
		{
			_items = new ObservableCollection<Item>();
			_items.CollectionChanged += (sender, args) =>
			{
				if (args.OldItems != null)
				{
					foreach (var item in args.OldItems.OfType<Item>())
						item.PropertyChanged -= Item_PropertyChanged;
				}

				if (args.NewItems != null)
				{
					foreach (var item in args.NewItems.OfType<Item>())
						item.PropertyChanged += Item_PropertyChanged;
				}

				UpdateTotal();
			};
			PropertyChanged += (sender, args) =>
			{
				if (args.PropertyName == nameof(Total))
				{
					OnPropertyChanged(nameof(Total_2));
				}
			};
		}

		private void Item_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(Item.Amount))
				UpdateTotal();
		}

		public void UpdateTotal()
		{
			Total = Items.Sum(i => i.Amount);
		}

		public event PropertyChangedEventHandler PropertyChanged;

		protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		public string Total_2
		{
			get { return Total.ToString(); }
		}
	}


	public class Weight_With_Page
	{
		public String Uncontinued_Page { get; set; }
		public String Continued_Page { get; set; }
		public String Complete_Page { get; set; }
	}

	public class Quantity_With_Page
	{
		public String Uncontinued_Page { get; set; }
		public String Continued_Page { get; set; }
		public String Complete_Page { get; set; }
	}

	public class Items_With_Page
	{
		//public List<Single_BillItemData> Items { get; set; }
		public int Page_No { get; set; }
	}

	public class ConfigJSONData
	{
		public int Pages_Count_Per_Item_Page { get; set; }
		public bool Pages_Heading_Enabled { get; set; }
		public List<String> Pages_Heading { get; set; }
		public bool Owner_GST_Enabled { get; set; }
		public String Owner_GST { get; set; }
		public bool Owner_Pan_Enabled { get; set; }
		public String Owner_Pan { get; set; }
		public bool Owner_Office_Number_Enabled { get; set; }
		public String Owner_Office_Number { get; set; }
		public bool Owner_Mobile_Number_Enabled { get; set; }
		public String Owner_Mobile_Number { get; set; }
		public String Owner_Industry_Name { get; set; }
		public bool Owner_Industry_Address_Enabled { get; set; }
		public String Owner_Industry_Address { get; set; }
		public bool Owner_Work_Line_Enabled { get; set; }
		public String Owner_Work_Line { get; set; }
		public bool Account_Name_Enabled { get; set; }
		public String Account_Name { get; set; }
		public bool Account_No_Enabled { get; set; }
		public string Account_No { get; set; }
		public bool IFSC_Code_Enabled { get; set; }
		public string IFSC_Code { get; set; }
		public bool Owner_Terms_Conditions_Apply { get; set; }
		public int Owner_Terms_Conditions_Count { get; set; }
		public List<String> Owner_Terms_Conditions_Points { get; set; }
		public bool Owner_Signature_Heading_Enabled { get; set; }
		public String Owner_Signature_Heading { get; set; }
	}

	public class FullConfigJSON
	{
		public ConfigJSONData Default { get; set; }
		public List<String> Industries_Name { get; set; }
		public List<ConfigJSONData> Industries_Data { get; set; }
		private String _default_Industry;
		public String Default_Industry
		{
			get
			{
				if (Industries_Name.Contains(this._default_Industry))
				{
					return this._default_Industry;
				}
				else
				{
					this._default_Industry = null;
					return null;
				}
			}
			set
			{
				if (Industries_Name.Contains(value))
				{
					this._default_Industry = value;
				}
				else
				{
					this._default_Industry = null;
				}
			}
		}
	}
}
