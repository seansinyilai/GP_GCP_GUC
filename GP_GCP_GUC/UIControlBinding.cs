using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Windows.Data;
using GPCore;
using System.Windows.Media;
using System.Windows;
using Serilog;

namespace GP_GCP_GUC
{
    /// <summary> 反布林</summary>
    public class BoolNot : IValueConverter
    {

        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return !Convert.ToBoolean(value);
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    /// <summary> 時間轉換器</summary>
    public class DateTimeString : IValueConverter
    {

        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!System.DateTime.TryParse(value.ToString(), out DateTime DateTime))
            {
                return string.Empty;
            }
            return DateTime.ToString("yyyy/MM/dd HH:mm:ss");
            //return DateTime.ToLocalTime().ToString("yyyy/MM/dd HH:mm:ss");
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary> 關於產品生產種類的轉換器</summary>
    public class ProductTypeConvert : IValueConverter
    {
        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value.Equals(parameter))
                return true;
            return false;
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return parameter;
        }
    }


    /// <summary> 關於子系統的轉換器。沒有參數時回傳頁籤順序，有參數時回傳是否為該頁</summary>
    public class SubSystemConvert : IValueConverter
    {
        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (parameter is SubSystem page)
                return value is SubSystem active && active == page;
            return (int)((SubSystem)value);
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary> 套用錯誤訊息狀態轉換器</summary>
    public class ErrorTypeDescription : IValueConverter
    {

        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value.ToString().Equals("1"))
            {
                return "異常狀態";
            }
            else
            {
                return "狀態恢復";
            }
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    /// <summary> 套用PLCTitle轉換器</summary>
    public class MonitorTextDescrip : IValueConverter
    {

        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return "1";
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    /// <summary> 套用連線背景轉換器</summary>
    public class LinkStatus : IValueConverter
    {

        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            SolidColorBrush SolidColorBrush;
            try
            {
                if (value is string a)
                {
                    if (bool.TryParse(a, out bool t))
                        value = t;
                    else
                        value = Convert.ToInt32(a);
                }

                if (Convert.ToBoolean(value))
                {
                    SolidColorBrush = Brushes.LimeGreen;
                }
                else
                {
                    SolidColorBrush = Brushes.WhiteSmoke;
                }
            }
            catch (Exception)
            {
                SolidColorBrush = Brushes.WhiteSmoke;
                Log.Logger.Error($"LinkStatus value = {value}");
            }
            return SolidColorBrush;
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    /// <summary> 套用連線背景轉換器</summary>
    public class NonLinkStatus : IValueConverter
    {

        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            SolidColorBrush SolidColorBrush;
            try
            {
                if (!Convert.ToBoolean(value))
                {
                    SolidColorBrush = Brushes.Red;
                }
                else
                {
                    SolidColorBrush = Brushes.WhiteSmoke;
                }
            }
            catch (Exception)
            {
                SolidColorBrush = Brushes.WhiteSmoke;
            }
            return SolidColorBrush;
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    /// <summary> TowerLightColor</summary>
    public class TowerLightColor : IValueConverter
    {

        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!Boolean.TryParse(value.ToString(), out Boolean color))
                return "0.3";
            if (color == true)
                return "1";
            else
                return "0.3";
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class BoolNotVis : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value == null || (bool)value ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value != null && (Visibility)value == Visibility.Collapsed;
        }
    }
    /// <summary> 只取得時間中的日期</summary>
    public class GetDayofDate : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value == null ? "" : ((DateTime?)value).Value.Day.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
    /// <summary> 關於登入身分的轉換器</summary>
    public class PriorityConvert : IValueConverter
    {
        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if ((int)value >= (int)parameter)
                return true;
            return false;
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    /// <summary> 取得可輸入身分的轉換器</summary>
    public class PriorityListConvert : IValueConverter
    {
        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            List<SysPriority> tmp = new List<SysPriority>();
            foreach (SysPriority sysPriority in Enum.GetValues(typeof(SysPriority)))
            {
                if ((int)value > (int)sysPriority)
                    tmp.Add(sysPriority);
            }
            return tmp;
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
