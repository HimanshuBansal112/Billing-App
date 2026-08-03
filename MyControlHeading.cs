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
	public partial class MyControlHeading : UserControl
	{
		public MyControlHeading()
		{
			InitializeComponent();
			Label page_label = this.Controls["Page_no"] as Label;
			page_label.DataBindings.Add("Text", BillingDataService.Instance, "Page_No_Show", true, DataSourceUpdateMode.OnPropertyChanged);
		}

		private void MyControlHeading_Load(object sender, EventArgs e)
		{

		}

		private void Page_no_Click(object sender, EventArgs e)
		{

		}
	}
}
