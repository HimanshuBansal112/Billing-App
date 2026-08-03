using Billing.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Billing
{
	public partial class MyControlTotal : UserControl
	{
		public MyControlTotal()
		{
			InitializeComponent();
			// Get a reference to the quantity text box control
			TextBox totalTextBox = this.Controls["Total_Amount"] as TextBox;

			// Bind the Quantity property of your class to the Text property of the quantity text box control
			totalTextBox.DataBindings.Add("Text", BillingDataService.Instance.Item_For_Page[BillingDataService.Instance.Page_No - 1], "Total", true, DataSourceUpdateMode.OnPropertyChanged);
		}
	}
}
