namespace Billing
{
	partial class MyControlButtons
	{
		/// <summary> 
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary> 
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Component Designer generated code

		/// <summary> 
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.NextPage = new System.Windows.Forms.Button();
			this.PreviousPage = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// NextPage
			// 
			this.NextPage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.NextPage.Location = new System.Drawing.Point(18, 15);
			this.NextPage.Name = "NextPage";
			this.NextPage.Size = new System.Drawing.Size(96, 31);
			this.NextPage.TabIndex = 0;
			this.NextPage.Text = "Next";
			this.NextPage.UseVisualStyleBackColor = true;
			this.NextPage.Click += new System.EventHandler(this.NextPage_Click);
			// 
			// PreviousPage
			// 
			this.PreviousPage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.PreviousPage.Location = new System.Drawing.Point(120, 15);
			this.PreviousPage.Name = "PreviousPage";
			this.PreviousPage.Size = new System.Drawing.Size(96, 31);
			this.PreviousPage.TabIndex = 1;
			this.PreviousPage.Text = "Back";
			this.PreviousPage.UseVisualStyleBackColor = true;
			this.PreviousPage.Click += new System.EventHandler(this.PreviousPage_Click);
			// 
			// MyControlButtons
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.PreviousPage);
			this.Controls.Add(this.NextPage);
			this.Name = "MyControlButtons";
			this.Size = new System.Drawing.Size(838, 63);
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button NextPage;
		private System.Windows.Forms.Button PreviousPage;
	}
}
