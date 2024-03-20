using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using GPCore;

namespace GP_GCP_GUC
{
    /// <summary> 多屬性確認繫結</summary>
    public class CheckEnableControlMultiBinding : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            Boolean Check = true;
            foreach (object value in values)
                Check = Check && (Boolean)value;
            return Check;
        }
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary> 套用連線背景轉換器</summary>
    public class MultiCheckLinkStatus : IMultiValueConverter
    {

        object IMultiValueConverter.Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            Boolean Check = true;
            foreach (object value in values)
                Check = Check && (Boolean)value;
            SolidColorBrush SolidColorBrush;
            try
            {

                if (Check)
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
            }
            return SolidColorBrush;
        }
        object[] IMultiValueConverter.ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    /// <summary> 套用反連線背景轉換器</summary>
    public class MultiNonCheckLinkStatus : IMultiValueConverter
    {

        object IMultiValueConverter.Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            Boolean Check = true;
            foreach (object value in values)
                Check = Check && (Boolean)value;
            SolidColorBrush SolidColorBrush;
            try
            {

                if (!Check)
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
        object[] IMultiValueConverter.ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    /// <summary> 關於登入身分的轉換器</summary>
    public class PriorityCompareConvert : IMultiValueConverter
    {
        object IMultiValueConverter.Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if ((int)values[0] < (int)values[1])
                    return true;
                return false;
            }
            catch (Exception)
            {
                return false;//未傳入Priority
            }
        }
        object[] IMultiValueConverter.ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    /// <summary> 關於登入身分的轉換器</summary>
    public class PriorityManagerConvert : IMultiValueConverter
    {
        object IMultiValueConverter.Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (values[0] is StaffInfo s1 && values[1] is StaffInfo s2)
                    if ((int)s1.Priority < (int)s2.Priority || s1.Op_Id.Equals(s2.Op_Id))
                        return true;
                return false;
            }
            catch (Exception)
            {
                return false;//未傳入Priority
            }
        }
        object[] IMultiValueConverter.ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    /// <summary> 套用PLCTitle轉換器</summary>
    public class PLCDescriptionDescrip : IMultiValueConverter
    {

        object IMultiValueConverter.Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (parameter == null)
                {
                    return string.Empty;
                }
                if (parameter.Equals("1"))
                {
                    String A = PLCDescripCollectionGCFModle.GetPLCDescriptionDesc(values[1].ToString(), (Languages)values[0]);
                    if (A == null || A.Equals(String.Empty) || A.Equals(""))
                        return values[1];
                    return PLCDescripCollectionGCFModle.GetPLCDescriptionDesc(values[1].ToString(), (Languages)values[0]);
                }
                else if (parameter.Equals("2"))
                {
                    var A = CurrentGCPGUCMonitorTextDictionary.GetPLCDescriptionDesc(values[1].ToString(), (Languages)values[0]);
                    return CurrentGCPGUCMonitorTextDictionary.GetPLCDescriptionDesc(values[1].ToString(), (Languages)values[0]);
                }
                else
                    return string.Empty;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
                return string.Empty;

        }

        object[] IMultiValueConverter.ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
