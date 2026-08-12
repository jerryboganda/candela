using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPaymentThroughAlifPay : Form, IGeneral
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct VB_0024StateMachine_2_CheckInvoice : IAsyncStateMachine
	{
		internal object _0024awaiter_0;

		internal AsyncVoidMethodBuilder _0024Builder;

		internal object _0024Stack;

		internal int _0024State;

		internal frmPaymentThroughAlifPay _0024VB_0024Me;

		internal string _0024VB_0024ResumableLocal_BaseURL_00241;

		internal object _0024VB_0024ResumableLocal_content_00241;

		internal HttpClient _0024VB_0024ResumableLocal_httpClient_00241;

		internal JObject _0024VB_0024ResumableLocal_jsonObj_00241;

		internal JObject _0024VB_0024ResumableLocal_jsonResponse_00241;

		internal object _0024VB_0024ResumableLocal_jsonString_00241;

		internal HttpRequestMessage _0024VB_0024ResumableLocal_response_00241;

		internal object _0024VB_0024ResumableLocal_response1_00241;

		internal string _0024VB_0024ResumableLocal_responseContent_00241;

		internal string _0024VB_0024ResumableLocal_URL_00241;

		[CompilerGenerated]
		internal void MoveNext()
		{
			bool flag = true;
			try
			{
				switch (_0024State)
				{
				default:
					_0024VB_0024ResumableLocal_httpClient_00241 = new HttpClient();
					break;
				case 0:
					break;
				}
				try
				{
					object objectValue;
					switch (_0024State)
					{
					default:
						_0024VB_0024ResumableLocal_BaseURL_00241 = global::Utility.Utility.GetSystemConfigurationValue("AlifApiUrl");
						_0024VB_0024ResumableLocal_URL_00241 = _0024VB_0024ResumableLocal_BaseURL_00241 + "/invoice/check";
						_0024VB_0024ResumableLocal_jsonObj_00241 = new JObject();
						_0024VB_0024ResumableLocal_jsonObj_00241["invoice_id"] = _0024VB_0024Me.Id;
						_0024VB_0024ResumableLocal_jsonString_00241 = JsonConvert.SerializeObject(_0024VB_0024ResumableLocal_jsonObj_00241);
						_0024VB_0024ResumableLocal_response_00241 = new HttpRequestMessage(HttpMethod.Post, _0024VB_0024ResumableLocal_URL_00241);
						_0024VB_0024ResumableLocal_response_00241.Headers.Add("Cashbox-token", _0024VB_0024Me.registrationNum);
						_0024VB_0024ResumableLocal_response_00241.Headers.Add("Accept", "application/json");
						_0024VB_0024ResumableLocal_content_00241 = new StringContent(Conversions.ToString(_0024VB_0024ResumableLocal_jsonString_00241), null, "application/json");
						_0024VB_0024ResumableLocal_response_00241.Content = (HttpContent)_0024VB_0024ResumableLocal_content_00241;
						_0024VB_0024ResumableLocal_response1_00241 = _0024VB_0024ResumableLocal_httpClient_00241.SendAsync(_0024VB_0024ResumableLocal_response_00241).Result;
						NewLateBinding.LateCall(_0024VB_0024ResumableLocal_response1_00241, null, "EnsureSuccessStatusCode", new object[0], null, null, null, IgnoreReturn: true);
						objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(_0024VB_0024ResumableLocal_response1_00241, null, "Content", new object[0], null, null, null), null, "ReadAsStringAsync", new object[0], null, null, null), null, "GetAwaiter", new object[0], null, null, null));
						if (!Conversions.ToBoolean(NewLateBinding.LateGet(objectValue, null, "IsCompleted", new object[0], null, null, null)))
						{
							_0024State = 0;
							_0024awaiter_0 = RuntimeHelpers.GetObjectValue(objectValue);
							ICriticalNotifyCompletion awaiter = objectValue as ICriticalNotifyCompletion;
							if (awaiter != null)
							{
								_0024Builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							}
							else
							{
								INotifyCompletion awaiter2 = (INotifyCompletion)objectValue;
								_0024Builder.AwaitOnCompleted(ref awaiter2, ref this);
							}
							flag = false;
							return;
						}
						break;
					case 0:
						_0024State = -1;
						objectValue = RuntimeHelpers.GetObjectValue(_0024awaiter_0);
						break;
					}
					object obj = NewLateBinding.LateGet(objectValue, null, "GetResult", new object[0], null, null, null);
					objectValue = null;
					string text = Conversions.ToString(obj);
					_0024VB_0024ResumableLocal_responseContent_00241 = text;
					_0024VB_0024ResumableLocal_jsonResponse_00241 = JObject.Parse(_0024VB_0024ResumableLocal_responseContent_00241);
					_0024VB_0024Me.Id = _0024VB_0024ResumableLocal_jsonResponse_00241["id"].ToObject<int>();
					_0024VB_0024Me.Status = _0024VB_0024ResumableLocal_jsonResponse_00241["status"].ToString();
					if (Operators.CompareString(_0024VB_0024Me.Status, "PAID", TextCompare: false) == 0)
					{
						_0024VB_0024Me.RefStatus = true;
						_0024VB_0024Me.Close();
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage("The Invoice is still Pending.");
						_0024VB_0024Me.RefStatus = false;
					}
				}
				catch (Exception ex2)
				{
					ProjectData.SetProjectError(ex2);
					Exception ex3 = ex2;
					MessageBox.Show(ex3.Message);
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex4)
			{
				ProjectData.SetProjectError(ex4);
				Exception exception = ex4;
				_0024State = 1;
				_0024Builder.SetException(exception);
				ProjectData.ClearProjectError();
				return;
			}
			_0024State = 1;
			_0024Builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerNonUserCode]
		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine sm)
		{
			_0024Builder.SetStateMachine(sm);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct VB_0024StateMachine_3_CancelInvoice : IAsyncStateMachine
	{
		internal object _0024awaiter_0;

		internal AsyncVoidMethodBuilder _0024Builder;

		internal object _0024Stack;

		internal int _0024State;

		internal frmPaymentThroughAlifPay _0024VB_0024Me;

		internal string _0024VB_0024ResumableLocal_BaseURL_00241;

		internal object _0024VB_0024ResumableLocal_content_00241;

		internal HttpClient _0024VB_0024ResumableLocal_httpClient_00241;

		internal JObject _0024VB_0024ResumableLocal_jsonObj_00241;

		internal JObject _0024VB_0024ResumableLocal_jsonResponse_00241;

		internal object _0024VB_0024ResumableLocal_jsonString_00241;

		internal HttpRequestMessage _0024VB_0024ResumableLocal_response_00241;

		internal object _0024VB_0024ResumableLocal_response1_00241;

		internal string _0024VB_0024ResumableLocal_responseContent_00241;

		internal string _0024VB_0024ResumableLocal_URL_00241;

		[CompilerGenerated]
		internal void MoveNext()
		{
			bool flag = true;
			try
			{
				switch (_0024State)
				{
				default:
					_0024VB_0024ResumableLocal_httpClient_00241 = new HttpClient();
					break;
				case 0:
					break;
				}
				try
				{
					object objectValue;
					switch (_0024State)
					{
					default:
						_0024VB_0024ResumableLocal_BaseURL_00241 = global::Utility.Utility.GetSystemConfigurationValue("AlifApiUrl");
						_0024VB_0024ResumableLocal_URL_00241 = _0024VB_0024ResumableLocal_BaseURL_00241 + "/invoice/cancel";
						_0024VB_0024ResumableLocal_jsonObj_00241 = new JObject();
						_0024VB_0024ResumableLocal_jsonObj_00241["invoice_id"] = _0024VB_0024Me.Id;
						_0024VB_0024ResumableLocal_jsonString_00241 = JsonConvert.SerializeObject(_0024VB_0024ResumableLocal_jsonObj_00241);
						_0024VB_0024ResumableLocal_response_00241 = new HttpRequestMessage(HttpMethod.Post, _0024VB_0024ResumableLocal_URL_00241);
						_0024VB_0024ResumableLocal_response_00241.Headers.Add("Cashbox-token", _0024VB_0024Me.registrationNum);
						_0024VB_0024ResumableLocal_response_00241.Headers.Add("Accept", "application/json");
						_0024VB_0024ResumableLocal_content_00241 = new StringContent(Conversions.ToString(_0024VB_0024ResumableLocal_jsonString_00241), null, "application/json");
						_0024VB_0024ResumableLocal_response_00241.Content = (HttpContent)_0024VB_0024ResumableLocal_content_00241;
						_0024VB_0024ResumableLocal_response1_00241 = _0024VB_0024ResumableLocal_httpClient_00241.SendAsync(_0024VB_0024ResumableLocal_response_00241).Result;
						NewLateBinding.LateCall(_0024VB_0024ResumableLocal_response1_00241, null, "EnsureSuccessStatusCode", new object[0], null, null, null, IgnoreReturn: true);
						objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(_0024VB_0024ResumableLocal_response1_00241, null, "Content", new object[0], null, null, null), null, "ReadAsStringAsync", new object[0], null, null, null), null, "GetAwaiter", new object[0], null, null, null));
						if (!Conversions.ToBoolean(NewLateBinding.LateGet(objectValue, null, "IsCompleted", new object[0], null, null, null)))
						{
							_0024State = 0;
							_0024awaiter_0 = RuntimeHelpers.GetObjectValue(objectValue);
							ICriticalNotifyCompletion awaiter = objectValue as ICriticalNotifyCompletion;
							if (awaiter != null)
							{
								_0024Builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							}
							else
							{
								INotifyCompletion awaiter2 = (INotifyCompletion)objectValue;
								_0024Builder.AwaitOnCompleted(ref awaiter2, ref this);
							}
							flag = false;
							return;
						}
						break;
					case 0:
						_0024State = -1;
						objectValue = RuntimeHelpers.GetObjectValue(_0024awaiter_0);
						break;
					}
					object obj = NewLateBinding.LateGet(objectValue, null, "GetResult", new object[0], null, null, null);
					objectValue = null;
					string text = Conversions.ToString(obj);
					_0024VB_0024ResumableLocal_responseContent_00241 = text;
					_0024VB_0024ResumableLocal_jsonResponse_00241 = JObject.Parse(_0024VB_0024ResumableLocal_responseContent_00241);
					_0024VB_0024Me.Id = _0024VB_0024ResumableLocal_jsonResponse_00241["id"].ToObject<int>();
					_0024VB_0024Me.Status = _0024VB_0024ResumableLocal_jsonResponse_00241["status"].ToString();
					if (Operators.CompareString(_0024VB_0024Me.Status, "CANCELLED", TextCompare: false) == 0)
					{
						_0024VB_0024Me.RefStatus = false;
						_0024VB_0024Me.CancelStatus = true;
						ModUtlGlobalFunctions.ShowInformationMessage("The Invoice is cancelled successfully.");
						_0024VB_0024Me.Close();
					}
				}
				catch (Exception ex2)
				{
					ProjectData.SetProjectError(ex2);
					Exception ex3 = ex2;
					MessageBox.Show(ex3.Message);
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex4)
			{
				ProjectData.SetProjectError(ex4);
				Exception exception = ex4;
				_0024State = 1;
				_0024Builder.SetException(exception);
				ProjectData.ClearProjectError();
				return;
			}
			_0024State = 1;
			_0024Builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerNonUserCode]
		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine sm)
		{
			_0024Builder.SetStateMachine(sm);
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grpMain")]
	private GroupBox _grpMain;

	[AccessedThroughProperty("btnCreateInvoice")]
	private Button _btnCreateInvoice;

	[AccessedThroughProperty("btnFinalInvoice")]
	private Button _btnFinalInvoice;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("txtInvoiceID")]
	private TextBox _txtInvoiceID;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnCancelInvoice")]
	private Button _btnCancelInvoice;

	public string RefNum;

	private int Id;

	private string Status;

	private string _ResponseMessage;

	private string _InvoiceID;

	private bool _RefStatus;

	private bool _CancelStatus;

	private string _registrationNum;

	private string _data;

	internal virtual GroupBox grpMain
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpMain = value;
		}
	}

	internal virtual Button btnCreateInvoice
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCreateInvoice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCreateInvoice_Click;
			if (_btnCreateInvoice != null)
			{
				_btnCreateInvoice.Click -= value2;
			}
			_btnCreateInvoice = value;
			if (_btnCreateInvoice != null)
			{
				_btnCreateInvoice.Click += value2;
			}
		}
	}

	internal virtual Button btnFinalInvoice
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFinalInvoice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFinalInvoice_Click;
			if (_btnFinalInvoice != null)
			{
				_btnFinalInvoice.Click -= value2;
			}
			_btnFinalInvoice = value;
			if (_btnFinalInvoice != null)
			{
				_btnFinalInvoice.Click += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual TextBox txtInvoiceID
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtInvoiceID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtInvoiceID = value;
		}
	}

	internal virtual Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual Button btnCancelInvoice
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelInvoice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelInvoice_Click;
			if (_btnCancelInvoice != null)
			{
				_btnCancelInvoice.Click -= value2;
			}
			_btnCancelInvoice = value;
			if (_btnCancelInvoice != null)
			{
				_btnCancelInvoice.Click += value2;
			}
		}
	}

	public string ResponseMessage
	{
		get
		{
			return _ResponseMessage;
		}
		set
		{
			_ResponseMessage = value;
		}
	}

	public string InvoiceID
	{
		get
		{
			return _InvoiceID;
		}
		set
		{
			_InvoiceID = value;
		}
	}

	public bool RefStatus
	{
		get
		{
			return _RefStatus;
		}
		set
		{
			_RefStatus = value;
		}
	}

	public bool CancelStatus
	{
		get
		{
			return _CancelStatus;
		}
		set
		{
			_CancelStatus = value;
		}
	}

	public string registrationNum
	{
		get
		{
			return _registrationNum;
		}
		set
		{
			_registrationNum = value;
		}
	}

	public string data
	{
		get
		{
			return _data;
		}
		set
		{
			_data = value;
		}
	}

	public frmPaymentThroughAlifPay()
	{
		base.Load += frmPaymentThroughAlifPay_Load;
		base.FormClosing += frmPaymentThroughAlifPay_FormClosing;
		__ENCAddToList(this);
		Id = 0;
		Status = "";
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
		this.grpMain = new System.Windows.Forms.GroupBox();
		this.btnCancelInvoice = new System.Windows.Forms.Button();
		this.btnFinalInvoice = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.txtInvoiceID = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnCreateInvoice = new System.Windows.Forms.Button();
		this.grpMain.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.SuspendLayout();
		this.grpMain.Controls.Add(this.btnCancelInvoice);
		this.grpMain.Controls.Add(this.btnFinalInvoice);
		this.grpMain.Controls.Add(this.GroupBox3);
		this.grpMain.Controls.Add(this.btnCreateInvoice);
		System.Windows.Forms.GroupBox groupBox = this.grpMain;
		System.Drawing.Point location = new System.Drawing.Point(1, 1);
		groupBox.Location = location;
		this.grpMain.Name = "grpMain";
		System.Windows.Forms.GroupBox groupBox2 = this.grpMain;
		System.Drawing.Size size = new System.Drawing.Size(391, 313);
		groupBox2.Size = size;
		this.grpMain.TabIndex = 8;
		this.grpMain.TabStop = false;
		System.Windows.Forms.Button button = this.btnCancelInvoice;
		location = new System.Drawing.Point(52, 246);
		button.Location = location;
		this.btnCancelInvoice.Name = "btnCancelInvoice";
		System.Windows.Forms.Button button2 = this.btnCancelInvoice;
		size = new System.Drawing.Size(285, 51);
		button2.Size = size;
		this.btnCancelInvoice.TabIndex = 14;
		this.btnCancelInvoice.Text = "Cancel Invoice";
		this.btnCancelInvoice.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnFinalInvoice;
		location = new System.Drawing.Point(52, 159);
		button3.Location = location;
		this.btnFinalInvoice.Name = "btnFinalInvoice";
		System.Windows.Forms.Button button4 = this.btnFinalInvoice;
		size = new System.Drawing.Size(285, 51);
		button4.Size = size;
		this.btnFinalInvoice.TabIndex = 13;
		this.btnFinalInvoice.Text = "Final Invoice";
		this.btnFinalInvoice.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.txtInvoiceID);
		this.GroupBox3.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(52, 94);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(285, 46);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 12;
		this.GroupBox3.TabStop = false;
		this.txtInvoiceID.Enabled = false;
		System.Windows.Forms.TextBox textBox = this.txtInvoiceID;
		location = new System.Drawing.Point(84, 19);
		textBox.Location = location;
		this.txtInvoiceID.Name = "txtInvoiceID";
		System.Windows.Forms.TextBox textBox2 = this.txtInvoiceID;
		size = new System.Drawing.Size(198, 20);
		textBox2.Size = size;
		this.txtInvoiceID.TabIndex = 3;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(5, 23);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(56, 13);
		label2.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "Invoice ID";
		System.Windows.Forms.Button button5 = this.btnCreateInvoice;
		location = new System.Drawing.Point(52, 37);
		button5.Location = location;
		this.btnCreateInvoice.Name = "btnCreateInvoice";
		System.Windows.Forms.Button button6 = this.btnCreateInvoice;
		size = new System.Drawing.Size(285, 51);
		button6.Size = size;
		this.btnCreateInvoice.TabIndex = 10;
		this.btnCreateInvoice.Text = "Create Invoice";
		this.btnCreateInvoice.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(396, 326);
		this.ClientSize = size;
		this.Controls.Add(this.grpMain);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmPaymentThroughAlifPay";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "AlifShop";
		this.grpMain.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool Delete(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		try
		{
			result = true;
			return result;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			btnCancelInvoice.Enabled = false;
			btnFinalInvoice.Enabled = false;
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void SetConfigurationBaseSetting()
	{
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update1(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void frmPaymentThroughAlifPay_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			ModUtlGlobalFunctions.ApplyStyleSheet(this, Name);
			ReSetControls();
			ApplyFormStyle();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ApplyFormStyle()
	{
		try
		{
			Font font = new Font("Sans Serif", 15f, FontStyle.Regular);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ProjectData.ClearProjectError();
		}
	}

	private void btnCreateInvoice_Click(object sender, EventArgs e)
	{
		try
		{
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
			CreateInvoiceToGenerateId();
		}
		catch (HttpRequestException ex2)
		{
			ProjectData.SetProjectError(ex2);
			HttpRequestException ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage("HTTP request error: " + ex3.Message);
			ProjectData.ClearProjectError();
		}
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			ModUtlGlobalFunctions.ShowErrorMessage("An error occurred: " + ex5.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void CreateInvoiceToGenerateId()
	{
		HttpClient httpClient = new HttpClient();
		try
		{
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("AlifApiUrl");
			string requestUri = systemConfigurationValue + "/invoice/create-activated";
			object obj = data;
			Thread thread = new Thread([SpecialName] () =>
			{
				try
				{
					HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, requestUri)
					{
						Headers = 
						{
							{ "Cashbox-token", registrationNum },
							{ "Accept", "application/json" }
						}
					};
					object obj2 = new StringContent(Conversions.ToString(obj), null, "application/json");
					httpRequestMessage.Content = (HttpContent)obj2;
					object result = httpClient.SendAsync(httpRequestMessage).Result;
					NewLateBinding.LateCall(result, null, "EnsureSuccessStatusCode", new object[0], null, null, null, IgnoreReturn: true);
					string json = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(result, null, "Content", new object[0], null, null, null), null, "ReadAsStringAsync", new object[0], null, null, null), null, "Result", new object[0], null, null, null));
					JObject jObject = JObject.Parse(json);
					Id = jObject["id"].ToObject<int>();
					string text = jObject["status"].ToString();
					Invoke((VB_0024AnonymousDelegate_3)([SpecialName] () =>
					{
						if (Id != 0)
						{
							txtInvoiceID.Text = Conversions.ToString(Id);
							btnCreateInvoice.Enabled = false;
							btnCancelInvoice.Enabled = true;
							btnFinalInvoice.Enabled = true;
							RefStatus = false;
						}
					}));
				}
				catch (Exception ex4)
				{
					ProjectData.SetProjectError(ex4);
					Exception ex5 = ex4;
					MessageBox.Show(ex5.Message);
					ProjectData.ClearProjectError();
				}
			});
			thread.Start();
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			MessageBox.Show(ex3.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnFinalInvoice_Click(object sender, EventArgs e)
	{
		try
		{
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
			CheckInvoice();
		}
		catch (HttpRequestException ex2)
		{
			ProjectData.SetProjectError(ex2);
			HttpRequestException ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage("HTTP request error: " + ex3.Message);
			ProjectData.ClearProjectError();
		}
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			ModUtlGlobalFunctions.ShowErrorMessage("An error occurred: " + ex5.Message);
			ProjectData.ClearProjectError();
		}
	}

	[DebuggerStepThrough]
	[AsyncStateMachine(typeof(VB_0024StateMachine_2_CheckInvoice))]
	public void CheckInvoice()
	{
		VB_0024StateMachine_2_CheckInvoice stateMachine = default(VB_0024StateMachine_2_CheckInvoice);
		stateMachine._0024VB_0024Me = this;
		stateMachine._0024State = -1;
		stateMachine._0024Builder = AsyncVoidMethodBuilder.Create();
		stateMachine._0024Builder.Start(ref stateMachine);
	}

	private void btnCancelInvoice_Click(object sender, EventArgs e)
	{
		try
		{
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
			CancelInvoice();
		}
		catch (HttpRequestException ex2)
		{
			ProjectData.SetProjectError(ex2);
			HttpRequestException ex3 = ex2;
			ModUtlGlobalFunctions.ShowErrorMessage("HTTP request error: " + ex3.Message);
			ProjectData.ClearProjectError();
		}
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			ModUtlGlobalFunctions.ShowErrorMessage("An error occurred: " + ex5.Message);
			ProjectData.ClearProjectError();
		}
	}

	[DebuggerStepThrough]
	[AsyncStateMachine(typeof(VB_0024StateMachine_3_CancelInvoice))]
	public void CancelInvoice()
	{
		VB_0024StateMachine_3_CancelInvoice stateMachine = default(VB_0024StateMachine_3_CancelInvoice);
		stateMachine._0024VB_0024Me = this;
		stateMachine._0024State = -1;
		stateMachine._0024Builder = AsyncVoidMethodBuilder.Create();
		stateMachine._0024Builder.Start(ref stateMachine);
	}

	private void frmPaymentThroughAlifPay_FormClosing(object sender, FormClosingEventArgs e)
	{
		if ((Id != 0) & (Operators.CompareString(Status, "PAID", TextCompare: false) == 0))
		{
			ResponseMessage = "Paid";
			InvoiceID = Conversions.ToString(Id);
		}
		else if ((Id != 0) & !CancelStatus)
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Please cancel or finalize this invoice");
			e.Cancel = true;
		}
		else if (CancelStatus)
		{
			RefStatus = false;
		}
	}
}
