using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using static SkiaSharp.HarfBuzz.SKShaper;

namespace Automatic_Warehouse.AuxiliaryClass.ValidationRules
{

    public class DurationValidationRule : ValidationRule
    {
        public int MaxValue { get; set; } = int.MaxValue;
        public int MinValue { get; set; } = int.MinValue;

        public DurationValidationRule()
        {
            ValidationStep = ValidationStep.ConvertedProposedValue;
        }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            int duration = 0;
            try
            {
                duration = int.Parse(value+"");
            }
            catch (Exception ex) 
            {
                return new ValidationResult(false, $"请输入{MinValue}-{MaxValue}之间的数值");
            }

            if (duration >= MinValue && duration <= MaxValue)
            {
                return new ValidationResult(true, null); 
            }
            else
            {

                return new ValidationResult(false, $"输入值不在{MinValue}-{MaxValue}之间"); 
            }


        }
    }
}
