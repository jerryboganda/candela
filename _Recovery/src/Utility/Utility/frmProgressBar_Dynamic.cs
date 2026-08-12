using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Utility;

[DesignerGenerated]
public class frmProgressBar_Dynamic : Form
{
	public delegate void SetControlValueCallback();

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Worker")]
	private BackgroundWorker _Worker;

	[AccessedThroughProperty("PB")]
	private ProgressBar _PB;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	public int TotalRows;

	private int Delay;

	public string strMessage;

	public int intLoopCount;

	public string propName;

	public object propValue;

	private int intValue;

	private int[] intReturn;

	public bool KillProcess;

	public virtual BackgroundWorker Worker
	{
		[DebuggerNonUserCode]
		get
		{
			return _Worker;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			DoWorkEventHandler value2 = Worker_DoWork;
			if (_Worker != null)
			{
				_Worker.DoWork -= value2;
			}
			_Worker = value;
			if (_Worker != null)
			{
				_Worker.DoWork += value2;
			}
		}
	}

	public virtual ProgressBar PB
	{
		[DebuggerNonUserCode]
		get
		{
			return _PB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PB = value;
		}
	}

	internal virtual Button btnCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancel_Click;
			if (_btnCancel != null)
			{
				_btnCancel.Click -= value2;
			}
			_btnCancel = value;
			if (_btnCancel != null)
			{
				_btnCancel.Click += value2;
			}
		}
	}

	public virtual Label lblStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStatus = value;
		}
	}

	public int Value
	{
		set
		{
			intValue = value;
		}
	}

	public int[] Return1 => intReturn;

	// C# has no syntax for parameterized property 'ReturnIndex'.
	public object get_ReturnIndex(int Index)
	{
		return intReturn[Index];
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.PB = new System.Windows.Forms.ProgressBar();
		this.Worker = new System.ComponentModel.BackgroundWorker();
		this.lblStatus = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.SuspendLayout();
		System.Windows.Forms.ProgressBar pB = this.PB;
		System.Drawing.Point location = new System.Drawing.Point(12, 6);
		pB.Location = location;
		this.PB.Name = "PB";
		System.Windows.Forms.ProgressBar pB2 = this.PB;
		System.Drawing.Size size = new System.Drawing.Size(436, 26);
		pB2.Size = size;
		this.PB.TabIndex = 0;
		this.Worker.WorkerReportsProgress = true;
		this.Worker.WorkerSupportsCancellation = true;
		this.lblStatus.AutoSize = true;
		System.Windows.Forms.Label label = this.lblStatus;
		location = new System.Drawing.Point(12, 39);
		label.Location = location;
		this.lblStatus.Name = "lblStatus";
		System.Windows.Forms.Label label2 = this.lblStatus;
		size = new System.Drawing.Size(39, 13);
		label2.Size = size;
		this.lblStatus.TabIndex = 1;
		this.lblStatus.Text = "Label1";
		System.Windows.Forms.Button button = this.btnCancel;
		location = new System.Drawing.Point(220, 30);
		button.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button2 = this.btnCancel;
		size = new System.Drawing.Size(75, 22);
		button2.Size = size;
		this.btnCancel.TabIndex = 2;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(452, 56);
		this.ClientSize = size;
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.lblStatus);
		this.Controls.Add(this.PB);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmProgressBar_Dynamic";
		this.Text = "Progress Bar";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmProgressBar_Dynamic_Load(object sender, EventArgs e)
	{
		PB.Maximum = TotalRows;
		lblStatus.Text = strMessage;
	}

	public frmProgressBar_Dynamic()
	{
		base.Load += frmProgressBar_Dynamic_Load;
		__ENCAddToList(this);
		intReturn = new int[100];
		KillProcess = false;
		InitializeComponent();
	}

	public frmProgressBar_Dynamic(int intRows, string strMsg, string Action = "Progress Bar")
	{
		base.Load += frmProgressBar_Dynamic_Load;
		__ENCAddToList(this);
		intReturn = new int[100];
		KillProcess = false;
		InitializeComponent();
		TotalRows = intRows;
		strMessage = strMsg;
		Text = Action.ToString();
	}

	public void FillPrograssBar()
	{
		int num = intValue;
		checked
		{
			int num2 = TotalRows - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 <= num5)
				{
					PB.Value++;
					num3++;
					continue;
				}
				break;
			}
		}
	}

	public void SetControlPropertyValue()
	{
	}

	private void Worker_DoWork(object sender, DoWorkEventArgs e)
	{
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		KillProcess = true;
		ParentForm.Close();
		Dispose();
	}
}
