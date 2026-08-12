using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace ConfigMessagingUtility;

[DesignerGenerated]
public class frmVarifiedDataPOPUP : Form
{
	private IContainer components;

	private DataSet _datset;

	[field: AccessedThroughProperty("dgv")]
	internal virtual DataGridView dgv
	{
		get; [MethodImpl(MethodImplOptions.Synchronized)]
		set;
	}

	public DataSet datset
	{
		get
		{
			return _datset;
		}
		set
		{
			_datset = value;
		}
	}

	public frmVarifiedDataPOPUP()
	{
		base.Load += frmVarifiedDataPOPUP_Load;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigMessagingUtility.frmVarifiedDataPOPUP));
		this.dgv = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.dgv).BeginInit();
		base.SuspendLayout();
		this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
		this.dgv.Location = new System.Drawing.Point(0, 0);
		this.dgv.Name = "dgv";
		this.dgv.ReadOnly = true;
		this.dgv.Size = new System.Drawing.Size(482, 344);
		this.dgv.TabIndex = 0;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(482, 344);
		base.Controls.Add(this.dgv);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.KeyPreview = true;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmVarifiedDataPOPUP";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Verify Data";
		base.TopMost = true;
		((System.ComponentModel.ISupportInitialize)this.dgv).EndInit();
		base.ResumeLayout(false);
	}

	private void frmVarifiedDataPOPUP_Load(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				dgv.DataSource = datset.Tables[0];
				Refresh();
				int num = dgv.RowCount - 1;
				for (int i = 0; i <= num; i++)
				{
					if (Operators.ConditionalCompareObjectEqual(dgv.Rows[i].Cells[1].Value, dgv.Rows[i].Cells[2].Value, TextCompare: false))
					{
						dgv.Rows[i].Cells[1].Style.BackColor = Color.LightBlue;
						dgv.Rows[i].Cells[2].Style.BackColor = Color.LightBlue;
					}
					else
					{
						dgv.Rows[i].Cells[1].Style.BackColor = Color.Red;
						dgv.Rows[i].Cells[2].Style.BackColor = Color.Red;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}
}
