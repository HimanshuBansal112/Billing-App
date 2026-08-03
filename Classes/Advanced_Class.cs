using System;
using System.Collections.Generic;
using System.Linq;

namespace Billing.Classes
{
	public class BillingDataService
	{
		private static BillingDataService _instance;
		public static BillingDataService Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new BillingDataService();
				}
				return _instance;
			}
		}
		public String BillNo { get; set; }
		public String Industry_Name { get; set; }
		public DateTime Chosen_Date { get; set; }
		public Single_CustomerData chosen_customer { get; set; }
		public String chosen_Listno { get; set; }
		public Transport_Detail Transport { get; set; }
		public Amounts Amount { get; set; }
		public int Page_No { get; set; }
		public String Page_No_Show { get; set; }
		public List<ItemList> Item_For_Page { get; set; }
		public bool Loaded { get; set; }
		public List<Slip_Data> SlipData { get; set; }
		public String Total_Weight { get; set; }
		public String Total_Quantity { get; set; }
		public BillingCopy Billing_Copy { get; set; }
	}
}
