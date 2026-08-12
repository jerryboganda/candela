using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmRdlcViewer : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("ReportViewer1")]
	private ReportViewer _ReportViewer1;

	private bool _Print;

	internal virtual ReportViewer ReportViewer1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ReportViewer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ReportViewer1 = value;
		}
	}

	public bool Print
	{
		get
		{
			return _Print;
		}
		set
		{
			_Print = value;
		}
	}

	[DebuggerNonUserCode]
	public frmRdlcViewer()
	{
		base.Load += frmRdlcViewer_Load;
		__ENCAddToList(this);
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.ReportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
		this.SuspendLayout();
		this.ReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
		Microsoft.Reporting.WinForms.ReportViewer reportViewer = this.ReportViewer1;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		reportViewer.Location = location;
		this.ReportViewer1.Name = "ReportViewer1";
		Microsoft.Reporting.WinForms.ReportViewer reportViewer2 = this.ReportViewer1;
		System.Drawing.Size size = new System.Drawing.Size(505, 369);
		reportViewer2.Size = size;
		this.ReportViewer1.TabIndex = 0;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(505, 369);
		this.ClientSize = size;
		this.Controls.Add(this.ReportViewer1);
		this.Name = "frmRdlcViewer";
		this.Text = "Rdlc Viewer";
		this.ResumeLayout(false);
	}

	private void frmRdlcViewer_Load(object sender, EventArgs e)
	{
		ReportViewer1.RefreshReport();
		if (Print)
		{
			SQLReportUtils sQLReportUtils = new SQLReportUtils();
			sQLReportUtils.Print(ReportViewer1.LocalReport, SQLReportUtils.Orientation.Portrait);
			Print = false;
			Close();
		}
	}
}
