using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace monthlyClaimsystem.converters
{
    using System;
    using System.Globalization;
    using System.Windows.Data;
    using System.Windows.Media;
    using global::ContractClaimSystem.Models;

    namespace ContractClaimSystem.Converters
    {
        public class StatusColorConverter : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                if (value is ClaimStatus status)
                {
                    return status switch
                    {
                        ClaimStatus.Submitted => Brushes.Blue,
                        ClaimStatus.UnderReview => Brushes.Orange,
                        ClaimStatus.Approved => Brushes.Green,
                        ClaimStatus.Rejected => Brushes.Red,
                        ClaimStatus.Paid => Brushes.Purple,
                        _ => Brushes.Gray
                    };
                }
                return Brushes.Gray;
            }

            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            {
                throw new NotImplementedException();
            }
        }

    }
}
