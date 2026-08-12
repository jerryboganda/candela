using Utility;

namespace Candela;

public interface IGeneral
{
	void SetButtonImages();

	void FillCombos(string Condition = "");

	void GetAllRecords(string Condition = "");

	void ApplyGridSettings(string Condition = "");

	void SetConfigurationBaseSetting();

	void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "");

	void ReSetControls(string Condition = "");

	void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "");

	bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "");

	void FillModel(string Condition = "");

	bool Save(string Condition = "");

	bool Update(string Condition = "");

	bool Delete(string Condition = "");
}
